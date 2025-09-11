document.addEventListener("DOMContentLoaded", () => {
    // Initialize search state with application-specific filters
    initializeSearchState({
        appName: '',
        appType: '',
        appPhysicalPath: '',
        appPool: '',
        appUrl: '',
        appPort: '',
        serverId: '',
        isServiceOnline: '',
        isActive: '',
        appDesc: ''
    });

    setupPagination();
    setupPaginationHandlers(loadApplications);
    setupRealTimeValidation();
    loadApplications();
    getApplicationsCount();
    setupSelect2();

    setupSearchPanelToggle('#searchToggleBtn', '#filterPanel');

    setupDefaultSelect2(['#SelectedApplicationTypeId', '#IsServiceOnline', '#IsActive'], '#addapplication');

    // Ensure modal is editable for Super Admin
    $('#addapplication').on('shown.bs.modal', function () {
        try {
            if (window.PermissionManager && typeof window.PermissionManager.isSuperAdmin === 'function' && window.PermissionManager.isSuperAdmin()) {
                $(this).removeClass('read-only-modal');
                const $inputs = $(this).find('input, select, textarea');
                $inputs.prop('disabled', false).css('background-color', '');
                toggleSelect2Readonly(false);
                $('#btnSave').show();
                const hasId = $(this).data('applicationid');
                const title = hasId ? 'Edit Application' : 'Add Application';
                $("#addapplication .modal-header-title h3").text(title);
            }
        } catch { }
    });

    // Reset modal on open
    $('.btn-add').click(function () {
        $("#addApplicationForm")[0].reset();
        $("#addapplication").removeData("applicationid");
        $("#addapplication .modal-header-title h3").text("Add Application");
        $("#btnSave span").text(" Save");
        clearValidationErrors();
        $('#SelectedServerId, #SelectedApplicationTypeId, #IsServiceOnline, #IsActive').val(null).trigger('change');
        setModalReadOnly(false);
        $('#btnSave').show();
    });

    // Form submit handlers
    $("#addApplicationForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) return false;

        const applicationId = $("#addapplication").data("applicationid");
        const applicationData = {
            AppName: $("#txtApplicationName").val().trim(),
            AppType: $("#SelectedApplicationTypeId").val(),
            AppPhysicalPath: $("#txtPhysicalPath").val().trim(),
            AppPool: $("#txtApplPool").val().trim(),
            AppUrl: $("#txtAppUrl").val().trim(),
            AppPort: $("#txtAppPort").val().trim(),
            ServerId: $("#SelectedServerId").val(),
            IsServiceOnline: $("#IsServiceOnline").val() === "1",
            IsActive: $("#IsActive").val() === "1",
            AppDesc: $("#Description").val().trim(),
            CreatedBy: 1
        };

        if (applicationId) {
            applicationData.Id = applicationId;
            applicationData.LastUpdatedUser = 1;
            updateApplication(applicationData);
        } else {
            createApplication(applicationData);
        }
        $("#addapplication").modal("hide");
    });

    // View button -> if user has edit permission, open in edit mode
    $('#tabledisplaydata').on('click', '.viewBtn', function () {
        const id = $(this).data("id");
        const hasEdit = window.pagePermissions?.canEdit === true || window.pagePermissions?.canEdit === 'true';
        const mode = hasEdit ? 'edit' : 'view';
        getApplicationById(id, mode);
    });

    // Delete button
    $('#tabledisplaydata').on('click', '.deleteBtn', function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        showConfirmDialog(name, () => { deleteApplication(id); }, 'delete');
    });
});

// Inject minimal CSS once to visually disable Select2 containers and enforce read-only visuals
(function ensureReadonlySelect2Css() {
    if (document.getElementById('readonly-select2-style')) return;
    const style = document.createElement('style');
    style.id = 'readonly-select2-style';
    style.textContent = `
        .select2-container.select2-readonly { pointer-events: none !important; opacity: .6; }
        /* Force grey background in read-only modal for all inputs */
        #addapplication.read-only-modal input:not([type="hidden"]),
        #addapplication.read-only-modal select,
        #addapplication.read-only-modal textarea { background-color: #e9ecef !important; }
        #addapplication.read-only-modal .select2-selection--single,
        #addapplication.read-only-modal .select2-selection--multiple,
        #addapplication.read-only-modal .select2-selection__rendered { background-color: #e9ecef !important; }
        /* Always hide Save button in read-only */
        #addapplication.read-only-modal #btnSave { display: none !important; }
    `;
    document.head.appendChild(style);
})();

function toggleSelect2Readonly(isReadOnly) {
    const selectors = ['#SelectedServerId', '#SelectedApplicationTypeId', '#IsServiceOnline', '#IsActive'];
    selectors.forEach(sel => {
        const $el = $(sel);
        if ($el.length === 0) return;
        $el.prop('disabled', isReadOnly).trigger('change.select2');
        const $container = $el.next('.select2-container');
        if ($container.length) {
            if (isReadOnly) $container.addClass('select2-readonly');
            else $container.removeClass('select2-readonly');
        }
    });
}

function setModalReadOnly(isReadOnly) {
    const $modal = $('#addapplication');
    const $inputs = $modal.find('input, select, textarea');
    if (isReadOnly) {
        $modal.addClass('read-only-modal');
        $inputs.prop('disabled', true).css('background-color', '#e9ecef');
        toggleSelect2Readonly(true);
        $("#addapplication .modal-header-title h3").text("View Application");
        $('#btnSave').hide();
    } else {
        $modal.removeClass('read-only-modal');
        $inputs.prop('disabled', false).css('background-color', '');
        toggleSelect2Readonly(false);
        $("#addapplication .modal-header-title h3").text("Edit Application");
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

    $('#SelectedServerId').select2({ dropdownParent: $('#addapplication'), placeholder: "Search and Select a server...", allowClear: true, width: '100%', theme: 'default' })
        .on('select2:open', function () { setTimeout(function () { $('.select2-container--open .select2-search__field').css('padding-right', '20px'); }, 0); });

    setupFilterSelect2Dropdowns([
        { selector: '#filterAppTypeSelect', placeholder: 'Search by App Type...', filterKey: 'appType' },
        { selector: '#filterServerSelect', placeholder: 'Search by Server...', filterKey: 'serverId' }
    ]);
}

// Simplified loadApplications using utility function
function loadApplications() {
    if (typeof window.serverNames === 'undefined' || !window.serverNames) { window.serverNames = {}; console.warn('serverNames not properly initialized, using empty object'); }
    if (typeof window.applicationTypeNames === 'undefined' || !window.applicationTypeNames) { window.applicationTypeNames = {}; console.warn('applicationTypeNames not properly initialized, using empty object'); }
    loadDataWithSearchState(getAllApplications, performSearchWithPagination);
}

function getAllApplications(pageNumber, pageSize) {
    $.ajax({ url: '/Applications/GetAllApplications', type: 'GET', dataType: 'json', success: function (data) { clearSearchState(); processApplicationsData(data, pageNumber, pageSize); }, error: function (error) { console.error('Error loading applications:', error); $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading applications from server</div>'); } });
}

function processApplicationsData(data, pageNumber, pageSize) {
    if (!data || !Array.isArray(data)) { console.warn('Invalid data received from server:', data); data = []; }
    window.all_Data = data;

    const totalPages = Math.ceil(data.length / pageSize) || 1;
    $('#totalPagenumber').text(totalPages);
    const startIndex = (pageNumber - 1) * pageSize;
    const paginatedApplications = data.slice(startIndex, startIndex + pageSize);

    try { renderApplications(paginatedApplications); } catch (error) { console.error('Error rendering applications:', error); $('#tabledisplaydata').html('<div class="alert alert-danger">Error rendering applications. Please check the console for details.</div>'); }

    try { if (typeof updatePaginationButtons === 'function') { updatePaginationButtons(); } } catch (error) { console.error('Error updating pagination buttons:', error); }
}

function renderApplications(data) {
    const container = document.getElementById("tabledisplaydata");
    if (typeof getStartingSerialNumber === 'undefined') { console.error('getStartingSerialNumber function is not available'); container.innerHTML = '<div class="alert alert-danger">Error: Missing utility functions. Please ensure utility.js is loaded.</div>'; return; }

    const startingSerialNumber = getStartingSerialNumber();
    const columnFilters = getColumnFilters();
    const appTypeOptionsHtml = buildSelectOptionsHtml(window.applicationTypeNames, 'appType', 'All Application Types');
    const serverOptionsHtml = buildSelectOptionsHtml(window.serverNames, 'serverId', 'All Servers');

    const canDelete = window.pagePermissions?.canDelete === true || window.pagePermissions?.canDelete === 'true';
    const canEdit = window.pagePermissions?.canEdit === true || window.pagePermissions?.canEdit === 'true';

    let html = `
    <!-- Responsive Filter Panel -->
    <div id=\"filterPanel\" style=\"display: ${$('#searchToggleBtn i').hasClass('fa-search-minus') ? 'block' : 'none'};\" class=\"mb-3\">\n        <div class=\"card border-0 shadow-sm\">\n            <div class=\"card-header bg-light border-0\">\n                <div class=\"d-flex justify-content-between align-items-center\">\n                    <h6 class=\"mb-0 text-primary\">\n                        <i class=\"fas fa-filter me-2\"></i>Search Data\n                    </h6>\n                    <div class=\"d-flex gap-2\">\n                        <button type=\"button\" class=\"btn btn-primary btn-sm\" id=\"searchBtn\" title=\"Search with Filters\">\n                            <i class=\"fas fa-search me-1\"></i>Search\n                        </button>\n                        <button type=\"button\" class=\"btn btn-outline-secondary btn-sm\" id=\"clearFiltersBtn\" title=\"Clear All Filters\">\n                            <i class=\"fas fa-times me-1\"></i>Clear All\n                        </button>\n                    </div>\n                </div>\n            </div>\n            <div class=\"card-body px-4 py-4\">\n                <div class=\"row g-4\">\n                    <!-- Filters arranged according to data table columns -->\n                    <!-- First Row -->\n                    <div class=\"col-lg-2 col-md-3 col-sm-6\">\n                        <label class=\"form-label small fw-bold text-muted mb-2\">Application Name</label>\n                        <input type=\"text\" class=\"form-control form-control-sm\" placeholder=\"Filter App Name\" data-column=\"appName\" value=\"${columnFilters.appName || ''}\">\n                    </div>\n                    <div class=\"col-lg-2 col-md-3 col-sm-6\">\n                        <label class=\"form-label small fw-bold text-muted mb-2\">App Type</label>\n                        <select class=\"form-control searchable-select\" id=\"filterAppTypeSelect\" data-column=\"appType\">${appTypeOptionsHtml}</select>\n                    </div>\n                    <div class=\"col-lg-2 col-md-3 col-sm-6\">\n                        <label class=\"form-label small fw-bold text-muted mb-2\">Physical Path</label>\n                        <input type=\"text\" class=\"form-control form-control-sm\" placeholder=\"Filter Physical Path\" data-column=\"appPhysicalPath\" value=\"${columnFilters.appPhysicalPath || ''}\">\n                    </div>\n                    <div class=\"col-lg-2 col-md-3 col-sm-6\">\n                        <label class=\"form-label small fw-bold text-muted mb-2\">App Pool</label>\n                        <input type=\"text\" class=\"form-control form-control-sm\" placeholder=\"Filter App Pool\" data-column=\"appPool\" value=\"${columnFilters.appPool || ''}\">\n                    </div>\n                    <div class=\"col-lg-2 col-md-3 col-sm-6\">\n                        <label class=\"form-label small fw-bold text-muted mb-2\">App URL</label>\n                        <input type=\"text\" class=\"form-control form-control-sm\" placeholder=\"Filter App URL\" data-column=\"appUrl\" value=\"${columnFilters.appUrl || ''}\">\n                    </div>\n                    <div class=\"col-lg-2 col-md-3 col-sm-6\">\n                        <label class=\"form-label small fw-bold text-muted mb-2\">App Port</label>\n                        <input type=\"text\" class=\"form-control form-control-sm\" placeholder=\"Filter App Port\" data-column=\"appPort\" value=\"${columnFilters.appPort || ''}\">\n                    </div>\n                    
                    <!-- Second Row -->\n                    <div class=\"col-lg-2 col-md-3 col-sm-6\">\n                        <label class=\"form-label small fw-bold text-muted mb-2\">Server</label>\n                        <select class=\"form-control searchable-select\" id=\"filterServerSelect\" data-column=\"serverId\">${serverOptionsHtml}</select>\n                    </div>\n                    <div class=\"col-lg-2 col-md-3 col-sm-6\">\n                        <label class=\"form-label small fw-bold text-muted mb-2\">Online Status</label>\n                        <select class=\"form-select form-select-sm\" data-column=\"isServiceOnline\">\n                            <option value=\"\">All Online Status</option>\n                            <option value=\"true\" ${columnFilters.isServiceOnline === 'true' ? 'selected' : ''}>Yes</option>\n                            <option value=\"false\" ${columnFilters.isServiceOnline === 'false' ? 'selected' : ''}>No</option>\n                        </select>\n                    </div>\n                    <div class=\"col-lg-2 col-md-3 col-sm-6\">\n                        <label class=\"form-label small fw-bold text-muted mb-2\">Status</label>\n                        <select class=\"form-select form-select-sm\" data-column=\"isActive\">\n                            <option value=\"\">All Status</option>\n                            <option value=\"true\" ${columnFilters.isActive === 'true' ? 'selected' : ''}>Active</option>\n                            <option value=\"false\" ${columnFilters.isActive === 'false' ? 'selected' : ''}>Inactive</option>\n                        </select>\n                    </div>\n                    <div class=\"col-lg-2 col-md-3 col-sm-6\">\n                        <label class=\"form-label small fw-bold text-muted mb-2\">Description</label>\n                        <input type=\"text\" class=\"form-control form-control-sm\" placeholder=\"Filter Description\" data-column=\"appDesc\" value=\"${columnFilters.appDesc || ''}\">\n                    </div>\n                </div>\n            </div>\n        </div>\n    </div>`;

    // Data table and rows rendering continues unchanged
    html += `

    <!-- Data Table -->
    <div class=\"table-responsive\">\n        <table id=\"applicationsTable\" class=\"table card-table table-vcenter text-nowrap table-striped\" style=\"width: 100%; table-layout: auto;\">\n            <thead class=\"thead-light\">\n                <tr>\n                    <th class=\"text-center hidden-column\">ID</th>\n                    <th class=\"text-center\" style=\"width: 5%;\">S.No</th>\n                    <th class=\"text-center\" style=\"width: 10%;\">Application Name</th>\n                    <th class=\"text-center\" style=\"width: 8%;\">App Type</th>\n                    <th class=\"text-center\" style=\"width: 12%;\">Physical Path</th>\n                    <th class=\"text-center\" style=\"width: 10%;\">App Pool</th>\n                    <th class=\"text-center\" style=\"width: 12%;\">App URL</th>\n                    <th class=\"text-center\" style=\"width: 7%;\">App Port</th>\n                    <th class=\"text-center\" style=\"width: 10%;\">Server</th>\n                    <th class=\"text-center\" style=\"width: 6%;\">Online</th>\n                    <th class=\"text-center\" style=\"width: 6%;\">Status</th>\n                    <th class=\"text-center\" style=\"width: 12%;\">Description</th>\n                    <th class=\"text-end\" style=\"width: 12%;\">\n                        Actions\n                        <a href=\"#\" class=\"ms-5 text-info table-download-btn\" title=\"Download Table Data\">\n                            <i class=\"fa fa-download\"></i>\n                        </a>\n                    </th>\n                </tr>\n            </thead>\n            <tbody>`;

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
                const status = getActiveText(item.isActive);
                const onlineStatus = item.isServiceOnline ? "Yes" : "No";
                const serverName = window.serverNames[item.serverId] || 'Unknown';

                let actions = `
                    <a href="#" data-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn" data-rendered-server-side="true" data-action="${canEdit ? 'edit' : 'view'}">
                        <i class="fa fa-eye"></i> View
                    </a>`;
                if (canDelete) {
                    actions += `
                        <a href="#" data-id="${item.id}" data-name="${item.appName}" class="btn btn-sm btn-danger deleteBtn" data-rendered-server-side="true">
                            <i class="fa fa-trash"></i> Delete
                        </a>`;
                }

                html += `
                <tr>
                    <td class="text-center hidden-column">${item.id}</td>
                    <td class="text-center">${serialNumber}</td>
                    <td class="text-center" title="${item.appName || ''}">${item.appName || ''}</td>
                    <td class="text-center" title="${item.applicationTypeName || ''}">${item.applicationTypeName || ''}</td>
                    <td class="text-center" title="${item.appPhysicalPath || ''}">${item.appPhysicalPath || ''}</td>
                    <td class="text-center" title="${item.appPool || ''}">${item.appPool || ''}</td>
                    <td class="text-center" title="${item.appUrl || ''}">${item.appUrl || ''}</td>
                    <td class="text-center">${item.appPort || ''}</td>
                    <td class="text-center" title="${serverName}">${serverName}</td>
                    <td class="text-center">${onlineStatus}</td>
                    <td class="text-center">${status}</td>
                    <td class="text-center" title="${item.appDesc || ''}">${item.appDesc || ''}</td>
                    <td class="text-end">${actions}</td>
                </tr>`;
            } catch (error) {
                console.error('Error rendering application item:', error, 'Item:', item);
            }
        });
    }

    html += `</tbody></table></div>`;
    container.innerHTML = html;

    setupColumnFilters('#filterPanel');
    setupSelect2();
    setupSearchButton('#searchBtn', performSearch, getSearchCriteria);

    $('#clearFiltersBtn').off('click').on('click', function () {
        const initialFilters = { appName: '', appType: '', appPhysicalPath: '', appPool: '', appUrl: '', appPort: '', serverId: '', isServiceOnline: '', isActive: '', appDesc: '' };
        clearAllFilters(initialFilters, loadApplications, '#filterPanel');
    });

    if ($('#filterPanel').length > 0) { restoreFocusedElement('#filterPanel'); }

    setupAdvancedExcelDownloadHandler(prepareDataForExport, { tableName: 'Applications' });
}

function getSearchCriteria() {
    return {
        appName: $('#filterPanel input[data-column="appName"]').val(),
        appType: $('#filterAppTypeSelect').val(),
        appPhysicalPath: $('#filterPanel input[data-column="appPhysicalPath"]').val(),
        appPool: $('#filterPanel input[data-column="appPool"]').val(),
        appUrl: $('#filterPanel input[data-column="appUrl"]').val(),
        appPort: $('#filterPanel input[data-column="appPort"]').val(),
        serverId: $('#filterServerSelect').val(),
        isServiceOnline: $('#filterPanel select[data-column="isServiceOnline"]').val(),
        isActive: $('#filterPanel select[data-column="isActive"]').val(),
        appDesc: $('#filterPanel input[data-column="appDesc"]').val()
    };
}

function performSearch(criteria) {
    const searchParams = new URLSearchParams();
    if (criteria.appName) searchParams.append('appName', criteria.appName);
    if (criteria.appType) searchParams.append('appType', criteria.appType);
    if (criteria.appPhysicalPath) searchParams.append('appPhysicalPath', criteria.appPhysicalPath);
    if (criteria.appPool) searchParams.append('appPool', criteria.appPool);
    if (criteria.appUrl) searchParams.append('appUrl', criteria.appUrl);
    if (criteria.appPort) searchParams.append('appPort', criteria.appPort);
    if (criteria.serverId) searchParams.append('serverId', criteria.serverId);
    if (criteria.isServiceOnline) { const isOnline = criteria.isServiceOnline === 'true'; searchParams.append('isServiceOnline', isOnline); }
    if (criteria.isActive) { const isActive = criteria.isActive === 'true'; searchParams.append('isActive', isActive); }
    if (criteria.appDesc) searchParams.append('appDesc', criteria.appDesc);

    $.ajax({ url: `/Applications/SearchApplications?${searchParams.toString()}`, type: 'GET', dataType: 'json', success: function (response) { $('#searchBtn').prop('disabled', false); $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search'); if (response.success) { setSearchActive(criteria); processApplicationsData(response.data, 1, parseInt($('.displayCount').val()) || 15); } else { console.error('Search failed:', response.message); showInfoDialog('Search Failed', response.message || 'Search failed', 'error'); } }, error: function (error) { $('#searchBtn').prop('disabled', false); $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search'); console.error('Error searching applications:', error); showInfoDialog('Error', 'An error occurred while searching applications', 'error'); } });
}

function performSearchWithPagination(criteria, pageNumber, pageSize) {
    const searchParams = new URLSearchParams();
    if (criteria.appName) searchParams.append('appName', criteria.appName);
    if (criteria.appType) searchParams.append('appType', criteria.appType);
    if (criteria.appPhysicalPath) searchParams.append('appPhysicalPath', criteria.appPhysicalPath);
    if (criteria.appPool) searchParams.append('appPool', criteria.appPool);
    if (criteria.appUrl) searchParams.append('appUrl', criteria.appUrl);
    if (criteria.appPort) searchParams.append('appPort', criteria.appPort);
    if (criteria.serverId) searchParams.append('serverId', criteria.serverId);
    if (criteria.isServiceOnline) { const isOnline = criteria.isServiceOnline === 'true'; searchParams.append('isServiceOnline', isOnline); }
    if (criteria.isActive) { const isActive = criteria.isActive === 'true'; searchParams.append('isActive', isActive); }
    if (criteria.appDesc) searchParams.append('appDesc', criteria.appDesc);

    $.ajax({ url: `/Applications/SearchApplications?${searchParams.toString()}`, type: 'GET', dataType: 'json', success: function (response) { if (response.success) { processApplicationsData(response.data, pageNumber, pageSize); } else { console.error('Search pagination failed:', response.message); showInfoDialog('Search Failed', response.message || 'Search failed', 'error'); } }, error: function (error) { console.error('Error searching applications during pagination:', error); showInfoDialog('Error', 'An error occurred while searching applications', 'error'); } });
}

function prepareDataForExport(data) { return data.map((item, index) => ({ 'Application Name': item.appName || '', 'App Type': item.applicationTypeName || '', 'Physical Path': item.appPhysicalPath || '', 'App Pool': item.appPool || '', 'App URL': item.appUrl || '', 'App Port': item.appPort || '', 'Server': window.serverNames[item.serverId] || '', 'Online': item.isServiceOnline ? 'Yes' : 'No', 'Status': item.isActive ? 'Active' : 'Inactive', 'Description': item.appDesc || '' })); }

function getApplicationsCount() { $.ajax({ url: '/Applications/GetApplicationsCount', type: 'GET', success: function (count) { $(".doc-badge span").text(count); }, error: function (error) { console.error('Error getting applications count:', error); } }); }

// mode parameter support like servers.js
function getApplicationById(id, mode = 'view') {
    $.ajax({ url: `/Applications/GetApplicationById?id=${id}`, type: 'GET', success: function (data) {
        clearValidationErrors();
        $("#txtApplicationName").val(data.appName);
        $("#txtPhysicalPath").val(data.appPhysicalPath || '');
        $("#txtAppUrl").val(data.appUrl || '');
        $("#txtAppPort").val(data.appPort || '');
        $("#txtApplPool").val(data.appPool || '');
        $("#Description").val(data.appDesc || '');
        $("#IsServiceOnline").val(data.isServiceOnline ? "1" : "0").trigger('change');
        $("#IsActive").val(data.isActive ? "1" : "0").trigger('change');
        $("#SelectedApplicationTypeId").val(data.appTypeId || '').trigger('change');

        if (data.serverId) {
            if ($("#SelectedServerId option[value='" + data.serverId + "']").length === 0) {
                const newOption = new Option(data.serverName, data.serverId, true, true);
                $("#SelectedServerId").append(newOption);
            }
            $("#SelectedServerId").val(data.serverId).trigger('change');
        }

        $("#addapplication").data("applicationid", data.id);

        const hasEdit = window.pagePermissions?.canEdit === true || window.pagePermissions?.canEdit === 'true';
        if (mode === 'edit' && hasEdit) {
            setModalReadOnly(false);
            $("#btnSave span").text(" Update");
        } else if (mode === 'view' && hasEdit) {
            setModalReadOnly(false);
            $("#btnSave span").text(" Update");
        } else {
            setModalReadOnly(true);
        }

        $("#addapplication").modal("show");
    }, error: function (error) { console.error('Error fetching application:', error); showInfoDialog('Error', 'Failed to fetch application details', 'error'); } });
}

function createApplication(applicationData) { $.ajax({ url: '/Applications/CreateApplication', type: 'POST', contentType: 'application/json', data: JSON.stringify(applicationData), success: function (response) { loadApplications(); getApplicationsCount(); showInfoDialog('Success', `Application \"${applicationData.AppName}\" created successfully`, 'success'); }, error: function (error) { console.error('Error creating application:', error); showInfoDialog('Error', 'Failed to create application', 'error'); } }); }

function updateApplication(applicationData) { $.ajax({ url: '/Applications/UpdateApplication', type: 'PUT', contentType: 'application/json', data: JSON.stringify(applicationData), success: function (response) { loadApplications(); showInfoDialog('Success', `Application \"${applicationData.AppName}\" updated successfully`, 'success'); }, error: function (error) { console.error('Error updating application:', error); showInfoDialog('Error', 'Failed to update application', 'error'); } }); }

function deleteApplication(id) { $.ajax({ url: `/Applications/DeleteApplication?id=${id}`, type: 'DELETE', success: function (response) { loadApplications(); getApplicationsCount(); showInfoDialog('Success', response.Message || 'Application deleted successfully', 'success'); }, error: function (xhr) { let errorMessage = 'Failed to delete application'; try { let err = xhr.responseJSON?.error || JSON.parse(xhr.responseText).error; if (err) { let inner = typeof err === "string" ? JSON.parse(err) : err; errorMessage = inner.error || err; } } catch { } showInfoDialog('Warning', errorMessage, 'warning'); } }); }

function validateForm() {
    clearValidationErrors();
    let isValid = true;
    const requiredFields = [ { field: "#txtApplicationName", message: "Application Name is required" }, { field: "#SelectedApplicationTypeId", message: "Application Type is required" }, { field: "#txtPhysicalPath", message: "Installed Path is required" }, { field: "#txtApplPool", message: "Pool is required" }, { field: "#txtAppUrl", message: "URL is required" }, { field: "#txtAppPort", message: "PORT is required" }, { field: "#SelectedServerId", message: "Server is required" }, { field: "#IsServiceOnline", message: "Online Status is required" }, { field: "#IsActive", message: "Status is required" } ];

    requiredFields.forEach(item => { const $field = $(item.field); let value = $field.val(); const isEmpty = value === null || value === undefined || value === "" || value === "-1" || (typeof value === "string" && value.trim() === ""); if (isEmpty) { if ($field.hasClass('select2-hidden-accessible')) { $field.parent().append(`<small class=\"text-danger error-text\">${item.message}</small>`); } else { $field.after(`<small class=\"text-danger error-text\">${item.message}</small>`); } isValid = false; } });

    return isValid;
}