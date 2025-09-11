document.addEventListener("DOMContentLoaded", () => {
    // Initialize search state with configuration-specific filters
    initializeSearchState({
        configName: '',
        accountName: '',
        appName: '',
        senderEmail: '',
        smtpServer: '',
        smtpPort: '',
        toEmailId: '',
        ccEmailId: '',
        targetStartTime: '',
        status: '',
        linkedEmails: ''
    });

    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadConfigurations);
    setupRealTimeValidation();
    loadConfigurations();
    getConfigurationsCount();
    setupSelect2();

    // Setup the search panel toggle using the new utility function
    setupSearchPanelToggle('#searchToggleBtn', '#filterPanel');

    // Setup default Select2 for status field
    setupDefaultSelect2(['#IsActive'], '#addconfiguration');

    // Reset modal on open
    $('.btn-add').click(function () {
        $("#addConfigurationForm")[0].reset();
        $("#addconfiguration").removeData("configurationid");
        $("#addconfiguration .modal-header-title h3").text("Add Configuration");
        $("#btnSave span").text(" Save");
        clearValidationErrors();
        $('#SelectedApplicationId, #SelectedAccountId, #IsActive, #SelectEmailSettingID').val(null).trigger('change');
    });

    // Form submit handlers
    $("#addConfigurationForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) return false;

        const configurationId = $("#addconfiguration").data("configurationid");
        const emailSettingID = $("#SelectEmailSettingID").val() || [];
        const emailSettingIDAsIntegers = emailSettingID.map(id => parseInt(id, 10));
        let targetStartTime = $("#TargetStartTime").val();
        if (targetStartTime && targetStartTime.length === 5) targetStartTime += ":00";

        const configurationData = {
            ConfigurationSettingName: $("#txtConfigName").val().trim(),
            ApplicationId: parseInt($("#SelectedApplicationId").val(), 10) || null,
            AccountId: parseInt($("#SelectedAccountId").val(), 10) || null,
            SenderEmail: $("#txtSenderEmail").val().trim(),
            SMTP_Server: $("#txtSMTPServer").val().trim(),
            SMTP_Port: parseInt($("#txtSMTPPort").val().trim()) || 0,
            ToEmailId: $("#txtToEmail").val().trim(),
            CCEmailId: $("#txtCCEmail").val().trim(),
            TargetStartTime: targetStartTime,
            IsActive: $("#IsActive").val() === "1",
            emailSettingIds: emailSettingIDAsIntegers
        };

        if (configurationId) {
            configurationData.Id = configurationId;
            configurationData.LastUpdatedUser = 1;
            updateConfiguration(configurationData);
        } else {
            createConfiguration(configurationData);
        }
        $("#addconfiguration").modal("hide");
    });

    // ListView button (expand/collapse)
    $('#tabledisplaydata').on('click', '.ListViewBtn', function (e) {
        e.preventDefault();
        const id = $(this).data("id");
        const tr = $(this).closest('tr');

        if (tr.hasClass('shown')) {
            $(this).html('<i class="fa fa-list" style="color: #ffffff;"></i> View');
            tr.removeClass('shown');
            $(tr).next('.child-row').remove();
        } else {
            $('#configurationsTable tr.shown').each(function () {
                $(this).removeClass('shown');
                $(this).find('.ListViewBtn').html('<i class="fa fa-list" style="color: #ffffff;"></i> View');
                $(this).next('.child-row').remove();
            });
            $(this).html('<i class="fa fa-eye-slash"></i> Hide');
            tr.addClass('shown');
            getConfigDetails(id, tr);
        }
    });

    // View Details button
    $('#tabledisplaydata').on('click', '.viewBtn', function () {
        const id = $(this).data("id");
        getConfigurationById(id);
    });

    // Delete button
    $('#tabledisplaydata').on('click', '.deleteBtn', function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        showConfirmDialog(name, () => {
            deleteConfiguration(id);
        }, 'delete');
    });
});


// Update the existing setupSelect2 function to handle both modal and filter dropdowns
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

    // EXISTING MODAL SELECT2 INITIALIZATION
    $('#SelectEmailSettingID').select2({
        dropdownParent: $('#addconfiguration'),
        placeholder: "Search and Select Email Setting(s)...",
        allowClear: true,
        width: '100%',
        theme: 'default',
        multiple: true
    }).on('select2:open', function () {
        setTimeout(function () {
            $('.select2-container--open .select2-search__field').css('padding-right', '20px');
        }, 0);
    });

    $('#SelectedApplicationId').select2({
        dropdownParent: $('#addconfiguration'),
        placeholder: "Search and Select an application...",
        allowClear: true,
        width: '100%',
        theme: 'default'
    }).on('select2:open', function () {
        setTimeout(function () {
            $('.select2-container--open .select2-search__field').css('padding-right', '20px');
        }, 0);
    });

    $('#SelectedAccountId').select2({
        dropdownParent: $('#addconfiguration'),
        placeholder: "Search and Select an account...",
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
        { selector: '#filterAccountSelect', placeholder: 'Search and Select Account...', filterKey: 'accountName' },
        { selector: '#filterAppSelect', placeholder: 'Search and Select Application...', filterKey: 'appName' }
    ]);
}

// Simplified loadConfigurations using utility function
function loadConfigurations() {
    // Ensure global variables are initialized
    if (typeof applicationNames === 'undefined') {
        window.applicationNames = {};
    }
    if (typeof accountNames === 'undefined') {
        window.accountNames = {};
    }

    // Use utility function for search-aware data loading
    loadDataWithSearchState(getAllConfigurations, performSearchWithPagination);
}

function getAllConfigurations(pageNumber, pageSize) {
    $.ajax({
        url: '/Configurations/GetAllConfigurations',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            // Reset search state when loading all data
            clearSearchState();
            processConfigurationsData(data, pageNumber, pageSize);
        },
        error: function (error) {
            console.error('Error loading configurations:', error);
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading configurations from server</div>');
        }
    });
}

function processConfigurationsData(data, pageNumber, pageSize) {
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
    const paginatedConfigurations = data.slice(startIndex, startIndex + pageSize);

    try {
        renderConfigurations(paginatedConfigurations);
    } catch (error) {
        console.error('Error rendering configurations:', error);
        $('#tabledisplaydata').html('<div class="alert alert-danger">Error rendering configurations. Please check the console for details.</div>');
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

function renderConfigurations(data) {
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
    const accountOptionsHtml = buildSelectOptionsHtml(window.accountNames, 'accountName', 'All Accounts');
    const appOptionsHtml = buildSelectOptionsHtml(window.applicationNames, 'appName', 'All Applications');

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
                    <!-- First Row -->
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Config Name</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Config Name" 
                               data-column="configName"
                               value="${columnFilters.configName || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Account Name</label>
                        <select class="form-control searchable-select" id="filterAccountSelect" data-column="accountName">
                            ${accountOptionsHtml}
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">App Name</label>
                        <select class="form-control searchable-select" id="filterAppSelect" data-column="appName">
                            ${appOptionsHtml}
                        </select>
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Sender Email</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Sender Email" 
                               data-column="senderEmail"
                               value="${columnFilters.senderEmail || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">SMTP Server</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter SMTP Server" 
                               data-column="smtpServer"
                               value="${columnFilters.smtpServer || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">SMTP Port</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter SMTP Port" 
                               data-column="smtpPort"
                               value="${columnFilters.smtpPort || ''}">
                    </div>
                    
                    <!-- Second Row -->
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">To Email ID</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter To Email" 
                               data-column="toEmailId"
                               value="${columnFilters.toEmailId || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">CC Email ID</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter CC Email" 
                               data-column="ccEmailId"
                               value="${columnFilters.ccEmailId || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Target Start Time</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Time" 
                               data-column="targetStartTime"
                               value="${columnFilters.targetStartTime || ''}">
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
                        <label class="form-label small fw-bold text-muted mb-2">Linked Emails</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Linked Emails" 
                               data-column="linkedEmails"
                               value="${columnFilters.linkedEmails || ''}">
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Data Table -->
    <div class="table-responsive">
        <table id="configurationsTable" class="table card-table table-vcenter text-nowrap table-striped" style="width: 100%; table-layout: fixed;">
            <thead class="thead-light">
                <tr>
                    <th class="text-center hidden-column">ID</th>
                    <th class="text-center" style="width: 4%;">S.No</th>
                    <th class="text-center" style="width: 7%;">Config Name</th>   
                    <th class="text-center" style="width: 8%;">Account Name</th>  
                    <th class="text-center" style="width: 7%;">App Name</th>      
                    <th class="text-center" style="width: 9%;">Sender Email</th>  
                    <th class="text-center" style="width: 7%;">SMTP Server</th>   
                    <th class="text-center" style="width: 5%;">SMTP Port</th>     
                    <th class="text-center" style="width: 7%;">To EmailId</th>    
                    <th class="text-center" style="width: 7%;">CC EmailId</th>     
                    <th class="text-center" style="width: 5%;">Start Time</th>
                    <th class="text-center" style="width: 4%;">Status</th>        
                    <th class="text-center" style="width: 15%;">Linked Emails</th> 
                    <th class="text-end" style="width: 15%;">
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
        const colSpan = 14; // Total number of columns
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
                const applicationName = item.applicationId ? (applicationNames?.[item.applicationId] || 'N/A') : 'N/A';
                const accountName = item.accountId ? (accountNames?.[item.accountId] || 'N/A') : 'N/A';
                let linkedEmailsText = 'None';
                if (item.associatedEmailSettings && item.associatedEmailSettings.length > 0) {
                    linkedEmailsText = item.associatedEmailSettings.map(email => email.emailName || '').join(', ');
                }

                // Safe fallback for getActiveText function
                let statusText = 'N/A';
                if (typeof getActiveText === 'function') {
                    statusText = getActiveText(item.isActive);
                } else {
                    statusText = item.isActive ? 'Active' : 'Inactive';
                }

                html += `
                <tr>
                    <td class="text-center hidden-column">${item.id}</td>
                    <td class="text-center">${serialNumber}</td>
                    <td class="text-center" title="${item.configurationSettingName || ''}">${item.configurationSettingName || ''}</td>
                    <td class="text-center" title="${accountName}">${accountName}</td>
                    <td class="text-center" title="${applicationName}">${applicationName}</td>
                    <td class="text-center" title="${item.senderEmail || ''}">${item.senderEmail || ''}</td>
                    <td class="text-center" title="${item.smtP_Server || ''}">${item.smtP_Server || ''}</td>
                    <td class="text-center">${item.smtP_Port || ''}</td>
                    <td class="text-center" title="${item.toEmailId || ''}">${item.toEmailId || ''}</td>
                    <td class="text-center" title="${item.ccEmailId || ''}">${item.ccEmailId || ''}</td>
                    <td class="text-center">${item.targetStartTime || ''}</td>
                    <td class="text-center">${statusText}</td>
                    <td class="text-center" title="${linkedEmailsText}">${linkedEmailsText}</td>
                    <td class="text-end">
                        <a href="#" data-id="${item.id}" class="btn btn-sm btn-info me-1 ListViewBtn">
                            <i class="fa fa-list"></i> View
                        </a>
                        <a href="#" data-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                            <i class="fa fa-eye"></i> View
                        </a>
                        <a href="#" data-id="${item.id}" data-name="${item.configurationSettingName || ''}" class="btn btn-sm btn-danger deleteBtn">
                            <i class="fa fa-trash"></i> Delete
                        </a>
                    </td>
                </tr>`;
            } catch (error) {
                console.error('Error rendering configuration item:', error, 'Item:', item);
                // Continue with next item instead of breaking the entire render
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
            configName: '',
            accountName: '',
            appName: '',
            senderEmail: '',
            smtpServer: '',
            smtpPort: '',
            toEmailId: '',
            ccEmailId: '',
            targetStartTime: '',
            status: '',
            linkedEmails: ''
        };

        // Call the utility function
        clearAllFilters(initialFilters, loadConfigurations, '#filterPanel');
    });

    /*restoreFocusedElement('#filterPanel');*/
    if ($('#filterPanel').length > 0) {
        restoreFocusedElement('#filterPanel');
    }

    // Setup Excel download handler with error handling
    //if (typeof setupExcelDownloadHandler === 'function') {
    //    setupExcelDownloadHandler(prepareDataForExport);
    //} else {
    //    console.warn('setupExcelDownloadHandler function is not available');
    //}
    setupAdvancedExcelDownloadHandler(prepareDataForExport, { tableName: 'Configurations' })
}

// Get current search criteria
function getSearchCriteria() {
    return {
        configName: $('#filterPanel input[data-column="configName"]').val(),
        accountName: $('#filterAccountSelect').val(),
        appName: $('#filterAppSelect').val(),
        senderEmail: $('#filterPanel input[data-column="senderEmail"]').val(),
        smtpServer: $('#filterPanel input[data-column="smtpServer"]').val(),
        smtpPort: $('#filterPanel input[data-column="smtpPort"]').val(),
        toEmailId: $('#filterPanel input[data-column="toEmailId"]').val(),
        ccEmailId: $('#filterPanel input[data-column="ccEmailId"]').val(),
        targetStartTime: $('#filterPanel input[data-column="targetStartTime"]').val(),
        status: $('#filterPanel select[data-column="status"]').val(),
        linkedEmails: $('#filterPanel input[data-column="linkedEmails"]').val()
    };
}

function performSearch(criteria) {
    // Build search parameters
    const searchParams = new URLSearchParams();

    if (criteria.configName) searchParams.append('configurationSettingName', criteria.configName);

    // For Account and App, now we have IDs directly from the select dropdowns
    if (criteria.accountName) {
        searchParams.append('accountId', criteria.accountName); // This is now an ID
    }
    if (criteria.appName) {
        searchParams.append('applicationId', criteria.appName); // This is now an ID
    }

    if (criteria.senderEmail) searchParams.append('senderEmail', criteria.senderEmail);
    if (criteria.smtpServer) searchParams.append('smtpServer', criteria.smtpServer);
    if (criteria.smtpPort) searchParams.append('smtpPort', criteria.smtpPort);
    if (criteria.toEmailId) searchParams.append('toEmailId', criteria.toEmailId);
    if (criteria.ccEmailId) searchParams.append('ccEmailId', criteria.ccEmailId);
    if (criteria.targetStartTime) searchParams.append('targetStartTime', criteria.targetStartTime);
    if (criteria.status) {
        const isActive = criteria.status === 'active';
        searchParams.append('isActive', isActive);
    }
    if (criteria.linkedEmails) searchParams.append('linkedEmails', criteria.linkedEmails);

    $.ajax({
        url: `/Configurations/SearchConfigurations?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            // Re-enable button
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            if (response.success) {
                // Set search state as active using utility function
                setSearchActive(criteria);
                processConfigurationsData(response.data, 1, parseInt($('.displayCount').val()) || 15);
            } else {
                console.error('Search failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            // Re-enable button
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            console.error('Error searching configurations:', error);
            showInfoDialog('Error', 'An error occurred while searching configurations', 'error');
        }
    });
}

// NEW: Function to handle search with pagination (maintains search results)
function performSearchWithPagination(criteria, pageNumber, pageSize) {
    const searchParams = new URLSearchParams();

    if (criteria.configName) searchParams.append('configurationSettingName', criteria.configName);

    if (criteria.accountName) {
        searchParams.append('accountId', criteria.accountName);
    }
    if (criteria.appName) {
        searchParams.append('applicationId', criteria.appName);
    }

    if (criteria.senderEmail) searchParams.append('senderEmail', criteria.senderEmail);
    if (criteria.smtpServer) searchParams.append('smtpServer', criteria.smtpServer);
    if (criteria.smtpPort) searchParams.append('smtpPort', criteria.smtpPort);
    if (criteria.toEmailId) searchParams.append('toEmailId', criteria.toEmailId);
    if (criteria.ccEmailId) searchParams.append('ccEmailId', criteria.ccEmailId);
    if (criteria.targetStartTime) searchParams.append('targetStartTime', criteria.targetStartTime);
    if (criteria.status) {
        const isActive = criteria.status === 'active';
        searchParams.append('isActive', isActive);
    }
    if (criteria.linkedEmails) searchParams.append('linkedEmails', criteria.linkedEmails);

    $.ajax({
        url: `/Configurations/SearchConfigurations?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.success) {
                processConfigurationsData(response.data, pageNumber, pageSize);
            } else {
                console.error('Search pagination failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            console.error('Error searching configurations during pagination:', error);
            showInfoDialog('Error', 'An error occurred while searching configurations', 'error');
        }
    });
}

function getConfigDetails(id, tr) {
    $.ajax({
        url: `/Configurations/GetConfigurationById?id=${id}`,
        type: 'GET',
        success: function (data) {
            let detailsHtml = createChildRowContent(data);
            $(tr).after(`<tr class="child-row"><td colspan="14">${detailsHtml}</td></tr>`);
            $('.child-row .updateConfigBtn').on('click', function () {
                const configId = $(this).data('config-id');
                // editConfigurationForEmail(id, configId);
            });
        },
        error: function (error) {
            console.error('Error fetching configuration details:', error);
            showInfoDialog('Error', 'Failed to fetch configuration details', 'error');
        }
    });
}

function createChildRowContent(data) {
    let detailsHtml = `<div class="details-control"><h4 class="mb-3">Email Setting Details</h4>`;
    if (data.associatedEmailSettings && data.associatedEmailSettings.length > 0) {
        detailsHtml += `<div class="table-responsive"><table class="table table-bordered config-details-table">
            <thead class="thead-light">
                <tr>
                    <th class="text-center" style="width: 20%">Employee No</th>
                    <th class="text-center" style="width: 20%">Employee Name</th>
                    <th class="text-center" style="width: 20%">Email ID</th>
                    <th class="text-center" style="width: 20%">Created By</th>
                    <th class="text-center" style="width: 10%">Created Date</th>
                    <th class="text-center" style="width: 10%">Status</th>
                </tr>
            </thead>
            <tbody>`;
        data.associatedEmailSettings.forEach(config => {
            // Safe date formatting
            let formattedDate = 'N/A';
            if (config.createdDate) {
                if (typeof formatDateToDDMMYYYY === 'function') {
                    formattedDate = formatDateToDDMMYYYY(config.createdDate);
                } else {
                    // Fallback date formatting
                    try {
                        const date = new Date(config.createdDate);
                        formattedDate = date.toLocaleDateString();
                    } catch (error) {
                        formattedDate = 'N/A';
                    }
                }
            }

            detailsHtml += `
                <tr class="childRow">
                    <td class="text-center">${config.emp_No || 'N/A'}</td>
                    <td class="text-center">${config.emp_Name || 'N/A'}</td>
                    <td class="text-center">${config.emailName || 'N/A'}</td>
                    <td class="text-center">${config.createdBy || 'N/A'}</td>
                    <td class="text-center">${formattedDate}</td>
                    <td class="text-center">${config.status ?
                    '<span class="badge bg-success">Active</span>' :
                    '<span class="badge bg-danger">Inactive</span>'}</td>
                </tr>`;
        });
        detailsHtml += `</tbody></table></div>`;
    } else {
        detailsHtml += `<div class="alert alert-info">No Email Setting found for this Configuration.</div>`;
    }
    detailsHtml += `</div>`;
    return detailsHtml;
}

function prepareDataForExport(data) {
    const startingSerialNumber = getStartingSerialNumber();
    return data.map((item, index) => ({
        'Configuration Name': item.configurationSettingName || '',
        'Account': item.accountId ? (accountNames?.[item.accountId] || 'N/A') : 'N/A',
        'Application': item.applicationId ? (applicationNames?.[item.applicationId] || 'N/A') : 'N/A',
        'Sender Email': item.senderEmail || '',
        'SMTP Server': item.smtP_Server || '',
        'SMTP Port': item.smtP_Port || '',
        'To Email ID': item.toEmailId || '',
        'CC Email ID': item.ccEmailId || '',
        'Target Start Time': item.targetStartTime || '',
        'Status': item.isActive ? 'Active' : 'Inactive'
    }));
}

function getConfigurationsCount() {
    $.ajax({
        url: '/Configurations/GetConfigurationsCount',
        type: 'GET',
        success: function (count) {
            $(".doc-badge span").text(count);
        },
        error: function (error) {
            console.error('Error getting configurations count:', error);
        }
    });
}

function getConfigurationById(id) {
    $.ajax({
        url: `/Configurations/GetConfigurationById?id=${id}`,
        type: 'GET',
        success: function (data) {
            clearValidationErrors();
            $("#txtConfigName").val(data.configurationSettingName || "");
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
            if (data.accountId) {
                if ($("#SelectedAccountId option[value='" + data.accountId + "']").length === 0) {
                    const accountName = data.accountName || 'Unknown Account';
                    const newOption = new Option(accountName, data.accountId, true, true);
                    $("#SelectedAccountId").append(newOption);
                }
                $("#SelectedAccountId").val(data.accountId).trigger('change');
            } else {
                $("#SelectedAccountId").val(null).trigger('change');
            }
            $("#txtSenderEmail").val(data.senderEmail || "");
            $("#txtSMTPServer").val(data.smtP_Server || "");
            $("#txtSMTPPort").val(data.smtP_Port || "");
            $("#txtToEmail").val(data.toEmailId || "");
            $("#txtCCEmail").val(data.ccEmailId || "");
            if (data.targetStartTime) {
                let timeValue = data.targetStartTime;
                if (typeof timeValue === 'string' && timeValue.includes('.')) {
                    timeValue = timeValue.split('.')[0];
                    if (timeValue.length > 5) timeValue = timeValue.substring(0, 5);
                }
                $("#TargetStartTime").val(timeValue);
            } else {
                $("#TargetStartTime").val("");
            }
            $("#IsActive").val(data.isActive ? "1" : "0").trigger('change');
            // Set Email Settings multi-select
            if (data.associatedEmailSettingIds && Array.isArray(data.associatedEmailSettingIds)) {
                $("#SelectEmailSettingID").val(data.associatedEmailSettingIds.map(String)).trigger('change');
            } else {
                $("#SelectEmailSettingID").val(null).trigger('change');
            }
            $("#addconfiguration").data("configurationid", data.id);
            $("#addconfiguration .modal-header-title h3").text("Edit Configuration");
            $("#btnSave span").text(" Update");
            $("#addconfiguration").modal("show");
        },
        error: function (error) {
            console.error('Error fetching configuration:', error);
            showInfoDialog('Error', 'Failed to fetch configuration details', 'error');
        }
    });
}

function createConfiguration(configurationData) {
    $.ajax({
        url: '/Configurations/CreateConfiguration',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(configurationData),
        success: function (response) {
            loadConfigurations();
            getConfigurationsCount();
            showInfoDialog('Success', `Configuration "${configurationData.ConfigurationSettingName}" created successfully`, 'success');
        },
        error: function (xhr, status, error) {
            console.error('Error creating configuration:', error);
            let errorMessage = 'Failed to create configuration';
            if (xhr.responseJSON && xhr.responseJSON.message) {
                errorMessage = xhr.responseJSON.message;
            } else if (xhr.responseText) {
                try {
                    const errorObj = JSON.parse(xhr.responseText);
                    if (errorObj.message) errorMessage = errorObj.message;
                } catch (e) { }
            }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function updateConfiguration(configurationData) {
    $.ajax({
        url: '/Configurations/UpdateConfiguration',
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(configurationData),
        success: function (response) {
            loadConfigurations();
            showInfoDialog('Success', `Configuration "${configurationData.ConfigurationSettingName}" updated successfully`, 'success');
        },
        error: function (xhr, status, error) {
            console.error('Error updating configuration:', error);
            let errorMessage = 'Failed to update configuration';
            if (xhr.responseJSON && xhr.responseJSON.message) {
                errorMessage = xhr.responseJSON.message;
            } else if (xhr.responseText) {
                try {
                    const errorObj = JSON.parse(xhr.responseText);
                    if (errorObj.message) errorMessage = errorObj.message;
                } catch (e) { }
            }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function deleteConfiguration(id) {
    $.ajax({
        url: `/Configurations/DeleteConfiguration?id=${id}`,
        type: 'DELETE',
        success: function (response) {
            loadConfigurations();
            getConfigurationsCount();
            showInfoDialog('Success', 'Configuration deleted successfully', 'success');
        },
        error: function (xhr) {
            let errorMessage = 'Failed to delete configuration';
            try {
                let err = xhr.responseJSON?.error || JSON.parse(xhr.responseText).error;
                if (err) {
                    // Try to parse nested error JSON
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
        { field: "#txtConfigName", message: "Configuration Name is required" },
        { field: "#SelectedAccountId", message: "Account is required" },
        { field: "#SelectedApplicationId", message: "Application is required" },
        { field: "#txtSenderEmail", message: "Sender Email ID is required" },
        { field: "#txtSMTPServer", message: "SMTP Server is required" },
        { field: "#txtSMTPPort", message: "SMTP Port is required" },
        { field: "#txtToEmail", message: "To Email ID is required" },
        { field: "#txtCCEmail", message: "CC Email ID is required" },
        { field: "#TargetStartTime", message: "Target Start Time is required" },
        { field: "#IsActive", message: "Status is required" },
        { field: "#SelectEmailSettingID", message: "At least one Email Setting is required" }
    ];
    requiredFields.forEach(item => {
        const $field = $(item.field);
        let value = $field.val();
        const isEmpty = value === null || value === undefined || value === "" ||
            value === "-1" || (typeof value === "string" && value.trim() === "");
        if (isEmpty) {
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

// Helper for time formatting (if needed)
function formatTimeValue(timeStr) {
    if (!timeStr) return '';
    if (typeof timeStr === 'string' && timeStr.includes('.')) {
        timeStr = timeStr.split('.')[0];
    }
    return timeStr;
}