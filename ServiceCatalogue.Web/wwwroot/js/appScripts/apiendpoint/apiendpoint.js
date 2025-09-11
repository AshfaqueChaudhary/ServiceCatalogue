document.addEventListener("DOMContentLoaded", () => {
    // Initialize search state with API endpoint-specific filters
    initializeSearchState({
        endpointName: '',
        endpointPath: '',
        httpMethod: '',
        controllerName: '',
        actionName: '',
        description: '',
        applicationId: '',
        isActive: ''
    });

    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadApiEndpoints);
    setupRealTimeValidation();
    loadApiEndpoints();
    getApiEndpointsCount();
    setupSelect2();

    // Setup the search panel toggle using the new utility function
    setupSearchPanelToggle('#searchToggleBtn', '#filterPanel');

    // Setup default Select2 for status fields
    setupDefaultSelect2(['#ddlIsActive','#httpMethod','#ddlHttpMethod'], '#addApiEndpoint');

    // Reset modal on open
    $('.btn-add').click(function () {
        $("#addApiEndpointForm")[0].reset();
        $("#addApiEndpoint").removeData("apiendpointid");
        $("#addApiEndpoint .modal-header-title h3").text("Add API Endpoint");
        $("#btnSave span").text(" Save");
        clearValidationErrors();
        $('#ddlApplication,#ddlHttpMethod, #ddlIsActive').val(null).trigger('change');
    });

    // Form submit handlers
    $("#addApiEndpointForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) return false;

        const apiEndpointId = $("#addApiEndpoint").data("apiendpointid");
        const apiEndpointData = {
            EndpointName: $("#txtEndpointName").val().trim(),
            EndpointPath: $("#txtEndpointPath").val().trim(),
            HttpMethod: $("#ddlHttpMethod").val(),
            ControllerName: $("#txtControllerName").val().trim() || null,
            ActionName: $("#txtActionName").val().trim() || null,
            Description: $("#txtDescription").val().trim() || null,
            ApplicationId: parseInt($("#ddlApplication").val(), 10),
            IsActive: $("#ddlIsActive").val() === "true",
            CreatedBy: 1
        };

        if (apiEndpointId) {
            apiEndpointData.Id = apiEndpointId;
            apiEndpointData.LastUpdatedBy = 1;
            updateApiEndpoint(apiEndpointData);
        } else {
            createApiEndpoint(apiEndpointData);
        }
        $("#addApiEndpoint").modal("hide");
    });

    // View button
    $('#tabledisplaydata').on('click', '.viewBtn', function () {
        const id = $(this).data("id");
        getApiEndpointById(id);
    });

    // Delete button
    $('#tabledisplaydata').on('click', '.deleteBtn', function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        showConfirmDialog(name, () => {
            deleteApiEndpoint(id);
        }, 'delete');
    });
});

function setupSelect2() {
    $('#ddlApplication').select2({
        dropdownParent: $('#addApiEndpoint'),
        placeholder: "Search and Select an application...",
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
        { selector: '#filterApplicationSelect', placeholder: 'Search by Application...', filterKey: 'applicationId' }
    ]);
}

// Simplified loadApiEndpoints using utility function
function loadApiEndpoints() {
    // Ensure global variables are initialized
    if (typeof window.applicationNames === 'undefined' || !window.applicationNames) {
        window.applicationNames = {};
        console.warn('applicationNames not properly initialized, using empty object');
    }
    if (typeof window.httpMethodNames === 'undefined' || !window.httpMethodNames) {
        window.httpMethodNames = {};
        console.warn('httpMethodNames not properly initialized, using empty object');
    }

    // Use utility function for search-aware data loading
    loadDataWithSearchState(getAllApiEndpoints, performSearchWithPagination);
}

function getAllApiEndpoints(pageNumber, pageSize) {
    $.ajax({
        url: '/ApiEndpoints/GetAllApiEndpoints',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            // Reset search state when loading all data
            clearSearchState();
            processApiEndpointsData(data, pageNumber, pageSize);
        },
        error: function (error) {
            console.error('Error loading API endpoints:', error);
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading API endpoints from server</div>');
        }
    });
}

function processApiEndpointsData(data, pageNumber, pageSize) {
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
    const paginatedApiEndpoints = data.slice(startIndex, startIndex + pageSize);

    try {
        renderApiEndpoints(paginatedApiEndpoints);
    } catch (error) {
        console.error('Error rendering API endpoints:', error);
        $('#tabledisplaydata').html('<div class="alert alert-danger">Error rendering API endpoints. Please check the console for details.</div>');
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

function renderApiEndpoints(data) {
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
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Endpoint Name</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Endpoint Name" 
                               data-column="endpointName"
                               value="${columnFilters.endpointName || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Endpoint Path</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Endpoint Path" 
                               data-column="endpointPath"
                               value="${columnFilters.endpointPath || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">HTTP Method</label>
                        <select class="form-select form-select-sm" data-column="httpMethod">
                            <option value="">All Methods</option>
                            <option value="GET" ${columnFilters.httpMethod === 'GET' ? 'selected' : ''}>GET</option>
                            <option value="POST" ${columnFilters.httpMethod === 'POST' ? 'selected' : ''}>POST</option>
                            <option value="PUT" ${columnFilters.httpMethod === 'PUT' ? 'selected' : ''}>PUT</option>
                            <option value="DELETE" ${columnFilters.httpMethod === 'DELETE' ? 'selected' : ''}>DELETE</option>
                            <option value="PATCH" ${columnFilters.httpMethod === 'PATCH' ? 'selected' : ''}>PATCH</option>
                            <option value="HEAD" ${columnFilters.httpMethod === 'HEAD' ? 'selected' : ''}>HEAD</option>
                            <option value="OPTIONS" ${columnFilters.httpMethod === 'OPTIONS' ? 'selected' : ''}>OPTIONS</option>
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Controller</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Controller" 
                               data-column="controllerName"
                               value="${columnFilters.controllerName || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Action</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Action" 
                               data-column="actionName"
                               value="${columnFilters.actionName || ''}">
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
        <table id="apiEndpointsTable" class="table card-table table-vcenter text-nowrap table-striped" style="width: 100%; table-layout: auto;">
            <thead class="thead-light">
                <tr>
                    <th class="text-center hidden-column">ID</th>
                    <th class="text-center" style="width: 5%;">S.No</th>
                    <th class="text-center" style="width: 10%;">Endpoint Name</th>
                    <th class="text-center" style="width: 8%;">Method</th>
                    <th class="text-center" style="width: 15%;">Path</th>
                    <th class="text-center" style="width: 10%;">Controller</th>
                    <th class="text-center" style="width: 10%;">Action Name</th>
                    <th class="text-center" style="width: 12%;">Application</th>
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

    // Check if we have data to display - PRESERVE TABLE STRUCTURE
    if (!data || data.length === 0) {
        const colSpan = 9; // Total number of columns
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
                const applicationName = window.applicationNames[item.applicationId] || 'Unknown';
                const methodBadge = getHttpMethodBadge(item.httpMethod);
                //const statusBadge = item.isActive ? 
                //    '<span class="badge bg-success">Active</span>' : 
                //    '<span class="badge bg-danger">Inactive</span>';

                html += `
                <tr>
                    <td class="text-center hidden-column">${item.id}</td>
                    <td class="text-center">${serialNumber}</td>
                    <td class="text-center" title="${item.endpointName || ''}">${item.endpointName || ''}</td>
                    <td class="text-center">${methodBadge}</td>
                    <td class="text-center" title="${item.endpointPath || ''}">
                        <code class="text-primary">${escapeHtml(item.endpointPath || '')}</code>
                    </td>
                    <td class="text-center" title="${item.controllerName || ''}">${item.controllerName || ''}</td>
                    <td class="text-center" title="${item.actionName || ''}">${item.actionName || ''}</td>
                    <td class="text-center" title="${applicationName}">${applicationName}</td>
                    <td class="text-center" title="${item.description || ''}">${item.description || ''}</td>
                    <td class="text-center">${getActiveText(item.isActive)}</td>
                    <td class="text-end">
                        <a href="#" data-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                            <i class="fa fa-eye"></i> View
                        </a>
                        <a href="#" data-id="${item.id}" data-name="${item.endpointName}" class="btn btn-sm btn-danger deleteBtn">
                            <i class="fa fa-trash"></i> Delete
                        </a>
                    </td>
                </tr>`;
            } catch (error) {
                console.error('Error rendering API endpoint item:', error, 'Item:', item);
            }
        });
    }

    html += `</tbody></table></div>`;
    container.innerHTML = html;

    // Setup using utility functions
    setupColumnFilters('#filterPanel');
    setupSelect2();
    setupSearchButton('#searchBtn', performSearch, getSearchCriteria);

    // Setup Clear All button using event delegation
    $('#clearFiltersBtn').off('click').on('click', function () {
        const initialFilters = {
            endpointName: '',
            endpointPath: '',
            httpMethod: '',
            controllerName: '',
            actionName: '',
            description: '',
            applicationId: '',
            isActive: ''
        };

        // Call the utility function
        clearAllFilters(initialFilters, loadApiEndpoints, '#filterPanel');
    });

    // Only restore focused element for pages with filter panels
    if ($('#filterPanel').length > 0) {
        restoreFocusedElement('#filterPanel');
    }

    // Setup Excel download handler with search state awareness
    setupAdvancedExcelDownloadHandler(prepareDataForExport, { tableName: 'ApiEndpoints' });
}

// Get HTTP method badge
function getHttpMethodBadge(method) {
    const methodUpper = method ? method.toUpperCase() : 'UNKNOWN';
    const badgeClasses = {
        'GET': 'bg-success',
        'POST': 'bg-primary',
        'PUT': 'bg-warning',
        'DELETE': 'bg-danger',
        'PATCH': 'bg-info',
        'HEAD': 'bg-secondary',
        'OPTIONS': 'bg-dark'
    };
    
    const badgeClass = badgeClasses[methodUpper] || 'bg-secondary';
    return `<span class="badge ${badgeClass}">${methodUpper}</span>`;
}

// Get current search criteria
function getSearchCriteria() {
    return {
        endpointName: $('#filterPanel input[data-column="endpointName"]').val(),
        endpointPath: $('#filterPanel input[data-column="endpointPath"]').val(),
        httpMethod: $('#filterPanel select[data-column="httpMethod"]').val(),
        controllerName: $('#filterPanel input[data-column="controllerName"]').val(),
        actionName: $('#filterPanel input[data-column="actionName"]').val(),
        description: $('#filterPanel input[data-column="description"]').val(),
        applicationId: $('#filterApplicationSelect').val(),
        isActive: $('#filterPanel select[data-column="isActive"]').val()
    };
}

function performSearch(criteria) {
    // Build search parameters
    const searchParams = new URLSearchParams();

    if (criteria.endpointName) searchParams.append('endpointName', criteria.endpointName);
    if (criteria.endpointPath) searchParams.append('endpointPath', criteria.endpointPath);
    if (criteria.httpMethod) searchParams.append('httpMethod', criteria.httpMethod);
    if (criteria.controllerName) searchParams.append('controllerName', criteria.controllerName);
    if (criteria.actionName) searchParams.append('actionName', criteria.actionName);
    if (criteria.description) searchParams.append('description', criteria.description);
    if (criteria.applicationId) searchParams.append('applicationId', criteria.applicationId);
    if (criteria.isActive) {
        const isActive = criteria.isActive === 'true';
        searchParams.append('isActive', isActive);
    }

    $.ajax({
        url: `/ApiEndpoints/SearchApiEndpoints?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            // Re-enable button
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            if (response.success) {
                // Set search state as active using utility function
                setSearchActive(criteria);
                processApiEndpointsData(response.data, 1, parseInt($('.displayCount').val()) || 15);
            } else {
                console.error('Search failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            // Re-enable button
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            console.error('Error searching API endpoints:', error);
            showInfoDialog('Error', 'An error occurred while searching API endpoints', 'error');
        }
    });
}

// Function to handle search with pagination (maintains search results)
function performSearchWithPagination(criteria, pageNumber, pageSize) {
    const searchParams = new URLSearchParams();

    if (criteria.endpointName) searchParams.append('endpointName', criteria.endpointName);
    if (criteria.endpointPath) searchParams.append('endpointPath', criteria.endpointPath);
    if (criteria.httpMethod) searchParams.append('httpMethod', criteria.httpMethod);
    if (criteria.controllerName) searchParams.append('controllerName', criteria.controllerName);
    if (criteria.actionName) searchParams.append('actionName', criteria.actionName);
    if (criteria.description) searchParams.append('description', criteria.description);
    if (criteria.applicationId) searchParams.append('applicationId', criteria.applicationId);
    if (criteria.isActive) {
        const isActive = criteria.isActive === 'true';
        searchParams.append('isActive', isActive);
    }

    $.ajax({
        url: `/ApiEndpoints/SearchApiEndpoints?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.success) {
                processApiEndpointsData(response.data, pageNumber, pageSize);
            } else {
                console.error('Search pagination failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            console.error('Error searching API endpoints during pagination:', error);
            showInfoDialog('Error', 'An error occurred while searching API endpoints', 'error');
        }
    });
}

function prepareDataForExport(data) {
    return data.map((item, index) => ({
        'Endpoint Name': item.endpointName || '',
        'HTTP Method': item.httpMethod || '',
        'Endpoint Path': item.endpointPath || '',
        'Controller': item.controllerName || '',
        'Action': item.actionName || '',
        'Application': window.applicationNames[item.applicationId] || 'Unknown',
        'Description': item.description || '',
        'Status': item.isActive ? 'Active' : 'Inactive'
    }));
}

function getApiEndpointsCount() {
    $.ajax({
        url: '/ApiEndpoints/GetApiEndpointsCount',
        type: 'GET',
        success: function (count) {
            $(".doc-badge span").text(count);
        },
        error: function (error) {
            console.error('Error getting API endpoints count:', error);
        }
    });
}

function getApiEndpointById(id) {
    $.ajax({
        url: `/ApiEndpoints/GetApiEndpointById/${id}`,
        type: 'GET',
        success: function (data) {
            clearValidationErrors();
            $("#txtEndpointName").val(data.endpointName || "");
            $("#txtEndpointPath").val(data.endpointPath || "");
            $("#ddlHttpMethod").val(data.httpMethod || "").trigger('change');;
            $("#txtControllerName").val(data.controllerName || "");
            $("#txtActionName").val(data.actionName || "");
            $("#txtDescription").val(data.description || "");

            // Set application ID
            if (data.applicationId) {
                if ($("#ddlApplication option[value='" + data.applicationId + "']").length === 0) {
                    const appName = data.applicationName || 'Unknown Application';
                    const newOption = new Option(appName, data.applicationId, true, true);
                    $("#ddlApplication").append(newOption);
                }
                $("#ddlApplication").val(data.applicationId).trigger('change');
            }

            $("#ddlIsActive").val(data.isActive ? "true" : "false").trigger('change');

            $("#addApiEndpoint").data("apiendpointid", data.id);
            $("#addApiEndpoint .modal-header-title h3").text("Edit API Endpoint");
            $("#btnSave span").text(" Update");
            $("#addApiEndpoint").modal("show");
        },
        error: function (error) {
            console.error('Error fetching API endpoint:', error);
            showInfoDialog('Error', 'Failed to fetch API endpoint details', 'error');
        }
    });
}

function createApiEndpoint(apiEndpointData) {
    $.ajax({
        url: '/ApiEndpoints/CreateApiEndpoint',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(apiEndpointData),
        success: function (response) {
            loadApiEndpoints();
            getApiEndpointsCount();
            showInfoDialog('Success', `API Endpoint "${apiEndpointData.EndpointName}" created successfully`, 'success');
        },
        error: function (xhr) {
            let errorMessage = 'Failed to create API endpoint';
            try {
                errorMessage = xhr.responseJSON?.message || JSON.parse(xhr.responseText).message || errorMessage;
            } catch { }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function updateApiEndpoint(apiEndpointData) {
    $.ajax({
        url: '/ApiEndpoints/UpdateApiEndpoint',
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(apiEndpointData),
        success: function (response) {
            loadApiEndpoints();
            showInfoDialog('Success', `API Endpoint "${apiEndpointData.EndpointName}" updated successfully`, 'success');
        },
        error: function (xhr) {
            let errorMessage = 'Failed to Update API Endpoint';
            try {
                errorMessage = xhr.responseJSON?.error || JSON.parse(xhr.responseText).error || JSON.parse(xhr.responseText).message;
            } catch { }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function deleteApiEndpoint(id) {
    $.ajax({
        url: `/ApiEndpoints/DeleteApiEndpoint/${id}`,
        type: 'DELETE',
        success: function (response) {
            loadApiEndpoints();
            getApiEndpointsCount();
            showInfoDialog('Success', 'API Endpoint deleted successfully', 'success');
        },
        error: function (xhr) {
            let errorMessage = 'Failed to delete API Endpoint';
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
        { field: "#txtEndpointName", message: "Endpoint name is required" },
        { field: "#txtEndpointPath", message: "Endpoint path is required" },
        { field: "#ddlHttpMethod", message: "HTTP method is required" },
        { field: "#ddlApplication", message: "Application is required" },
        { field: "#ddlIsActive", message: "Status is required" },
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

// Utility functions
function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

// Modal event handlers
$('#addApiEndpoint').on('hidden.bs.modal', function () {
    $("#addApiEndpointForm")[0].reset();
    $("#addApiEndpoint").removeData("apiendpointid");
    $("#addApiEndpoint .modal-title").text("Add API Endpoint");
    $("#btnSave span").text(" Save");
    clearValidationErrors();
    $('#ddlApplication, #ddlIsActive').val(null).trigger('change');
});