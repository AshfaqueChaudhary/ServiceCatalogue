document.addEventListener("DOMContentLoaded", () => {
    // Initialize search state with domain-specific filters
    initializeSearchState({
        domainName: '',
        description: '',
        serverId: '',
        applicationId: '',
        isActive: ''
    });

    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadDomains);
    setupRealTimeValidation();
    loadDomains();
    getDomainsCount();
    setupSelect2();

    // Setup the search panel toggle using the new utility function
    setupSearchPanelToggle('#searchToggleBtn', '#filterPanel');

    // Setup default Select2 for status fields
    setupDefaultSelect2(['#IsActive'], '#adddomain');

    // Reset modal on open
    $('.btn-add').click(function () {
        $("#addDomainForm")[0].reset();
        $("#adddomain").removeData("domainid");
        $("#adddomain .modal-header-title h3").text("Add Domain");
        $("#btnSave span").text(" Save");
        clearValidationErrors();
        $('#SelectedServerId, #SelectedApplicationId, #IsActive').val(null).trigger('change');
    });

    // Form submit handlers
    $("#addDomainForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) return false;

        const domainId = $("#adddomain").data("domainid");
        const domainData = {
            DomainName: $("#txtDomainName").val().trim(),
            Description: $("#txtDescription").val().trim(),
            ServerId: parseInt($("#SelectedServerId").val()),
            ApplicationId: $("#SelectedApplicationId").val() !== "-1" ? parseInt($("#SelectedApplicationId").val()) : null,
            IsActive: $("#IsActive").val() === "1",
            CreatedBy: 1
        };

        if (domainId) {
            domainData.Id = domainId;
            domainData.LastUpdatedUser = 1;
            updateDomain(domainData);
        } else {
            createDomain(domainData);
        }
        $("#adddomain").modal("hide");
    });

    // View button
    $('#tabledisplaydata').on('click', '.viewBtn', function () {
        const id = $(this).data("id");
        getDomainById(id);
    });

    // Delete button
    $('#tabledisplaydata').on('click', '.deleteBtn', function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        showConfirmDialog(name, () => {
            deleteDomain(id);
        }, 'delete');
    });
});

function setupSelect2() {
    $('#SelectedServerId').select2({
        dropdownParent: $('#adddomain'),
        placeholder: "Search and Select a server...",
        allowClear: true,
        width: '100%',
        theme: 'default'
    }).on('select2:open', function () {
        setTimeout(function () {
            $('.select2-container--open .select2-search__field').css('padding-right', '20px');
        }, 0);
    });

    $('#SelectedApplicationId').select2({
        dropdownParent: $('#adddomain'),
        placeholder: "Search and Select a application...",
        allowClear: true,
        width: '100%',
        theme: 'default'
    });

    /*setupDefaultSelect2(['#IsActive'], '#adddomain');*/

    // Setup filter dropdowns using utility function
    setupFilterSelect2Dropdowns([
        { selector: '#filterServerSelect', placeholder: 'Search by Server...', filterKey: 'serverId' },
        { selector: '#filterApplicationSelect', placeholder: 'Search by Application...', filterKey: 'applicationId' }
    ]);
}

// Simplified loadDomains using utility function
function loadDomains() {
    // Ensure global variables are initialized
    if (typeof window.serverNames === 'undefined' || !window.serverNames) {
        window.serverNames = {};
        console.warn('serverNames not properly initialized, using empty object');
    }
    if (typeof window.applicationNames === 'undefined' || !window.applicationNames) {
        window.applicationNames = {};
        console.warn('applicationNames not properly initialized, using empty object');
    }

    // Use utility function for search-aware data loading
    loadDataWithSearchState(getAllDomains, performSearchWithPagination);
}

function getAllDomains(pageNumber, pageSize) {
    $.ajax({
        url: '/Domains/GetAllDomains',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            // Reset search state when loading all data
            clearSearchState();
            processDomainsData(data, pageNumber, pageSize);
        },
        error: function (error) {
            console.error('Error loading domains:', error);
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading domains from server</div>');
        }
    });
}

function processDomainsData(data, pageNumber, pageSize) {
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
    const paginatedDomains = data.slice(startIndex, startIndex + pageSize);

    try {
        renderDomains(paginatedDomains);
    } catch (error) {
        console.error('Error rendering domains:', error);
        $('#tabledisplaydata').html('<div class="alert alert-danger">Error rendering domains. Please check the console for details.</div>');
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

function renderDomains(data) {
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
    const applicationOptionsHtml = buildSelectOptionsHtml(window.applicationNames, 'applicationId', 'All Applications');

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
                    <!-- All 5 filters in one row -->
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Domain Name</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Domain Name" 
                               data-column="domainName"
                               value="${columnFilters.domainName || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Server</label>
                        <select class="form-control searchable-select" id="filterServerSelect" data-column="serverId">
                            ${serverOptionsHtml}
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Application</label>
                        <select class="form-control searchable-select" id="filterApplicationSelect" data-column="applicationId">
                            ${applicationOptionsHtml}
                        </select>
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
        <table id="domainsTable" class="table card-table table-vcenter text-nowrap table-striped" style="width: 100%; table-layout: auto;">
            <thead class="thead-light">
                <tr>
                    <th class="text-center hidden-column">ID</th>
                    <th class="text-center" style="width: 8%;">S.No</th>
                    <th class="text-center" style="width: 20%;">Domain Name</th>
                    <th class="text-center" style="width: 20%;">Server</th>
                    <th class="text-center" style="width: 20%;">Application</th>
                    <th class="text-center" style="width: 20%;">Description</th>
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

    // Check if we have data to display - PRESERVE TABLE STRUCTURE
    if (!data || data.length === 0) {
        // Show "no matching records found" but keep table structure
        const colSpan = 8; // Total number of columns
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
                const status = getActiveText(item.isActive);
                const serverName = window.serverNames[item.serverId] || 'Unknown';
                const applicationName = item.applicationId ? (window.applicationNames[item.applicationId] || 'Unknown') : 'N/A';

                html += `
                <tr>
                    <td class="text-center hidden-column">${item.id}</td>
                    <td class="text-center">${serialNumber}</td>
                    <td class="text-center" title="${item.domainName || ''}">${item.domainName || ''}</td>
                    <td class="text-center" title="${serverName}">${serverName}</td>
                    <td class="text-center" title="${applicationName}">${applicationName}</td>
                    <td class="text-center" title="${item.description || ''}">${item.description || ''}</td>
                    <td class="text-center">${status}</td>
                    <td class="text-end">
                        <a href="#" data-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                            <i class="fa fa-eye"></i> View
                        </a>
                        <a href="#" data-id="${item.id}" data-name="${item.domainName}" class="btn btn-sm btn-danger deleteBtn">
                            <i class="fa fa-trash"></i> Delete
                        </a>
                    </td>
                </tr>`;
            } catch (error) {
                console.error('Error rendering domain item:', error, 'Item:', item);
            }
        });
    }

    html += `</tbody></table></div>`;
    container.innerHTML = html;

    // ADD COMPREHENSIVE STYLING TO MATCH OTHER PAGES
    //$("<style>")
    //    .prop("type", "text/css")
    //    .html(`
    //        #domainsTable th, #domainsTable td {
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
            domainName: '',
            description: '',
            serverId: '',
            applicationId: '',
            isActive: ''
        };

        // Call the utility function
        clearAllFilters(initialFilters, loadDomains, '#filterPanel');
    });

    // Only restore focused element for pages with filter panels
    if ($('#filterPanel').length > 0) {
        restoreFocusedElement('#filterPanel');
    }

    // Setup Excel download handler with search state awareness
    setupAdvancedExcelDownloadHandler(prepareDataForExport, { tableName: 'Domains' });
}

// Get current search criteria
function getSearchCriteria() {
    return {
        domainName: $('#filterPanel input[data-column="domainName"]').val(),
        description: $('#filterPanel input[data-column="description"]').val(),
        serverId: $('#filterServerSelect').val(),
        applicationId: $('#filterApplicationSelect').val(),
        isActive: $('#filterPanel select[data-column="isActive"]').val()
    };
}

function performSearch(criteria) {
    // Build search parameters
    const searchParams = new URLSearchParams();

    if (criteria.domainName) searchParams.append('domainName', criteria.domainName);
    if (criteria.description) searchParams.append('description', criteria.description);
    if (criteria.serverId) searchParams.append('serverId', criteria.serverId);
    if (criteria.applicationId) searchParams.append('applicationId', criteria.applicationId);
    if (criteria.isActive) {
        const isActive = criteria.isActive === 'true';
        searchParams.append('isActive', isActive);
    }

    $.ajax({
        url: `/Domains/SearchDomains?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            // Re-enable button
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            if (response.success) {
                // Set search state as active using utility function
                setSearchActive(criteria);
                processDomainsData(response.data, 1, parseInt($('.displayCount').val()) || 15);
            } else {
                console.error('Search failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            // Re-enable button
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            console.error('Error searching domains:', error);
            showInfoDialog('Error', 'An error occurred while searching domains', 'error');
        }
    });
}

// Function to handle search with pagination (maintains search results)
function performSearchWithPagination(criteria, pageNumber, pageSize) {
    const searchParams = new URLSearchParams();

    if (criteria.domainName) searchParams.append('domainName', criteria.domainName);
    if (criteria.description) searchParams.append('description', criteria.description);
    if (criteria.serverId) searchParams.append('serverId', criteria.serverId);
    if (criteria.applicationId) searchParams.append('applicationId', criteria.applicationId);
    if (criteria.isActive) {
        const isActive = criteria.isActive === 'true';
        searchParams.append('isActive', isActive);
    }

    $.ajax({
        url: `/Domains/SearchDomains?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.success) {
                processDomainsData(response.data, pageNumber, pageSize);
            } else {
                console.error('Search pagination failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            console.error('Error searching domains during pagination:', error);
            showInfoDialog('Error', 'An error occurred while searching domains', 'error');
        }
    });
}

function prepareDataForExport(data) {
    return data.map((item, index) => ({
        'Domain Name': item.domainName || '',
        'Server': window.serverNames[item.serverId] || 'Unknown',
        'Application': item.applicationId ? (window.applicationNames[item.applicationId] || 'Unknown') : 'N/A',
        'Description': item.description || '',
        'Status': item.isActive ? 'Active' : 'Inactive'
    }));
}

function getDomainsCount() {
    $.ajax({
        url: '/Domains/GetDomainCount',
        type: 'GET',
        success: function (count) {
            $(".doc-badge span").text(count);
        },
        error: function (error) {
            console.error('Error getting domains count:', error);
        }
    });
}

function getDomainById(id) {
    $.ajax({
        url: `/Domains/GetDomainById?id=${id}`,
        type: 'GET',
        success: function (data) {
            clearValidationErrors();
            $("#txtDomainName").val(data.domainName);
            $("#txtDescription").val(data.description || '');
            $("#IsActive").val(data.isActive ? "1" : "0").trigger('change');

            // Set server ID
            if (data.serverId) {
                if ($("#SelectedServerId option[value='" + data.serverId + "']").length === 0) {
                    const serverName = data.serverName || 'Unknown Server';
                    const newOption = new Option(serverName, data.serverId, true, true);
                    $("#SelectedServerId").append(newOption);
                }
                $("#SelectedServerId").val(data.serverId).trigger('change');
            }

            // Set application ID
            if (data.applicationId) {
                if ($("#SelectedApplicationId option[value='" + data.applicationId + "']").length === 0) {
                    const appName = data.applicationName || 'Unknown Application';
                    const newOption = new Option(appName, data.applicationId, true, true);
                    $("#SelectedApplicationId").append(newOption);
                }
                $("#SelectedApplicationId").val(data.applicationId).trigger('change');
            } else {
                $("#SelectedApplicationId").val(null).trigger('change');
            }

            $("#adddomain").data("domainid", data.id);
            $("#adddomain .modal-header-title h3").text("Edit Domain");
            $("#btnSave span").text(" Update");
            $("#adddomain").modal("show");
        },
        error: function (error) {
            console.error('Error fetching domain:', error);
            showInfoDialog('Error', 'Failed to fetch domain details', 'error');
        }
    });
}

function createDomain(domainData) {
    $.ajax({
        url: '/Domains/CreateDomain',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(domainData),
        success: function (response) {
            loadDomains();
            getDomainsCount();
            showInfoDialog('Success', `Domain "${domainData.DomainName}" created successfully`, 'success');
        },
        error: function (xhr, status, error) {
            console.error('Error creating domain:', error);
            let errorMessage = 'Failed to create domain';

            if (xhr.responseJSON && xhr.responseJSON.message) {
                errorMessage = xhr.responseJSON.message;
            } else if (xhr.responseText) {
                try {
                    const errorObj = JSON.parse(xhr.responseText);
                    if (errorObj.message) {
                        errorMessage = errorObj.message;
                    }
                } catch (e) {
                    // Parsing failed, use default message
                }
            }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function updateDomain(domainData) {
    $.ajax({
        url: '/Domains/UpdateDomain',
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(domainData),
        success: function (response) {
            loadDomains();
            showInfoDialog('Success', `Domain "${domainData.DomainName}" updated successfully`, 'success');
        },
        error: function (xhr, status, error) {
            console.error('Error updating domain:', error);
            let errorMessage = 'Failed to update domain';

            if (xhr.responseJSON && xhr.responseJSON.message) {
                errorMessage = xhr.responseJSON.message;
            } else if (xhr.responseText) {
                try {
                    const errorObj = JSON.parse(xhr.responseText);
                    if (errorObj.message) {
                        errorMessage = errorObj.message;
                    }
                } catch (e) {
                    // Parsing failed, use default message
                }
            }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function deleteDomain(id) {
    $.ajax({
        url: `/Domains/DeleteDomain?id=${id}`,
        type: 'DELETE',
        success: function (response) {
            loadDomains();
            getDomainsCount();
            showInfoDialog('Success', 'Domain deleted successfully', 'success');
        },
        error: function (xhr) {
            let errorMessage = 'Failed to delete Domain';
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
        { field: "#txtDomainName", message: "Domain Name is required" },
        { field: "#SelectedServerId", message: "Server is required" },
        { field: "#SelectedApplicationId", message: "Application is required" },
        { field: "#txtDescription", message: "Description is required" },
        { field: "#IsActive", message: "Status is required" }
    ];

    requiredFields.forEach(item => {
        const $field = $(item.field);
        if (!$field.val() || $field.val().trim() === "" || $field.val() === "-1") {
            if ($field.hasClass('select2-hidden-accessible')) {
                $field.parent().append(`<small class="text-danger error-text">${item.message}</small>`);
            } else {
                $field.after(`<small class="text-danger error-text">${item.message}</small>`);
            }
            isValid = false;
        }
    });

    return isValid;
}