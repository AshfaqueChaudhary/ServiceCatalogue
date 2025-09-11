document.addEventListener("DOMContentLoaded", () => {
    // Initialize search state with server-specific filters
    initializeSearchState({
        serverName: '',
        serverIP: '',
        osName: '',
        osVersionName: '',
        envName: '',
        serverTypeName: '',
        ownerName: '',
        zoneName: '',
        status: '',
        description: ''
    });

    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadServers);
    setupRealTimeValidation();
    loadServers();
    getServersCount();
    setupSelect2();

    // Setup the search panel toggle using the new utility function
    setupSearchPanelToggle('#searchToggleBtn', '#filterPanel');

    // Setup default Select2 for status field
    setupDefaultSelect2(['#IsActive'], '#addservers');

    // Safety: enforce editable modal for Super Admin on servers add modal
    $('#addservers').on('shown.bs.modal', function () {
        try {
            if (window.PermissionManager && typeof window.PermissionManager.isSuperAdmin === 'function' && window.PermissionManager.isSuperAdmin()) {
                // Ensure not read-only for Super Admin
                $(this).removeClass('read-only-modal');
                const $inputs = $(this).find('input, select, textarea');
                $inputs.prop('disabled', false).css('background-color', '');
                $('#btnSave').show();
                const hasId = $(this).data('serverId');
                const title = hasId ? 'Edit Server' : 'Add Server';
                $("#addservers .modal-header-title h3").text(title);
            }
        } catch (e) {
            console.warn('Super Admin enforce editable failed:', e);
        }
    });

    // Reset modal on open (Create mode)
    $('.btn-add').click(function () {
        $("#addServerForm")[0].reset();
        $("#addservers").removeData("serverId");
        $("#addservers .modal-header-title h3").text("Add Server");
        $("#btnSave span").text(" Save");
        clearValidationErrors();
        $('#SelectedOSId, #SelectedOSVersionId, #SelectedEnvId, #SelectedServerTypeId, #SelectedOwnerId, #SelectedServerZoneId, #IsActive').val(null).trigger('change');

        // Ensure form is editable and Save is visible for create
        setModalReadOnly(false);
        $('#btnSave').show();
    });

    // Form submit handlers
    $("#addServerForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) return false;

        const serverId = $("#addservers").data("serverId");
        const serverData = {
            Id: serverId || 0,
            ServerName: $("#ServerName").val().trim(),
            ServerIP: $("#ServerIP").val().trim(),
            ServerOSId: parseInt($("#SelectedOSId").val(), 10) || 0,
            serverZoneId: parseInt($("#SelectedServerZoneId").val(), 10) || 0,
            ServerOSVerId: parseInt($("#SelectedOSVersionId").val(), 10) || 0,
            ServerEnvId: parseInt($("#SelectedEnvId").val(), 10) || 0,
            ServerTypeId: parseInt($("#SelectedServerTypeId").val(), 10) || 0,
            ServerOwnerId: parseInt($("#SelectedOwnerId").val(), 10) || 0,
            Description: $("#Description").val().trim(),
            IsActive: $("#IsActive").val() === "1"
        };

        if (serverId) {
            updateServer(serverData);
        } else {
            insertServer(serverData);
        }
        $("#addservers").modal("hide");
    });

    // View button -> open modal; if user has edit permission, treat as edit
    $('#tabledisplaydata').on('click', '.viewBtn', function (e) {
        e.preventDefault();
        const id = $(this).data("server-id");
        const hasEdit = window.pagePermissions?.canEdit === true || window.pagePermissions?.canEdit === 'true';
        const mode = hasEdit ? 'edit' : 'view';
        getServerById(id, mode);
    });

    // Delete button
    $('#tabledisplaydata').on('click', '.deleteBtn', function () {
        const id = $(this).data("server-id");
        const row = $(this).closest("tr");
        const serverName = row.find('td:nth-child(3)').text().trim() + " : " + row.find('td:nth-child(4)').text().trim();
        showConfirmDialog(serverName, () => {
            deleteServer(id);
        }, 'delete');
    });
});

// Helper to switch modal to read-only or editable
function setModalReadOnly(isReadOnly) {
    const $modal = $('#addservers');
    const $inputs = $modal.find('input, select, textarea');
    if (isReadOnly) {
        $inputs.prop('disabled', true).css('background-color', '#e9ecef');
        $("#addservers .modal-header-title h3").text("View Server");
        $('#btnSave').hide(); // Only Cancel stays
    } else {
        $inputs.prop('disabled', false).css('background-color', '');
        $("#addservers .modal-header-title h3").text("Edit Server");
        $('#btnSave').show();
    }
}

function setupSelect2() {
    $("<style>")
        .prop("type", "text/css")
        .html(`
            .select2-results__option .checkbox-wrapper { display: flex; align-items: center; }
            .select2-results__option .checkbox-wrapper input { margin-right: 8px; }
            .select2-container--default .select2-results__option[aria-selected=true] { background-color: #f0f0f0 !important; }
            #filterPanel .select2-container { width: 100% !important; }
            #filterPanel .select2-container .select2-selection--single { height: 35px; font-size: 0.875rem; padding: 0.5rem 0.75rem; border-radius: 6px; border: 1px solid #ced4da; display: flex; align-items: center; position: relative; }
            #filterPanel .select2-container .select2-selection--single .select2-selection__rendered { padding: 0; line-height: normal; padding-right: 40px; }
            #filterPanel .select2-container .select2-selection--single .select2-selection__arrow { height: 100%; right: 8px; width: 20px; display: flex; align-items: center; justify-content: center; }
            #filterPanel .select2-container .select2-selection--single .select2-selection__clear { position: absolute; right: 30px; top: 50%; transform: translateY(-50%); font-size: 18px; line-height: 1; color: #999; cursor: pointer; width: 20px; height: 20px; display: flex; align-items: center; justify-content: center; z-index: 1; }
            #filterPanel .select2-container .select2-selection--single .select2-selection__clear:hover { color: #333; }
            #filterPanel .select2-container--default .select2-selection--single .select2-selection__rendered { padding-right: 50px; }
            #filterPanel .select2-container--focus .select2-selection--single { border-color: #86b7fe; box-shadow: 0 0 0 0.2rem rgba(13, 110, 253, 0.25); }
        `)
        .appendTo("head");

    $('#SelectedOSId').select2({ dropdownParent: $('#addservers'), placeholder: "Search and Select OS...", allowClear: true, width: '100%', theme: 'default' });
    $('#SelectedOSVersionId').select2({ dropdownParent: $('#addservers'), placeholder: "Search and Select OS Version...", allowClear: true, width: '100%', theme: 'default' });
    $('#SelectedEnvId').select2({ dropdownParent: $('#addservers'), placeholder: "Search and Select Environment...", allowClear: true, width: '100%', theme: 'default' });
    $('#SelectedServerTypeId').select2({ dropdownParent: $('#addservers'), placeholder: "Search and Select Server Type...", allowClear: true, width: '100%', theme: 'default' });
    $('#SelectedOwnerId').select2({ dropdownParent: $('#addservers'), placeholder: "Search and Select Owner...", allowClear: true, width: '100%', theme: 'default' });
    $('#SelectedServerZoneId').select2({ dropdownParent: $('#addservers'), placeholder: "Search and Select Zone...", allowClear: true, width: '100%', theme: 'default' });

    setupFilterSelect2Dropdowns([
        { selector: '#filterOSSelect', placeholder: 'Search and Select OS...', filterKey: 'osName' },
        { selector: '#filterOSVersionSelect', placeholder: 'Search and Select OS Version...', filterKey: 'osVersionName' },
        { selector: '#filterEnvSelect', placeholder: 'Search and Select Environment...', filterKey: 'envName' },
        { selector: '#filterServerTypeSelect', placeholder: 'Search and Select Server Type...', filterKey: 'serverTypeName' },
        { selector: '#filterOwnerSelect', placeholder: 'Search and Select Owner...', filterKey: 'ownerName' },
        { selector: '#filterZoneSelect', placeholder: 'Search and Select Zone...', filterKey: 'zoneName' }
    ]);
}

// Simplified loadServers using utility function
function loadServers() {
    // Ensure global variables are initialized
    if (typeof osNames === 'undefined') { window.osNames = {}; }
    if (typeof osVersionNames === 'undefined') { window.osVersionNames = {}; }
    if (typeof envNames === 'undefined') { window.envNames = {}; }
    if (typeof serverTypeNames === 'undefined') { window.serverTypeNames = {}; }
    if (typeof ownerNames === 'undefined') { window.ownerNames = {}; }
    if (typeof zoneNames === 'undefined') { window.zoneNames = {}; }

    // Use utility function for search-aware data loading
    loadDataWithSearchState(getAllServers, performSearchWithPagination);
}

function getAllServers(pageNumber, pageSize) {
    $.ajax({
        url: '/Servers/GetAllServers',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            // Reset search state when loading all data
            clearSearchState();
            processServersData(data, pageNumber, pageSize);
        },
        error: function (error) {
            console.error('Error loading servers:', error);
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading servers from server</div>');
        }
    });
}

function processServersData(data, pageNumber, pageSize) {
    if (!data || !Array.isArray(data)) { console.warn('Invalid data received from server:', data); data = []; }
    window.all_Data = data;

    const totalPages = Math.ceil(data.length / pageSize) || 1;
    $('#totalPagenumber').text(totalPages);
    const startIndex = (pageNumber - 1) * pageSize;
    const paginatedServers = data.slice(startIndex, startIndex + pageSize);

    try { renderServers(paginatedServers); } catch (error) {
        console.error('Error rendering servers:', error);
        $('#tabledisplaydata').html('<div class="alert alert-danger">Error rendering servers. Please check the console for details.</div>');
    }

    try { if (typeof updatePaginationButtons === 'function') { updatePaginationButtons(); } } catch (error) {
        console.error('Error updating pagination buttons:', error);
    }
}

function renderServers(data) {
    const container = document.getElementById("tabledisplaydata");
    if (typeof getStartingSerialNumber === 'undefined') {
        console.error('getStartingSerialNumber function is not available');
        container.innerHTML = '<div class="alert alert-danger">Error: Missing utility functions. Please ensure utility.js is loaded.</div>';
        return;
    }

    const startingSerialNumber = getStartingSerialNumber();
    const columnFilters = getColumnFilters();
    const osOptionsHtml = buildSelectOptionsHtml(window.osNames, 'osName', 'All OS');
    const osVersionOptionsHtml = buildSelectOptionsHtml(window.osVersionNames, 'osVersionName', 'All OS Versions');
    const envOptionsHtml = buildSelectOptionsHtml(window.envNames, 'envName', 'All Environments');
    const serverTypeOptionsHtml = buildSelectOptionsHtml(window.serverTypeNames, 'serverTypeName', 'All Server Types');
    const ownerOptionsHtml = buildSelectOptionsHtml(window.ownerNames, 'ownerName', 'All Owners');
    const zoneOptionsHtml = buildSelectOptionsHtml(window.zoneNames, 'zoneName', 'All Zones');

    // Permission checks for actions
    const canDelete = window.pagePermissions?.canDelete === true || window.pagePermissions?.canDelete === 'true';
    const canEdit = window.pagePermissions?.canEdit === true || window.pagePermissions?.canEdit === 'true';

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
                    <!-- First Row -->
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Server Name</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Server Name" 
                               data-column="serverName"
                               value="${columnFilters.serverName || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Server IP</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Server IP" 
                               data-column="serverIP"
                               value="${columnFilters.serverIP || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">OS Name</label>
                        <select class="form-control searchable-select" id="filterOSSelect" data-column="osName">
                            ${osOptionsHtml}
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">OS Version</label>
                        <select class="form-control searchable-select" id="filterOSVersionSelect" data-column="osVersionName">
                            ${osVersionOptionsHtml}
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Environment</label>
                        <select class="form-control searchable-select" id="filterEnvSelect" data-column="envName">
                            ${envOptionsHtml}
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Server Type</label>
                        <select class="form-control searchable-select" id="filterServerTypeSelect" data-column="serverTypeName">
                            ${serverTypeOptionsHtml}
                        </select>
                    </div>
                    
                    <!-- Second Row -->
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Owner</label>
                        <select class="form-control searchable-select" id="filterOwnerSelect" data-column="ownerName">
                            ${ownerOptionsHtml}
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Zone</label>
                        <select class="form-control searchable-select" id="filterZoneSelect" data-column="zoneName">
                            ${zoneOptionsHtml}
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Status</label>
                        <select class="form-select form-select-sm" data-column="status">
                            <option value="">All Status</option>
                            <option value="active" ${columnFilters.status === 'active' ? 'selected' : ''}>Active</option>
                            <option value="inactive" ${columnFilters.status === 'inactive' ? 'selected' : ''}>Inactive</option>
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Description</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Description" 
                               data-column="description"
                               value="${columnFilters.description || ''}">
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Data Table -->
    <div class="table-responsive">
        <table id="serversTable" class="table card-table table-vcenter text-nowrap table-striped" style="width: 100%; table-layout: auto;">
            <thead class="thead-light">
                <tr>
                    <th class="text-center hidden-column">ID</th>
                    <th class="text-center" style="width: 5%;">S.No</th>
                    <th class="text-center" style="width: 10%;">Server Name</th>
                    <th class="text-center" style="width: 10%;">Server IP</th>
                    <th class="text-center" style="width: 10%;">OS Name</th>
                    <th class="text-center" style="width: 10%;">OS Version</th>
                    <th class="text-center" style="width: 10%;">Environment</th>
                    <th class="text-center" style="width: 10%;">Server Type</th>
                    <th class="text-center" style="width: 10%;">Owner</th>
                    <th class="text-center" style="width: 10%;">Zone</th>
                    <th class="text-center" style="width: 8%;">Status</th>
                    <th class="text-center" style="width: 15%;">Description</th>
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
        const colSpan = 13;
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
        data.forEach((item, index) => {
            try {
                const serialNumber = startingSerialNumber + index;
                let statusText = 'N/A';
                if (typeof getActiveText === 'function') { statusText = getActiveText(item.isActive); } else { statusText = item.isActive ? 'Active' : 'Inactive'; }

                // Build actions based on permissions (no flicker). If user can edit, expose intent via data-action="edit"
                let actions = `
                    <a href="#" data-server-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn" data-rendered-server-side="true" data-action="${canEdit ? 'edit' : 'view'}">
                        <i class="fa fa-eye"></i> View
                    </a>`;
                if (canDelete) {
                    actions += `
                    <a href="#" data-server-id="${item.id}" class="btn btn-sm btn-danger deleteBtn" data-rendered-server-side="true">
                        <i class="fa fa-trash"></i> Delete
                    </a>`;
                }

                html += `
                <tr>
                    <td class="text-center hidden-column">${item.id}</td>
                    <td class="text-center">${serialNumber}</td>
                    <td class="text-center" title="${item.serverName || ''}">${item.serverName || ''}</td>
                    <td class="text-center" title="${item.serverIP || ''}">${item.serverIP || ''}</td>
                    <td class="text-center" title="${item.serverOSName || ''}">${item.serverOSName || ''}</td>
                    <td class="text-center" title="${item.serverOSVerName || ''}">${item.serverOSVerName || ''}</td>
                    <td class="text-center" title="${item.serverEnvName || ''}">${item.serverEnvName || ''}</td>
                    <td class="text-center" title="${item.serverTypeName || ''}">${item.serverTypeName || ''}</td>
                    <td class="text-center" title="${item.serverOwnerName || ''}">${item.serverOwnerName || ''}</td>
                    <td class="text-center" title="${item.serverZoneName || ''}">${item.serverZoneName || ''}</td>
                    <td class="text-center">${statusText}</td>
                    <td class="text-center" title="${item.description || ''}">${item.description || ''}</td>
                    <td class="text-end">${actions}</td>
                </tr>`;
            } catch (error) {
                console.error('Error rendering server item:', error, 'Item:', item);
            }
        });
    }

    html += `</tbody></table></div>`;
    container.innerHTML = html;

    setupColumnFilters('#filterPanel');
    setupSelect2();
    setupSearchButton('#searchBtn', performSearch, getSearchCriteria);

    $('#clearFiltersBtn').off('click').on('click', function () {
        const initialFilters = { serverName: '', serverIP: '', osName: '', osVersionName: '', envName: '', serverTypeName: '', ownerName: '', zoneName: '', status: '', description: '' };
        clearAllFilters(initialFilters, loadServers, '#filterPanel');
    });

    if ($('#filterPanel').length > 0) { restoreFocusedElement('#filterPanel'); }

    setupAdvancedExcelDownloadHandler(prepareDataForExport, { tableName: 'Servers' });
}

function getSearchCriteria() {
    return {
        serverName: $('#filterPanel input[data-column="serverName"]').val(),
        serverIP: $('#filterPanel input[data-column="serverIP"]').val(),
        osName: $('#filterOSSelect').val(),
        osVersionName: $('#filterOSVersionSelect').val(),
        envName: $('#filterEnvSelect').val(),
        serverTypeName: $('#filterServerTypeSelect').val(),
        ownerName: $('#filterOwnerSelect').val(),
        zoneName: $('#filterZoneSelect').val(),
        status: $('#filterPanel select[data-column="status"]').val(),
        description: $('#filterPanel input[data-column="description"]').val()
    };
}

function performSearch(criteria) {
    const searchParams = new URLSearchParams();
    if (criteria.serverName) searchParams.append('serverName', criteria.serverName);
    if (criteria.serverIP) searchParams.append('serverIP', criteria.serverIP);
    if (criteria.osName) { searchParams.append('serverOSId', criteria.osName); }
    if (criteria.osVersionName) { searchParams.append('serverOSVerId', criteria.osVersionName); }
    if (criteria.envName) { searchParams.append('serverEnvId', criteria.envName); }
    if (criteria.serverTypeName) { searchParams.append('serverTypeId', criteria.serverTypeName); }
    if (criteria.ownerName) { searchParams.append('serverOwnerId', criteria.ownerName); }
    if (criteria.zoneName) { searchParams.append('serverZoneId', criteria.zoneName); }
    if (criteria.status) { const isActive = criteria.status === 'active'; searchParams.append('isActive', isActive); }
    if (criteria.description) searchParams.append('description', criteria.description);

    $.ajax({
        url: `/Servers/SearchServers?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            if (response.success) {
                setSearchActive(criteria);
                processServersData(response.data, 1, parseInt($('.displayCount').val()) || 15);
            } else {
                console.error('Search failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');
            console.error('Error searching servers:', error);
            showInfoDialog('Error', 'An error occurred while searching servers', 'error');
        }
    });
}

function performSearchWithPagination(criteria, pageNumber, pageSize) {
    const searchParams = new URLSearchParams();
    if (criteria.serverName) searchParams.append('serverName', criteria.serverName);
    if (criteria.serverIP) searchParams.append('serverIP', criteria.serverIP);
    if (criteria.osName) { searchParams.append('serverOSId', criteria.osName); }
    if (criteria.osVersionName) { searchParams.append('serverOSVerId', criteria.osVersionName); }
    if (criteria.envName) { searchParams.append('serverEnvId', criteria.envName); }
    if (criteria.serverTypeName) { searchParams.append('serverTypeId', criteria.serverTypeName); }
    if (criteria.ownerName) { searchParams.append('serverOwnerId', criteria.ownerName); }
    if (criteria.zoneName) { searchParams.append('serverZoneId', criteria.zoneName); }
    if (criteria.status) { const isActive = criteria.status === 'active'; searchParams.append('isActive', isActive); }
    if (criteria.description) searchParams.append('description', criteria.description);

    $.ajax({
        url: `/Servers/SearchServers?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.success) {
                processServersData(response.data, pageNumber, pageSize);
            } else {
                console.error('Search pagination failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            console.error('Error searching servers during pagination:', error);
            showInfoDialog('Error', 'An error occurred while searching servers', 'error');
        }
    });
}

function prepareDataForExport(data) {
    const startingSerialNumber = getStartingSerialNumber();
    return data.map((item, index) => ({
        'Server Name': item.serverName || '',
        'Server IP': item.serverIP || '',
        'OS Name': item.serverOSName || '',
        'OS Version': item.serverOSVerName || '',
        'Environment': item.serverEnvName || '',
        'Server Type': item.serverTypeName || '',
        'Owner': item.serverOwnerName || '',
        'Zone': item.serverZoneName || '',
        'Description': item.description || '',
        'Status': item.isActive ? 'Active' : 'Inactive'
    }));
}

function getServersCount() {
    $.ajax({ url: '/Servers/GetServersCount', type: 'GET', success: function (count) { $(".doc-badge span").text(count); }, error: function (error) { console.error('Error getting servers count:', error); } });
}

// mode: 'view' | 'edit' (default 'view' when called from view button)
function getServerById(id, mode = 'view') {
    $.ajax({
        url: `/Servers/GetServerById?id=${id}`,
        type: 'GET',
        success: function (data) {
            clearValidationErrors();
            $("#ServerName").val(data.serverName || "");
            $("#ServerIP").val(data.serverIP || "");
            $("#SelectedOSId").val(data.serverOSId || "").trigger('change');
            $("#SelectedOSVersionId").val(data.serverOSVerId || "").trigger('change');
            $("#SelectedEnvId").val(data.serverEnvId || "").trigger('change');
            $("#SelectedServerTypeId").val(data.serverTypeId || "").trigger('change');
            $("#SelectedOwnerId").val(data.serverOwnerId || "").trigger('change');
            $("#SelectedServerZoneId").val(data.serverZoneId || "").trigger('change');
            $("#Description").val(data.description || "");
            $("#IsActive").val(data.isActive ? "1" : "0").trigger('change');

            $("#addservers").data("serverId", data.id);

            const hasEdit = window.pagePermissions?.canEdit === true || window.pagePermissions?.canEdit === 'true';
            if (mode === 'edit' && hasEdit) {
                setModalReadOnly(false);
                $("#btnSave span").text(" Update");
            } else if (mode === 'view' && hasEdit) {
                // If user has edit but clicked View, treat as edit per requirement
                setModalReadOnly(false);
                $("#btnSave span").text(" Update");
            } else {
                setModalReadOnly(true);
            }

            $("#addservers").modal("show");
        },
        error: function (error) {
            console.error('Error fetching server:', error);
            showInfoDialog('Error', 'Failed to fetch server details', 'error');
        }
    });
}

function insertServer(serverData) {
    $.ajax({
        url: '/Servers/InsertServer',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(serverData),
        success: function (response) {
            loadServers();
            getServersCount();
            showInfoDialog('Success', `Server "${serverData.ServerName}" created successfully`, 'success');
        },
        error: function (xhr, status, error) {
            console.error('Error creating server:', error);
            let errorMessage = 'Failed to create server';
            if (xhr.responseJSON && xhr.responseJSON.message) { errorMessage = xhr.responseJSON.message; }
            else if (xhr.responseText) { try { const errorObj = JSON.parse(xhr.responseText); if (errorObj.message) errorMessage = errorObj.message; } catch (e) { } }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function updateServer(serverData) {
    $.ajax({
        url: '/Servers/UpdateServer',
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(serverData),
        success: function (response) {
            loadServers();
            showInfoDialog(`Server "${serverData.ServerName}" updated successfully`, 'success');
        },
        error: function (xhr, status, error) {
            console.error('Error updating server:', error);
            let errorMessage = 'Failed to update server';
            if (xhr.responseJSON && xhr.responseJSON.message) { errorMessage = xhr.responseJSON.message; }
            else if (xhr.responseText) { try { const errorObj = JSON.parse(xhr.responseText); if (errorObj.message) errorMessage = errorObj.message; } catch (e) { } }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

async function deleteServer(id) {
    try {
        const response = await $.ajax({ url: `/Servers/DeleteServer?id=${id}`, type: 'DELETE' });
        loadServers();
        getServersCount();
        showInfoDialog('Success', 'Server deleted successfully', 'success');
    } catch (xhr) {
        let errorMessage = 'Failed to delete server';
        try {
            let err = xhr.responseJSON?.error || JSON.parse(xhr.responseText).error;
            if (err) { let inner = typeof err === "string" ? JSON.parse(err) : err; errorMessage = inner.error || err; }
        } catch { }
        showInfoDialog('Error', errorMessage, 'error');
    }
}

function validateForm() {
    clearValidationErrors();
    let isValid = true;
    const requiredFields = [
        { field: "#ServerName", message: "Server name is required" },
        { field: "#ServerIP", message: "Server IP is required" },
        { field: "#SelectedOSId", message: "OS name is required" },
        { field: "#SelectedServerZoneId", message: "Server Zone is required" },
        { field: "#SelectedOSVersionId", message: "OS version is required" },
        { field: "#SelectedEnvId", message: "Environment is required" },
        { field: "#SelectedServerTypeId", message: "Server type is required" },
        { field: "#SelectedOwnerId", message: "Owner is required" },
        { field: "#IsActive", message: "Status is required" },
        { field: "#Description", message: "Description is required" }
    ];

    requiredFields.forEach(item => {
        const $field = $(item.field);
        let value = $field.val();
        const isEmpty = value === null || value === undefined || value === "" ||
            value === "-1" || (typeof value === "string" && value.trim() === "");
        if (isEmpty) {
            if ($field.hasClass('select2-hidden-accessible')) { $field.parent().append(`<small class="text-danger error-text">${item.message}</small>`); }
            else { $field.after(`<small class="text-danger error-text">${item.message}</small>`); }
            isValid = false;
        }
    });

    const ipValue = $("#ServerIP").val();
    if (ipValue && !isValidIP(ipValue)) {
        $("#ServerIP").after('<small class="text-danger error-text">Please enter a valid IP address</small>');
        isValid = false;
    }

    return isValid;
}