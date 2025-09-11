document.addEventListener("DOMContentLoaded", () => {
    // Initialize search state with database-specific filters
    initializeSearchState({
        dbName: '',
        dbDesc: '',
        dbTypeId: '',
        serverId: '',
        isActive: '',
        dbNeedToMoveToRac: '',
        dbMovedToRac: ''
    });

    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadDatabases);
    setupRealTimeValidation();
    loadDatabases();
    getDatabasesCount();
    setupSelect2();

    // Setup the search panel toggle using the new utility function
    setupSearchPanelToggle('#searchToggleBtn', '#filterPanel');

    // Setup default Select2 for status fields
    setupDefaultSelect2(['#DbTypeId', '#DbNeedToMoveToRac', '#DbMovedToRac', '#IsActive'], '#adddatabase');

    // Reset modal on open
    $('.btn-add').click(function () {
        $("#addDatabaseForm")[0].reset();
        $("#adddatabase").removeData("databaseid");
        $("#adddatabase .modal-header-title h3").text("Add Database");
        $("#btnSave span").text(" Save");
        clearValidationErrors();
        $('#SelectedServerId, #DbTypeId, #DbNeedToMoveToRac, #DbMovedToRac, #IsActive').val(null).trigger('change');
    });

    // Form submit handlers
    $("#addDatabaseForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) return false;

        const databaseId = $("#adddatabase").data("databaseid");
        const databaseData = {
            DbName: $("#txtDbName").val().trim(),
            ServerId: parseInt($("#SelectedServerId").val(), 10) || 0,
            DbTypeId: $("#DbTypeId").val(),
            IsActive: $("#IsActive").val() === "1",
            DbNeedToMoveToRac: $("#DbNeedToMoveToRac").val() === "1",
            DbMovedToRac: $("#DbMovedToRac").val() === "1",
            DbDesc: $("#txtDbDesc").val().trim(),
            CreatedBy: 1
        };

        if (databaseId) {
            databaseData.Id = databaseId;
            databaseData.LastUpdatedUser = 1;
            updateDatabase(databaseData);
        } else {
            createDatabase(databaseData);
        }
        $("#adddatabase").modal("hide");
    });

    // View button
    $('#tabledisplaydata').on('click', '.viewBtn', function () {
        const id = $(this).data("id");
        getDatabaseById(id);
    });

    // Delete button
    $('#tabledisplaydata').on('click', '.deleteBtn', function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        showConfirmDialog(name, () => {
            deleteDatabase(id);
        }, 'delete');
    });
});

function setupSelect2() {
    $("<style>")
        .prop("type", "text/css")
        .html(`
            .select2-results__option .checkbox-wrapper {
                display: flex;
                align-items: center;
            }
            .select2-results__option .checkbox-wrapper input {
                margin-right: 8px;
            }
            .select2-container--default .select2-results__option[aria-selected=true] {
                background-color: #f0f0f0 !important;
            }
            /* Filter Select2 specific styling */
            #filterPanel .select2-container {
                width: 100% !important;
            }
            #filterPanel .select2-container .select2-selection--single {
                height: 35px;
                font-size: 0.875rem;
                padding: 0.5rem 0.75rem;
                border-radius: 6px;
                border: 1px solid #ced4da;
                display: flex;
                align-items: center;
                position: relative;
            }
            #filterPanel .select2-container .select2-selection--single .select2-selection__rendered {
                padding: 0;
                line-height: normal;
                padding-right: 40px;
            }
            #filterPanel .select2-container .select2-selection--single .select2-selection__arrow {
                height: 100%;
                right: 8px;
                width: 20px;
                display: flex;
                align-items: center;
                justify-content: center;
            }
            #filterPanel .select2-container .select2-selection--single .select2-selection__clear {
                position: absolute;
                right: 30px;
                top: 50%;
                transform: translateY(-50%);
                font-size: 18px;
                line-height: 1;
                color: #999;
                cursor: pointer;
                width: 20px;
                height: 20px;
                display: flex;
                align-items: center;
                justify-content: center;
                z-index: 1;
            }
            #filterPanel .select2-container .select2-selection--single .select2-selection__clear:hover {
                color: #333;
            }
            #filterPanel .select2-container--default .select2-selection--single .select2-selection__rendered {
                padding-right: 50px;
            }
            #filterPanel .select2-container--focus .select2-selection--single {
                border-color: #86b7fe;
                box-shadow: 0 0 0 0.2rem rgba(13, 110, 253, 0.25);
            }
        `)
        .appendTo("head");
    $('#SelectedServerId').select2({
        dropdownParent: $('#adddatabase'),
        placeholder: "Search and Select a server...",
        allowClear: true,
        width: '100%',
        theme: 'default'
    }).on('select2:open', function () {
        setTimeout(function () {
            $('.select2-container--open .select2-search__field').css('padding-right', '20px');
        }, 0);
    });

    // Setup filter dropdowns using utility function
    setupFilterSelect2Dropdowns([
        { selector: '#filterServerSelect', placeholder: 'Search by Server...', filterKey: 'serverId' }
    ]);
}

// Simplified loadDatabases using utility function
function loadDatabases() {
    // Ensure global variables are initialized
    if (typeof window.serverNames === 'undefined' || !window.serverNames) {
        window.serverNames = {};
        console.warn('serverNames not properly initialized, using empty object');
    }
    if (typeof window.databaseTypeNames === 'undefined' || !window.databaseTypeNames) {
        window.databaseTypeNames = { "1": "Oracle", "0": "SQL Server" };
        console.warn('databaseTypeNames not properly initialized, using default');
    }

    // Use utility function for search-aware data loading
    loadDataWithSearchState(getAllDatabases, performSearchWithPagination);
}

function getAllDatabases(pageNumber, pageSize) {
    $.ajax({
        url: '/Database/GetAllDatabases',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            // Reset search state when loading all data
            clearSearchState();
            processDatabasesData(data, pageNumber, pageSize);
        },
        error: function (error) {
            console.error('Error loading databases:', error);
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading databases from server</div>');
        }
    });
}

function processDatabasesData(data, pageNumber, pageSize) {
    // Validate data
    if (!data || !Array.isArray(data)) {
        console.warn('Invalid data received from server:', data);
        data = [];
    }

    // Store data globally
    window.all_Data = data;

    // Apply client-side pagination
    const totalPages = Math.ceil(data.length / pageSize) || 1;
    $('#totalPagenumber').text(totalPages);
    const startIndex = (pageNumber - 1) * pageSize;
    const paginatedDatabases = data.slice(startIndex, startIndex + pageSize);

    try {
        renderDatabases(paginatedDatabases);
    } catch (error) {
        console.error('Error rendering databases:', error);
        $('#tabledisplaydata').html('<div class="alert alert-danger">Error rendering databases. Please check the console for details.</div>');
    }

    // Update pagination buttons with error handling
    try {
        if (typeof updatePaginationButtons === 'function') {
            updatePaginationButtons();
        } else {
            console.warn('updatePaginationButtons function is not available');
        }
    } catch (error) {
        console.error('Error updating pagination buttons:', error);
    }
}

function renderDatabases(data) {
    const container = document.getElementById("tabledisplaydata");

    // Check if required utility functions are available
    if (typeof getStartingSerialNumber === 'undefined') {
        console.error('getStartingSerialNumber function is not available');
        container.innerHTML = '<div class="alert alert-danger">Error: Missing utility functions. Please ensure utility.js is loaded.</div>';
        return;
    }

    const startingSerialNumber = getStartingSerialNumber();

    // Build filter options using utility function
    const columnFilters = getColumnFilters();
    const serverOptionsHtml = buildSelectOptionsHtml(window.serverNames, 'serverId', 'All Servers');

    // Responsive Filter Panel - shown/hidden based on toggle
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
                    <!-- Filters arranged according to data table columns -->
                    <!-- First Row -->
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Database Name</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter DB Name" 
                               data-column="dbName"
                               value="${columnFilters.dbName || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Server</label>
                        <select class="form-control searchable-select" id="filterServerSelect" data-column="serverId">
                            ${serverOptionsHtml}
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Database Type</label>
                        <select class="form-select form-select-sm" data-column="dbTypeId">
                            <option value="">All Database Types</option>
                            <option value="1" ${columnFilters.dbTypeId === '1' ? 'selected' : ''}>Oracle</option>
                            <option value="0" ${columnFilters.dbTypeId === '0' ? 'selected' : ''}>SQL Server</option>
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Need To Move RAC</label>
                        <select class="form-select form-select-sm" data-column="dbNeedToMoveToRac">
                            <option value="">All Need RAC</option>
                            <option value="true" ${columnFilters.dbNeedToMoveToRac === 'true' ? 'selected' : ''}>Yes</option>
                            <option value="false" ${columnFilters.dbNeedToMoveToRac === 'false' ? 'selected' : ''}>No</option>
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Moved To RAC</label>
                        <select class="form-select form-select-sm" data-column="dbMovedToRac">
                            <option value="">All Moved RAC</option>
                            <option value="true" ${columnFilters.dbMovedToRac === 'true' ? 'selected' : ''}>Yes</option>
                            <option value="false" ${columnFilters.dbMovedToRac === 'false' ? 'selected' : ''}>No</option>
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Description</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Description" 
                               data-column="dbDesc"
                               value="${columnFilters.dbDesc || ''}">
                    </div>
                    
                    <!-- Second Row -->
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
        <table id="databasesTable" class="table card-table table-vcenter text-nowrap table-striped" style="width: 100%; table-layout: auto;">
            <thead class="thead-light">
                <tr>
                    <th class="text-center hidden-column">ID</th>
                    <th class="text-center" style="width: 5%;">S.No</th>
                    <th class="text-center" style="width: 15%;">Database Name</th>
                    <th class="text-center" style="width: 15%;">Server</th>
                    <th class="text-center" style="width: 10%;">Database Type</th>
                    <th class="text-center" style="width: 10%;">Need To Move RAC</th>
                    <th class="text-center" style="width: 10%;">Moved To RAC</th>
                    <th class="text-center" style="width: 15%;">Description</th>
                    <th class="text-center" style="width: 8%;">Active</th>
                    <th class="text-end" style="width: 12%;">
                        Actions
                        <a href="#" class="ms-5 text-info table-download-btn" title="Download Table Data">
                            <i class="fa fa-download"></i>
                        </a>
                    </th>
                </tr>
            </thead>
            <tbody>`;

    // Keep your existing data rendering code here...
    // [Table rows code remains the same]

    // Check if we have data to display - PRESERVE TABLE STRUCTURE
    if (!data || data.length === 0) {
        // Show "no matching records found" but keep table structure
        const colSpan = 10; // Total number of columns
        html += `
            <tr>
                <td colspan="${colSpan}" class="text-center py-4">
                    <div class="alert alert-warning mb-0" style="border: none; background-color: #fff3cd; color: #856404;">
                        <i class="fas fa-exclamation-triangle me-2"></i>
                        No matching records found. Try adjusting your search criteria.
                    </div>
                </td>
            </tr>`;
    } else {
        // Render actual data rows
        data.forEach((item, index) => {
            try {
                const serialNumber = startingSerialNumber + index;
                const serverName = window.serverNames[item.serverId] || 'Unknown';
                const dbType = item.dbTypeId === 1 ? "Oracle" : "SQL Server";
                const needToMoveRac = item.dbNeedToMoveToRac ? "Yes" : "No";
                const movedToRac = item.dbMovedToRac ? "Yes" : "No";
                const status = getActiveText(item.isActive);

                html += `
                <tr>
                    <td class="text-center hidden-column">${item.id}</td>
                    <td class="text-center">${serialNumber}</td>
                    <td class="text-center" title="${item.dbName || ''}">${item.dbName || ''}</td>
                    <td class="text-center" title="${serverName}">${serverName}</td>
                    <td class="text-center">${dbType}</td>
                    <td class="text-center">${needToMoveRac}</td>
                    <td class="text-center">${movedToRac}</td>
                    <td class="text-center" title="${item.dbDesc || ''}">${item.dbDesc || ''}</td>
                    <td class="text-center">${status}</td>
                    <td class="text-end">
                        <a href="#" data-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                            <i class="fa fa-eye"></i> View
                        </a>
                        <a href="#" data-id="${item.id}" data-name="${item.dbName}" class="btn btn-sm btn-danger deleteBtn">
                            <i class="fa fa-trash"></i> Delete
                        </a>
                    </td>
                </tr>`;
            } catch (error) {
                console.error('Error rendering database item:', error, 'Item:', item);
            }
        });
    }

    html += `</tbody></table></div>`;
    container.innerHTML = html;

    // ADD COMPREHENSIVE STYLING TO MATCH APPLICATION, SERVERS, AND CONFIGURATION PAGES
    //$("<style>")
    //    .prop("type", "text/css")
    //    .html(`
    //        #databasesTable th, #databasesTable td {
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

    // Setup using utility functions
    setupColumnFilters('#filterPanel');
    setupSelect2();
    setupSearchButton('#searchBtn', performSearch, getSearchCriteria);

    // Setup Clear All button using event delegation
    $('#clearFiltersBtn').off('click').on('click', function () {
        const initialFilters = {
            dbName: '',
            dbDesc: '',
            dbTypeId: '',
            serverId: '',
            isActive: '',
            dbNeedToMoveToRac: '',
            dbMovedToRac: ''
        };

        // Call the utility function
        clearAllFilters(initialFilters, loadDatabases, '#filterPanel');
    });

    // Only restore focused element for pages with filter panels
    if ($('#filterPanel').length > 0) {
        restoreFocusedElement('#filterPanel');
    }

    // Setup Excel download handler with search state awareness
    setupAdvancedExcelDownloadHandler(prepareDataForExport, { tableName: 'Databases' });
}

// Get current search criteria
function getSearchCriteria() {
    return {
        dbName: $('#filterPanel input[data-column="dbName"]').val(),
        dbDesc: $('#filterPanel input[data-column="dbDesc"]').val(),
        dbTypeId: $('#filterPanel select[data-column="dbTypeId"]').val(),
        serverId: $('#filterServerSelect').val(),
        isActive: $('#filterPanel select[data-column="isActive"]').val(),
        dbNeedToMoveToRac: $('#filterPanel select[data-column="dbNeedToMoveToRac"]').val(),
        dbMovedToRac: $('#filterPanel select[data-column="dbMovedToRac"]').val()
    };
}

function performSearch(criteria) {
    // Build search parameters
    const searchParams = new URLSearchParams();

    if (criteria.dbName) searchParams.append('dbName', criteria.dbName);
    if (criteria.dbDesc) searchParams.append('dbDesc', criteria.dbDesc);
    if (criteria.dbTypeId) searchParams.append('dbTypeId', criteria.dbTypeId);
    if (criteria.serverId) searchParams.append('serverId', criteria.serverId);
    if (criteria.isActive) {
        const isActive = criteria.isActive === 'true';
        searchParams.append('isActive', isActive);
    }
    if (criteria.dbNeedToMoveToRac) {
        const needToMoveRac = criteria.dbNeedToMoveToRac === 'true';
        searchParams.append('dbNeedToMoveToRac', needToMoveRac);
    }
    if (criteria.dbMovedToRac) {
        const movedToRac = criteria.dbMovedToRac === 'true';
        searchParams.append('dbMovedToRac', movedToRac);
    }

    $.ajax({
        url: `/Database/SearchDatabases?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            // Re-enable button
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            if (response.success) {
                // Set search state as active using utility function
                setSearchActive(criteria);
                processDatabasesData(response.data, 1, parseInt($('.displayCount').val()) || 15);
            } else {
                console.error('Search failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            // Re-enable button
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            console.error('Error searching databases:', error);
            showInfoDialog('Error', 'An error occurred while searching databases', 'error');
        }
    });
}

// Function to handle search with pagination (maintains search results)
function performSearchWithPagination(criteria, pageNumber, pageSize) {
    const searchParams = new URLSearchParams();

    if (criteria.dbName) searchParams.append('dbName', criteria.dbName);
    if (criteria.dbDesc) searchParams.append('dbDesc', criteria.dbDesc);
    if (criteria.dbTypeId) searchParams.append('dbTypeId', criteria.dbTypeId);
    if (criteria.serverId) searchParams.append('serverId', criteria.serverId);
    if (criteria.isActive) {
        const isActive = criteria.isActive === 'true';
        searchParams.append('isActive', isActive);
    }
    if (criteria.dbNeedToMoveToRac) {
        const needToMoveRac = criteria.dbNeedToMoveToRac === 'true';
        searchParams.append('dbNeedToMoveToRac', needToMoveRac);
    }
    if (criteria.dbMovedToRac) {
        const movedToRac = criteria.dbMovedToRac === 'true';
        searchParams.append('dbMovedToRac', movedToRac);
    }

    $.ajax({
        url: `/Database/SearchDatabases?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.success) {
                processDatabasesData(response.data, pageNumber, pageSize);
            } else {
                console.error('Search pagination failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            console.error('Error searching databases during pagination:', error);
            showInfoDialog('Error', 'An error occurred while searching databases', 'error');
        }
    });
}

function prepareDataForExport(data) {
    return data.map((item, index) => ({
        'Database Name': item.dbName || '',
        'Server': window.serverNames[item.serverId] || '',
        'Database Type': item.dbTypeId === 1 ? "Oracle" : "SQL Server",
        'Need To Move RAC': item.dbNeedToMoveToRac ? "Yes" : "No",
        'Moved To RAC': item.dbMovedToRac ? "Yes" : "No",
        'Description': item.dbDesc || '',
        'Status': item.isActive ? 'Active' : 'Inactive'
    }));
}

function getDatabasesCount() {
    $.ajax({
        url: '/Database/GetDatabasesCount',
        type: 'GET',
        success: function (count) {
            $(".doc-badge span").text(count);
        },
        error: function (error) {
            console.error('Error getting databases count:', error);
        }
    });
}

function getDatabaseById(id) {
    $.ajax({
        url: `/Database/GetDatabaseById?id=${id}`,
        type: 'GET',
        success: function (data) {
            clearValidationErrors();
            $("#txtDbName").val(data.dbName || "");
            $("#SelectedServerId").val(data.serverId || '').trigger('change');
            $("#DbTypeId").val(data.dbTypeId ? "1" : "0").trigger('change');
            $("#IsActive").val(data.isActive ? "1" : "0").trigger('change');
            $("#DbNeedToMoveToRac").val(data.dbNeedToMoveToRac ? "1" : "0").trigger('change');
            $("#DbMovedToRac").val(data.dbMovedToRac ? "1" : "0").trigger('change');
            $("#txtDbDesc").val(data.dbDesc || '');

            $("#adddatabase").data("databaseid", data.id);
            $("#adddatabase .modal-header-title h3").text("Edit Database");
            $("#btnSave span").text(" Update");
            $("#adddatabase").modal("show");
        },
        error: function (error) {
            console.error('Error fetching database:', error);
            showInfoDialog('Error', 'Failed to fetch database details', 'error');
        }
    });
}

function createDatabase(databaseData) {
    $.ajax({
        url: '/Database/CreateDatabase',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(databaseData),
        success: function (response) {
            loadDatabases();
            getDatabasesCount();
            showInfoDialog('Success', `Database "${databaseData.DbName}" created successfully`, 'success');
        },
        error: function (error) {
            console.error('Error creating database:', error);
            showInfoDialog('Error', 'Failed to create database', 'error');
        }
    });
}

function updateDatabase(databaseData) {
    $.ajax({
        url: '/Database/UpdateDatabase',
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(databaseData),
        success: function (response) {
            loadDatabases();
            showInfoDialog('Success', `Database "${databaseData.DbName}" updated successfully`, 'success');
        },
        error: function (error) {
            console.error('Error updating database:', error);
            showInfoDialog('Error', 'Failed to update database', 'error');
        }
    });
}

function deleteDatabase(id) {
    $.ajax({
        url: `/Database/DeleteDatabase?id=${id}`,
        type: 'DELETE',
        success: function (response) {
            loadDatabases();
            getDatabasesCount();
            showInfoDialog('Success', 'Database deleted successfully', 'success');
        },
        error: function (xhr) {
            let errorMessage = 'Failed to delete Database';
            try {
                let err = xhr.responseJSON?.error || JSON.parse(xhr.responseText).error;
                if (err) {
                    let inner = typeof err === "string" ? JSON.parse(err) : err;
                    errorMessage = inner.error || err;
                }
            } catch { }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function validateForm() {
    clearValidationErrors();
    let isValid = true;

    const requiredFields = [
        { field: "#txtDbName", message: "Database name is required" },
        { field: "#SelectedServerId", message: "Server is required" },
        { field: "#DbTypeId", message: "Database type is required" },
        { field: "#DbNeedToMoveToRac", message: "Need To Move RAC selection is required" },
        { field: "#DbMovedToRac", message: "Moved To RAC selection is required" },
        { field: "#IsActive", message: "Status is required" },
        { field: "#txtDbDesc", message: "Description is required" }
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