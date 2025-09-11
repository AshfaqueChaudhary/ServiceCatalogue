document.addEventListener("DOMContentLoaded", () => {
    // Initialize search state with all filter fields
    initializeSearchState({
        objectName: '',
        objectTypeId: '',
        databaseId: '',
        applicationId: '',
        schema: '',
        description: '',
        isActive: ''
    });

    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadDBObjects);
    setupRealTimeValidation();
    loadDBObjects();
    getDBObjectsCount();
    setupSelect2();

    // Setup the search panel toggle
    setupSearchPanelToggle('#searchToggleBtn', '#filterPanel');

    setupDefaultSelect2(['#IsActive'], '#addDBObject');

    // Reset modal on open
    $('.btn-add').click(function () {
        $("#addDBObjectForm")[0].reset();
        $("#addDBObject").removeData("dbobjectid");
        $("#addDBObject .modal-header-title h3").text("Add Database Object");
        $("#btnSave span").text(" Save");
        clearValidationErrors();
        $('#SelectedDatabaseId, #SelectedApplicationId, #ObjectTypeId, #IsActive').val(null).trigger('change');
    });

    // Form submit handlers
    $("#addDBObjectForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) return false;

        const dbObjectId = $("#addDBObject").data("dbobjectid");
        const dbObjectData = {
            ObjectName: $("#txtObjectName").val().trim(),
            ObjectTypeId: parseInt($("#ObjectTypeId").val(), 10) || 0,
            DatabaseId: parseInt($("#SelectedDatabaseId").val(), 10) || 0,
            ApplicationId: $("#SelectedApplicationId").val() ? parseInt($("#SelectedApplicationId").val(), 10) : null,
            Schema: $("#txtSchema").val().trim(),
            Description: $("#txtDescription").val().trim(),
            IsActive: $("#IsActive").val() === "1",
            CreatedBy: 1
        };

        if (dbObjectId) {
            dbObjectData.Id = dbObjectId;
            dbObjectData.LastUpdatedUser = 1;
            updateDBObject(dbObjectData);
        } else {
            createDBObject(dbObjectData);
        }
        $("#addDBObject").modal("hide");
    });

    // View button
    $('#tabledisplaydata').on('click', '.viewBtn', function () {
        const id = $(this).data("id");
        getDBObjectById(id);
    });

    // Delete button
    $('#tabledisplaydata').on('click', '.deleteBtn', function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        showConfirmDialog(name, () => {
            deleteDBObject(id);
        }, 'delete');
    });
});

function setupSelect2() {
    $('#SelectedDatabaseId, #SelectedApplicationId, #ObjectTypeId').select2({
        dropdownParent: $('#addDBObject'),
        placeholder: "Search and Select...",
        allowClear: true,
        width: '100%',
        theme: 'default'
    });

    // Setup filter dropdowns
    setupFilterSelect2Dropdowns([
        { selector: '#filterDatabaseSelect', placeholder: 'Search by Database...', filterKey: 'databaseId' },
        { selector: '#filterApplicationSelect', placeholder: 'Search by Application...', filterKey: 'applicationId' },
        { selector: '#filterObjectTypeSelect', placeholder: 'Search by Object Type...', filterKey: 'objectTypeId' }
    ]);
}

function loadDBObjects() {
    if (typeof window.databaseNames === 'undefined' || !window.databaseNames) {
        window.databaseNames = {};
    }
    if (typeof window.applicationNames === 'undefined' || !window.applicationNames) {
        window.applicationNames = {};
    }
    if (typeof window.objectTypeNames === 'undefined' || !window.objectTypeNames) {
        window.objectTypeNames = {};
    }

    loadDataWithSearchState(getAllDBObjects, performSearchWithPagination);
}

function getAllDBObjects(pageNumber, pageSize) {
    $.ajax({
        url: '/DBObjects/GetAllDBObjects',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            clearSearchState();
            processDBObjectsData(response.data, pageNumber, pageSize);
        },
        error: function (error) {
            console.error('Error loading DB objects:', error);
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading DB objects from server</div>');
        }
    });
}

function processDBObjectsData(data, pageNumber, pageSize) {
    if (!data || !Array.isArray(data)) {
        data = [];
    }

    window.all_Data = data;

    const totalPages = Math.ceil(data.length / pageSize) || 1;
    $('#totalPagenumber').text(totalPages);
    const startIndex = (pageNumber - 1) * pageSize;
    const paginatedData = data.slice(startIndex, startIndex + pageSize);

    try {
        renderDBObjects(paginatedData);
    } catch (error) {
        console.error('Error rendering DB objects:', error);
        $('#tabledisplaydata').html('<div class="alert alert-danger">Error rendering DB objects.</div>');
    }

    try {
        if (typeof updatePaginationButtons === 'function') {
            updatePaginationButtons();
        }
    } catch (error) {
        console.error('Error updating pagination buttons:', error);
    }
}

function renderDBObjects(data) {
    const container = document.getElementById("tabledisplaydata");
    const startingSerialNumber = getStartingSerialNumber();
    const columnFilters = getColumnFilters();

    // Build filter options
    const databaseOptionsHtml = buildSelectOptionsHtml(window.databaseNames, 'databaseId', 'All Databases');
    const applicationOptionsHtml = buildSelectOptionsHtml(window.applicationNames, 'applicationId', 'All Applications');
    const objectTypeOptionsHtml = buildSelectOptionsHtml(window.objectTypeNames, 'objectTypeId', 'All Object Types');

    let html = `
    <!-- Responsive Filter Panel -->
    <div id="filterPanel" style="display: ${$('#searchToggleBtn i').hasClass('fa-search-minus') ? 'block' : 'none'};" class="mb-3">
        <div class="card border-0 shadow-sm">
            <div class="card-header bg-light border-0">
                <div class="d-flex justify-content-between align-items-center">
                    <h6 class="mb-0 text-primary">
                        <i class="fas fa-filter me-2"></i>Search Data
                    </h6>
                    <div class="d-flex gap-2">
                        <button type="button" class="btn btn-primary btn-sm" id="searchBtn" title="Search with Filters">
                            <i class="fas fa-search me-1"></i>Search
                        </button>
                        <button type="button" class="btn btn-outline-secondary btn-sm" id="clearFiltersBtn" title="Clear All Filters">
                            <i class="fas fa-times me-1"></i>Clear All
                        </button>
                    </div>
                </div>
            </div>
            <div class="card-body px-4 py-4">
                <div class="row g-4">
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Object Name</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Object Name" 
                               data-column="objectName"
                               value="${columnFilters.objectName || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Object Type</label>
                        <select class="form-control searchable-select" id="filterObjectTypeSelect" data-column="objectTypeId">
                            ${objectTypeOptionsHtml}
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Database</label>
                        <select class="form-control searchable-select" id="filterDatabaseSelect" data-column="databaseId">
                            ${databaseOptionsHtml}
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Application</label>
                        <select class="form-control searchable-select" id="filterApplicationSelect" data-column="applicationId">
                            ${applicationOptionsHtml}
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Schema</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Schema" 
                               data-column="schema"
                               value="${columnFilters.schema || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Description</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Description" 
                               data-column="description"
                               value="${columnFilters.description || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Status</label>
                        <select class="form-select form-select-sm" data-column="isActive">
                            <option value="">All Status</option>
                            <option value="true" ${columnFilters.isActive === 'true' ? 'selected' : ''}>Active</option>
                            <option value="false" ${columnFilters.isActive === 'false' ? 'selected' : ''}>Inactive</option>
                        </select>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Data Table -->
    <div class="table-responsive">
        <table id="dbObjectsTable" class="table card-table table-vcenter text-nowrap table-striped" style="width: 100%; table-layout: auto;">
            <thead class="thead-light">
                <tr>
                    <th class="text-center hidden-column">ID</th>
                    <th class="text-center" style="width: 5%;">S.No</th>
                    <th class="text-center" style="width: 15%;">Object Name</th>
                    <th class="text-center" style="width: 10%;">Object Type</th>
                    <th class="text-center" style="width: 15%;">Database</th>
                    <th class="text-center" style="width: 15%;">Application</th>
                    <th class="text-center" style="width: 10%;">Schema</th>
                    <th class="text-center" style="width: 15%;">Description</th>
                    <th class="text-center" style="width: 8%;">Status</th>
                    <th class="text-end" style="width: 12%;">
                        Actions
                        <a href="#" class="ms-5 text-info table-download-btn" title="Download Table Data">
                            <i class="fa fa-download"></i>
                        </a>
                    </th>
                </tr>
            </thead>
            <tbody>`;

    if (!data || data.length === 0) {
        const colSpan = 10;

        // Check if we're in search mode to show different messages
        const isSearchActive = typeof window.searchStateManager !== 'undefined' &&
            window.searchStateManager.isSearchActive;

        let noDataMessage, noDataIcon, noDataColor;

        if (isSearchActive) {
            // Search returned no results
            noDataMessage = "No matching records found. Try adjusting your search criteria.";
            noDataIcon = "fas fa-search-minus";
            noDataColor = "#856404";
        } else {
            // No data exists at all
            noDataMessage = "No database objects found. Click 'Add New' to create your first database object.";
            noDataIcon = "fas fa-database";
            noDataColor = "#0c5460";
        }

        html += `
            <tr>
                <td colspan="${colSpan}" class="text-center py-4">
                    <div class="alert alert-info mb-0" style="border: none; background-color: ${isSearchActive ? '#fff3cd' : '#d1ecf1'}; color: ${noDataColor};">
                        <i class="${noDataIcon} me-2"></i>
                        ${noDataMessage}
                    </div>
                </td>
            </tr>`;
    } else {
        data.forEach((item, index) => {
            try {
                const serialNumber = startingSerialNumber + index;
                const databaseName = item.databaseName || 'Unknown';
                const applicationName = item.applicationName || 'N/A';
                const objectTypeName = item.objectTypeName || item.objectType || '';
                const status = getActiveText(item.isActive);

                html += `
                <tr>
                    <td class="text-center hidden-column">${item.id}</td>
                    <td class="text-center">${serialNumber}</td>
                    <td class="text-center" title="${item.objectName || ''}">${item.objectName || ''}</td>
                    <td class="text-center">${objectTypeName}</td>
                    <td class="text-center" title="${databaseName}">${databaseName}</td>
                    <td class="text-center" title="${applicationName}">${applicationName}</td>
                    <td class="text-center" title="${item.schema || ''}">${item.schema || ''}</td>
                    <td class="text-center" title="${item.description || ''}">${item.description || ''}</td>
                    <td class="text-center">${status}</td>
                    <td class="text-end">
                        <a href="#" data-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                            <i class="fa fa-eye"></i> View
                        </a>
                        <a href="#" data-id="${item.id}" data-name="${item.objectName}" class="btn btn-sm btn-danger deleteBtn">
                            <i class="fa fa-trash"></i> Delete
                        </a>
                    </td>
                </tr>`;
            } catch (error) {
                console.error('Error rendering DB object item:', error, 'Item:', item);
            }
        });
    }

    html += `</tbody></table></div>`;
    container.innerHTML = html;

    // Add comprehensive styling to match other pages
    //$("<style>")
    //    .prop("type", "text/css")
    //    .html(`
    //        #dbObjectsTable th, #dbObjectsTable td {
    //            vertical-align: middle;
    //            overflow: hidden;
    //            text-overflow: ellipsis;
    //            white-space: nowrap;
    //            padding: 10px 5px;
    //        }
    //        .hidden-column {
    //            display: none;
    //        }
    //        #searchToggleBtn {
    //            transition: all 0.3s ease;
    //        }
    //        #searchToggleBtn.btn-primary {
    //            background-color: #0d6efd;
    //            border-color: #0d6efd;
    //        }
    //        /* Filter Panel Styles */
    //        #filterPanel .card {
    //            border-radius: 8px;
    //            box-shadow: 0 2px 8px rgba(0,0,0,0.08);
    //            border: 1px solid #e9ecef;
    //        }
    //        #filterPanel .card-header {
    //            background-color: #f8f9fa;
    //            border-bottom: 1px solid #e9ecef;
    //            padding: 0.5rem 1rem;
    //            min-height: auto;
    //        }
    //        #filterPanel .card-header h6 {
    //            margin-bottom: 0;
    //            font-size: 0.875rem;
    //            line-height: 1.2;
    //        }
    //        #filterPanel .card-header .btn-sm {
    //            padding: 0.25rem 0.5rem;
    //            font-size: 0.75rem;
    //        }
    //        #filterPanel .card-body {
    //            padding: 1.5rem;
    //        }
    //        #filterPanel .form-label {
    //            margin-bottom: 0.5rem;
    //            font-size: 0.875rem;
    //            color: #6c757d;
    //            font-weight: 600;
    //        }
    //        #filterPanel .form-control-sm,
    //        #filterPanel .form-select-sm {
    //            font-size: 0.875rem;
    //            padding: 0.5rem 0.75rem;
    //            border-radius: 6px;
    //            border: 1px solid #ced4da;
    //            transition: border-color 0.15s ease-in-out, box-shadow 0.15s ease-in-out;
    //        }
    //        #filterPanel .form-control-sm:focus,
    //        #filterPanel .form-select-sm:focus {
    //            border-color: #86b7fe;
    //            outline: 0;
    //            box-shadow: 0 0 0 0.2rem rgba(13, 110, 253, 0.25);
    //        }
    //        #filterPanel .form-control-sm::placeholder {
    //            color: #adb5bd;
    //            font-size: 0.8rem;
    //        }
    //        /* Select2 styling for filter dropdowns */
    //        #filterPanel .select2-container {
    //            width: 100% !important;
    //        }
    //        #filterPanel .select2-container .select2-selection--single {
    //            height: 35px;
    //            font-size: 0.875rem;
    //            padding: 0.5rem 0.75rem;
    //            border-radius: 6px;
    //            border: 1px solid #ced4da;
    //            display: flex;
    //            align-items: center;
    //            position: relative;
    //        }
    //        #filterPanel .select2-container .select2-selection--single .select2-selection__rendered {
    //            padding: 0;
    //            line-height: normal;
    //            padding-right: 40px;
    //        }
    //        #filterPanel .select2-container .select2-selection--single .select2-selection__arrow {
    //            height: 100%;
    //            right: 8px;
    //            width: 20px;
    //            display: flex;
    //            align-items: center;
    //            justify-content: center;
    //        }
    //        #filterPanel .select2-container .select2-selection--single .select2-selection__clear {
    //            position: absolute;
    //            right: 30px;
    //            top: 50%;
    //            transform: translateY(-50%);
    //            font-size: 18px;
    //            line-height: 1;
    //            color: #999;
    //            cursor: pointer;
    //            width: 20px;
    //            height: 20px;
    //            display: flex;
    //            align-items: center;
    //            justify-content: center;
    //            z-index: 1;
    //        }
    //        #filterPanel .select2-container .select2-selection--single .select2-selection__clear:hover {
    //            color: #333;
    //        }
    //        #filterPanel .select2-container--default .select2-selection--single .select2-selection__rendered {
    //            padding-right: 50px;
    //        }
    //        #filterPanel .select2-container--focus .select2-selection--single {
    //            border-color: #86b7fe;
    //            box-shadow: 0 0 0 0.2rem rgba(13, 110, 253, 0.25);
    //        }
    //    `)
    //    .appendTo("head");

    // Setup functionality
    setupColumnFilters('#filterPanel');
    setupSelect2();
    setupSearchButton('#searchBtn', performSearch, getSearchCriteria);

    $('#clearFiltersBtn').off('click').on('click', function () {
        const initialFilters = {
            objectName: '',
            objectTypeId: '',
            databaseId: '',
            applicationId: '',
            schema: '',
            description: '',
            isActive: ''
        };
        clearAllFilters(initialFilters, loadDBObjects, '#filterPanel');
    });

    if ($('#filterPanel').length > 0) {
        restoreFocusedElement('#filterPanel');
    }

    setupAdvancedExcelDownloadHandler(prepareDataForExport, { tableName: 'DBObjects' });
}

function getSearchCriteria() {
    return {
        objectName: $('#filterPanel input[data-column="objectName"]').val(),
        objectTypeId: $('#filterObjectTypeSelect').val(),
        databaseId: $('#filterDatabaseSelect').val(),
        applicationId: $('#filterApplicationSelect').val(),
        schema: $('#filterPanel input[data-column="schema"]').val(),
        description: $('#filterPanel input[data-column="description"]').val(),
        isActive: $('#filterPanel select[data-column="isActive"]').val()
    };
}

function performSearch(criteria) {
    const searchParams = new URLSearchParams();

    if (criteria.objectName) searchParams.append('objectName', criteria.objectName);
    if (criteria.objectTypeId) searchParams.append('objectTypeId', criteria.objectTypeId);
    if (criteria.databaseId) searchParams.append('databaseId', criteria.databaseId);
    if (criteria.applicationId) searchParams.append('applicationId', criteria.applicationId);
    if (criteria.schema) searchParams.append('schema', criteria.schema);
    if (criteria.description) searchParams.append('description', criteria.description);
    if (criteria.isActive) {
        const isActive = criteria.isActive === 'true';
        searchParams.append('isActive', isActive);
    }

    $.ajax({
        url: `/DBObjects/SearchDBObjects?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            if (response.success) {
                setSearchActive(criteria);
                processDBObjectsData(response.data, 1, parseInt($('.displayCount').val()) || 15);
            } else {
                console.error('Search failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');
            console.error('Error searching DB objects:', error);
            showInfoDialog('Error', 'An error occurred while searching DB objects', 'error');
        }
    });
}

function performSearchWithPagination(criteria, pageNumber, pageSize) {
    const searchParams = new URLSearchParams();

    if (criteria.objectName) searchParams.append('objectName', criteria.objectName);
    if (criteria.objectTypeId) searchParams.append('objectTypeId', criteria.objectTypeId);
    if (criteria.databaseId) searchParams.append('databaseId', criteria.databaseId);
    if (criteria.applicationId) searchParams.append('applicationId', criteria.applicationId);
    if (criteria.schema) searchParams.append('schema', criteria.schema);
    if (criteria.description) searchParams.append('description', criteria.description);
    if (criteria.isActive) {
        const isActive = criteria.isActive === 'true';
        searchParams.append('isActive', isActive);
    }

    $.ajax({
        url: `/DBObjects/SearchDBObjects?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.success) {
                processDBObjectsData(response.data, pageNumber, pageSize);
            } else {
                console.error('Search pagination failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            console.error('Error searching DB objects during pagination:', error);
            showInfoDialog('Error', 'An error occurred while searching DB objects', 'error');
        }
    });
}

function prepareDataForExport(data) {
    return data.map((item, index) => ({
        'Object Name': item.objectName || '',
        'Object Type': item.objectTypeName || item.objectType || '',
        'Database': item.databaseName || '',
        'Application': item.applicationName || '',
        'Schema': item.schema || '',
        'Description': item.description || '',
        'Status': item.isActive ? 'Active' : 'Inactive'
    }));
}

function getDBObjectsCount() {
    $.ajax({
        url: '/DBObjects/GetDBObjectsCount',
        type: 'GET',
        success: function (count) {
            $(".doc-badge span").text(count);
        },
        error: function (error) {
            console.error('Error getting DB objects count:', error);
        }
    });
}

function getDBObjectById(id) {
    $.ajax({
        url: `/DBObjects/GetDBObjectById?id=${id}`,
        type: 'GET',
        success: function (data) {
            clearValidationErrors();
            $("#txtObjectName").val(data.objectName || "");
            $("#ObjectTypeId").val(data.objectTypeId || '').trigger('change');
            $("#SelectedDatabaseId").val(data.databaseId || '').trigger('change');
            $("#SelectedApplicationId").val(data.applicationId || '').trigger('change');
            $("#txtSchema").val(data.schema || '');
            $("#txtDescription").val(data.description || '');
            $("#IsActive").val(data.isActive ? "1" : "0").trigger('change');

            $("#addDBObject").data("dbobjectid", data.id);
            $("#addDBObject .modal-header-title h3").text("Edit Database Object");
            $("#btnSave span").text(" Update");
            $("#addDBObject").modal("show");
        },
        error: function (error) {
            console.error('Error fetching DB object:', error);
            showInfoDialog('Error', 'Failed to fetch DB object details', 'error');
        }
    });
}

function createDBObject(dbObjectData) {
    console.log('Creating DB Object with data:', dbObjectData);

    $.ajax({
        url: '/DBObjects/CreateDBObject',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(dbObjectData),
        success: function (response) {
            console.log('DB Object created successfully:', response);
            loadDBObjects();
            getDBObjectsCount();
            showInfoDialog('Success', `DB Object "${dbObjectData.ObjectName}" created successfully`, 'success');
        },
        error: function (xhr) {
            console.error('Error creating DB object:', xhr);
            let errorMessage = 'Failed to create DB object';
            try {
                const response = xhr.responseJSON;
                if (response && response.message) {
                    errorMessage = response.message;
                } else if (xhr.responseText) {
                    errorMessage = xhr.responseText;
                }
            } catch (e) {
                console.error('Error parsing error response:', e);
            }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function updateDBObject(dbObjectData) {
    console.log('Updating DB Object with data:', dbObjectData);

    $.ajax({
        url: '/DBObjects/UpdateDBObject',
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(dbObjectData),
        success: function (response) {
            console.log('DB Object updated successfully:', response);
            loadDBObjects();
            showInfoDialog('Success', `DB Object "${dbObjectData.ObjectName}" updated successfully`, 'success');
        },
        error: function (xhr) {
            console.error('Error updating DB object:', xhr);
            let errorMessage = 'Failed to update DB object';
            try {
                const response = xhr.responseJSON;
                if (response && response.message) {
                    errorMessage = response.message;
                } else if (xhr.responseText) {
                    errorMessage = xhr.responseText;
                }
            } catch (e) {
                console.error('Error parsing error response:', e);
            }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function deleteDBObject(id) {
    $.ajax({
        url: `/DBObjects/DeleteDBObject?id=${id}`,
        type: 'DELETE',
        success: function (response) {
            loadDBObjects();
            getDBObjectsCount();
            showInfoDialog('Success', 'DB Object deleted successfully', 'success');
        },
        error: function (xhr) {
            let errorMessage = 'Failed to delete DB Object';
            try {
                const response = xhr.responseJSON;
                if (response && response.error) {
                    errorMessage = response.error;
                } else if (xhr.responseText) {
                    const parsed = JSON.parse(xhr.responseText);
                    errorMessage = parsed.error || parsed.message || errorMessage;
                }
            } catch (e) {
                console.error('Error parsing error response:', e);
            }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function validateForm() {
    clearValidationErrors();
    let isValid = true;

    const requiredFields = [
        { field: "#txtObjectName", message: "Object name is required" },
        { field: "#ObjectTypeId", message: "Object type is required" },
        { field: "#SelectedDatabaseId", message: "Database is required" },
        { field: "#IsActive", message: "Status is required" }
    ];

    requiredFields.forEach(item => {
        const $field = $(item.field);
        if (!$field.val() || $field.val().trim() === "" || $field.val() === "-1") {
            $field.parent().append(`<small class="text-danger error-text">${item.message}</small>`);
            isValid = false;
        }
    });

    return isValid;
}