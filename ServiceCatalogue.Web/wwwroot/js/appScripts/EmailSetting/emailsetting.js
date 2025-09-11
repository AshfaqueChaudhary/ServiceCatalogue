document.addEventListener("DOMContentLoaded", () => {
    // Initialize search state with email settings-specific filters
    initializeSearchState({
        emp_No: '',
        emp_Name: '',
        emailName: '',
        status: '',
        linkedConfigurations: ''
    });

    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadEmailSettings);
    setupRealTimeValidation();
    loadEmailSettings();
    getEmailSettingsCount();
    setupSelect2();

    // Setup the search panel toggle using the new utility function
    setupSearchPanelToggle('#searchToggleBtn', '#filterPanel');

    // Setup default Select2 for status fields
    setupDefaultSelect2(['#IsActive'], '#addemailsetting');

    // Reset modal on open
    $('.btn-add').click(function () {
        $("#addEmailSettingForm")[0].reset();
        $("#addemailsetting").removeData("emailId");
        $("#addemailsetting .modal-header-title h3").text("Add Email Setting");
        $("#btnSave span").text(" Save");
        clearValidationErrors();
        $('#IsActive, #SelectConfigurationID').val(null).trigger('change');
    });

    // Form submit handlers
    $("#addEmailSettingForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) return false;

        const emailId = $("#addemailsetting").data("emailId");
        const configIds = $("#SelectConfigurationID").val() || [];
        const configIdsAsIntegers = configIds.map(id => parseInt(id, 10));

        const emailSettingData = {
            id: emailId || 0,
            emp_No: parseInt($("#txtEmpNo").val().trim(), 10),
            emp_Name: $("#txtEmpName").val().trim(),
            emailName: $("#txtEmailName").val().trim(),
            configurationSettingIds: configIdsAsIntegers,
            status: $("#IsActive").val() === "1",
            modifiedBy: 1
        };

        if (emailId) {
            updateEmailSetting(emailSettingData);
        } else {
            delete emailSettingData.id;
            createEmailSetting(emailSettingData);
        }
        $("#addemailsetting").modal("hide");
    });

    // Handle click events for ListView Btn button (expand/collapse functionality)
    $('#tabledisplaydata').on('click', '.ListViewBtn', function (e) {
        e.preventDefault();
        const id = $(this).data("id");
        const tr = $(this).closest('tr');

        if (tr.hasClass('shown')) {
            // Hide the child row
            $(this).html('<i class="fa fa-list" style="color: #ffffff;"></i> View');
            tr.removeClass('shown');
            $(tr).next('.child-row').remove();
        } else {
            // Remove any other shown rows
            $('#emailSettingsTable tr.shown').each(function () {
                $(this).removeClass('shown');
                $(this).find('.ListViewBtn').html('<i class="fa fa-list" style="color: #ffffff;"></i> View');
                $(this).next('.child-row').remove();
            });

            // Show child row with data
            $(this).html('<i class="fa fa-eye-slash"></i> Hide');
            tr.addClass('shown');
            getEmailSettingDetails(id, tr);
        }
    });

    // View button
    $('#tabledisplaydata').on('click', '.viewBtn', function () {
        const id = $(this).data("id");
        getEmailSettingById(id);
    });

    // Delete button
    $('#tabledisplaydata').on('click', '.deleteBtn', function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        showConfirmDialog(name, () => {
            deleteEmailSetting(id);
        }, 'delete');
    });

    // Handle update configuration button click
    $('#tabledisplaydata').on('click', '.updateConfigBtn', function () {
        const configId = $(this).data('config-id');
        // editConfigurationForEmail(null, configId);
    });
});

function setupSelect2() {
    // Add custom styling for checkboxes in select2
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

    $('#SelectConfigurationID').select2({
        dropdownParent: $('#addemailsetting'),
        placeholder: "Search and Select Configuration(s)...",
        allowClear: true,
        width: '100%',
        theme: 'default',
        multiple: true
    }).on('select2:open', function () {
        setTimeout(function () {
            $('.select2-container--open .select2-search__field').css('padding-right', '20px');
        }, 0);
    });

    // Setup filter dropdowns using utility function
    setupFilterSelect2Dropdowns([
        { selector: '#filterConfigurationSelect', placeholder: 'Search by Configuration...', filterKey: 'linkedConfigurations' }
    ]);
}

// Simplified loadEmailSettings using utility function
function loadEmailSettings() {
    // Ensure global variables are initialized
    if (typeof window.configurationNames === 'undefined' || !window.configurationNames) {
        window.configurationNames = {};
        console.warn('configurationNames not properly initialized, using empty object');
    }

    // Use utility function for search-aware data loading
    loadDataWithSearchState(getAllEmailSettings, performSearchWithPagination);
}

function getAllEmailSettings(pageNumber, pageSize) {
    $.ajax({
        url: '/EmailSetting/GetAllEmailSettings',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            // Reset search state when loading all data
            clearSearchState();
            processEmailSettingsData(data, pageNumber, pageSize);
        },
        error: function (error) {
            console.error('Error loading email settings:', error);
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading email settings from server</div>');
        }
    });
}

function processEmailSettingsData(data, pageNumber, pageSize) {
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
    const paginatedEmailSettings = data.slice(startIndex, startIndex + pageSize);

    try {
        renderEmailSettings(paginatedEmailSettings);
    } catch (error) {
        console.error('Error rendering email settings:', error);
        $('#tabledisplaydata').html('<div class="alert alert-danger">Error rendering email settings. Please check the console for details.</div>');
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

function renderEmailSettings(data) {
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
    const configurationOptionsHtml = buildSelectOptionsHtml(window.configurationNames, 'linkedConfigurations', 'All Configurations');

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
                    <!-- Email Settings specific filters in one row -->
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Employee No</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Employee No" 
                               data-column="emp_No"
                               value="${columnFilters.emp_No || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Employee Name</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Employee Name" 
                               data-column="emp_Name"
                               value="${columnFilters.emp_Name || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Email Name</label>
                        <input type="text" class="form-control form-control-sm"
                               placeholder="Filter Email Name"
                               data-column="emailName"
                               value="${columnFilters.emailName || ''}">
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
                        <label class="form-label small fw-bold text-muted mb-2">Linked Configurations</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Configurations" 
                               data-column="linkedConfigurations"
                               value="${columnFilters.linkedConfigurations || ''}">
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Data Table -->
    <div class="table-responsive">
        <table id="emailSettingsTable" class="table card-table table-vcenter text-nowrap table-striped" style="width: 100%; table-layout: auto;">
            <thead class="thead-light">
                <tr>
                    <th class="text-center hidden-column">ID</th>
                    <th class="text-center" style="width: 5%;">S.No</th>
                    <th class="text-center" style="width: 10%;">Employee No</th>
                    <th class="text-center" style="width: 10%;">Employee Name</th>
                    <th class="text-center" style="width: 15%;">Email Name</th>
                    <th class="text-center" style="width: 8%;">Status</th>
                    <th class="text-center" style="width: 10%;">Created By</th>
                    <th class="text-center" style="width: 10%;">Created Date</th>
                    <th class="text-center" style="width: 15%;">Linked Configurations</th>
                    <th class="text-end" style="width: 21%;">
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
                const createdDate = item.createdDate ? new Date(item.createdDate).toLocaleDateString() : 'N/A';
                let linkedConfigsText = 'None';
                //if (item.associatedConfigurations && item.associatedConfigurations.length > 0) {
                //    linkedConfigsText = item.associatedConfigurations.map(config => config.configurationName || config.name).join(', ');
                //}
                if (item.associatedConfigurations && item.associatedConfigurations.length > 0) {
                    linkedConfigsText = item.associatedConfigurations.map(config => config.configurationName || config.name).join(', ');
                } else if (item.linkedConfigurations && item.linkedConfigurations.length > 0) {
                    linkedConfigsText = item.linkedConfigurations.map(config => config.name).join(', ');
                }

                // Safe fallback for getActiveText function 
                let statusText = 'N/A';
                if (typeof getActiveText === 'function') {
                    statusText = getActiveText(item.status);
                } else {
                    statusText = item.status ? 'Active' : 'Inactive';
                }

                html += `
                <tr>
                    <td class="text-center hidden-column">${item.id}</td>
                    <td class="text-center">${serialNumber}</td>
                    <td class="text-center" title="${item.emp_No || ''}">${item.emp_No || ''}</td>
                    <td class="text-center" title="${item.emp_Name || ''}">${item.emp_Name || ''}</td>
                    <td class="text-center" title="${item.emailName || ''}">${item.emailName || ''}</td>
                    <td class="text-center">${statusText}</td>
                    <td class="text-center" title="${item.createdBy || ''}">${item.createdBy || ''}</td>
                    <td class="text-center">${createdDate}</td>
                    <td class="text-center" title="${linkedConfigsText}">${linkedConfigsText}</td>
                    <td class="text-end">
                        <a href="#" data-id="${item.id}" class="btn btn-sm btn-info me-1 ListViewBtn">
                            <i class="fa fa-list"></i> View
                        </a>
                        <a href="#" data-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                            <i class="fa fa-eye"></i> View
                        </a>
                        <a href="#" data-id="${item.id}" data-name="${item.emailName || item.emp_Name || 'Email Setting'}" class="btn btn-sm btn-danger deleteBtn">
                            <i class="fa fa-trash"></i> Delete
                        </a>
                    </td>
                </tr>`;
            } catch (error) {
                console.error('Error rendering email setting item:', error, 'Item:', item);
                // Continue with next item instead of breaking the entire render
            }
        });
    }

    html += `</tbody></table></div>`;
    container.innerHTML = html;

    // ADD COMPREHENSIVE STYLING 
    //$("<style>")
    //    .prop("type", "text/css")
    //    .html(`
    //        #emailSettingsTable th, #emailSettingsTable td {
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
    //        /* Filter Panel Styles - Reduced card header height */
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
    //        #filterPanel .row {
    //            margin-left: -0.75rem;
    //            margin-right: -0.75rem;
    //        }
    //        #filterPanel .row > * {
    //            padding-left: 0.75rem;
    //            padding-right: 0.75rem;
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
    //        }
    //        #filterPanel .select2-container .select2-selection--single .select2-selection__rendered {
    //            padding: 0;
    //            line-height: normal;
    //        }
    //        #filterPanel .select2-container .select2-selection--single .select2-selection__arrow {
    //            height: 100%;
    //            right: 8px;
    //        }
    //        #filterPanel .select2-container--focus .select2-selection--single {
    //            border-color: #86b7fe;
    //            box-shadow: 0 0 0 0.2rem rgba(13, 110, 253, 0.25);
    //        }
    //        /* Responsive Grid Adjustments */
    //        @media (max-width: 768px) {
    //            #filterPanel .card-body {
    //                padding: 1rem;
    //            }
    //            #filterPanel .card-header {
    //                padding: 0.4rem 0.8rem;
    //            }
    //            #filterPanel .col-lg-2 {
    //                margin-bottom: 1rem;
    //            }
    //        }
    //        /* Custom styling for no data row */
    //        .table tbody tr td.text-center.py-4 {
    //            padding: 2rem 1rem;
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
            emp_No: '',
            emp_Name: '',
            emailName: '',
            status: '',
            linkedConfigurations: ''
        };

        // Call the utility function
        clearAllFilters(initialFilters, loadEmailSettings, '#filterPanel');
    });

    // Only restore focused element for pages with filter panels 
    if ($('#filterPanel').length > 0) {
        restoreFocusedElement('#filterPanel');
    }

    // Setup Excel download handler with search state awareness
    setupAdvancedExcelDownloadHandler(prepareDataForExport, { tableName: 'EmailSettings' });
}

function getEmailSettingDetails(id, tr) {
    $.ajax({
        url: `/EmailSetting/GetEmailSettingById?id=${id}`,
        type: 'GET',
        success: function (data) {
            let detailsHtml = createChildRowContent(data);
            // Insert the child row after the current row - adjust colspan based on table structure
            $(tr).after(`<tr class="child-row"><td colspan="10">${detailsHtml}</td></tr>`);

            // Add event listeners for update buttons
            $('.child-row .updateConfigBtn').on('click', function () {
                const configId = $(this).data('config-id');
                // editConfigurationForEmail(id, configId);
            });
        },
        error: function (error) {
            console.error('Error fetching email setting details:', error);
            showInfoDialog('Error', 'Failed to fetch email setting details', 'error');
        }
    });
}

//function createChildRowContent(data) {
//    // Initialize the details HTML variable 
//    let detailsHtml = `<div class="details-control"><h4 class="mb-3">Configuration Details</h4>`;

//    if (data.associatedConfigurations && data.associatedConfigurations.length > 0) {
//        detailsHtml += `<div class="table-responsive"><table class="table table-bordered config-details-table">
//            <thead class="thead-light">
//                <tr>
//                    <th class="text-center" style="width: 20%">Application Name</th>
//                    <th class="text-center" style="width: 10%">SMTP Server</th>
//                    <th class="text-center" style="width: 10%">SMTP Port</th>
//                    <th class="text-center" style="width: 15%">Sender Email</th>
//                    <th class="text-center" style="width: 15%">To Email ID</th>
//                    <th class="text-center" style="width: 15%">CC Email ID</th>
//                    <th class="text-center" style="width: 10%">Target Start Time</th>
//                    <th class="text-center" style="width: 5%">Status</th>
//                </tr>
//            </thead>
//            <tbody>`;

//        data.associatedConfigurations.forEach(config => {
//            detailsHtml += `
//                <tr class="childRow">
//                    <td class="text-center">${config.applicationName || 'N/A'}</td>
//                    <td class="text-center">${config.smtP_Server || 'N/A'}</td>
//                    <td class="text-center">${config.smtP_Port || 'N/A'}</td>
//                    <td>${config.senderEmail || 'N/A'}</td>
//                    <td>${config.toEmail || 'N/A'}</td>
//                    <td>${config.ccEmail || 'N/A'}</td>
//                    <td>${formatTimeValue(config.targetStartTime) || 'N/A'}</td>
//                    <td class="text-center">${config.isActive ?
//                    '<span class="badge bg-success">Active</span>' :
//                    '<span class="badge bg-danger">Inactive</span>'}</td>
//                </tr>`;
//        });

//        detailsHtml += `</tbody></table></div>`;
//    } else {
//        detailsHtml += `<div class="alert alert-info">No configurations found for this email setting.</div>`;
//    }

//    detailsHtml += `</div>`;
//    return detailsHtml;
//}

//removed scroll bar
function createChildRowContent(data) {
    // Initialize the details HTML variable 
    let detailsHtml = `<div class="details-control"><h4 class="mb-3">Configuration Details</h4>`;

    if (data.associatedConfigurations && data.associatedConfigurations.length > 0) {
        detailsHtml += `<div class="table-responsive"><table class="table table-bordered config-details-table" style="table-layout: fixed; width: 100%;">
            <thead class="thead-light">
                <tr>
                    <th class="text-center" style="width: 12%;">Application Name</th>
                    <th class="text-center" style="width: 10%;">SMTP Server</th>
                    <th class="text-center" style="width: 8%;">SMTP Port</th>
                    <th class="text-center" style="width: 15%;">Sender Email</th>
                    <th class="text-center" style="width: 15%;">To Email ID</th>
                    <th class="text-center" style="width: 15%;">CC Email ID</th>
                    <th class="text-center" style="width: 10%;">Target Start Time</th>
                    <th class="text-center" style="width: 8%;">Status</th>
                </tr>
            </thead>
            <tbody>`;

        data.associatedConfigurations.forEach(config => {
            detailsHtml += `
                <tr class="childRow">
                    <td class="text-center text-truncate" style="max-width: 0;">${config.applicationName || 'N/A'}</td>
                    <td class="text-center text-truncate" style="max-width: 0;">${config.smtP_Server || 'N/A'}</td>
                    <td class="text-center">${config.smtP_Port || 'N/A'}</td>
                    <td class="text-truncate" style="max-width: 0;" title="${config.senderEmail || 'N/A'}">${config.senderEmail || 'N/A'}</td>
                    <td class="text-truncate" style="max-width: 0;" title="${config.toEmail || 'N/A'}">${config.toEmail || 'N/A'}</td>
                    <td class="text-truncate" style="max-width: 0;" title="${config.ccEmail || 'N/A'}">${config.ccEmail || 'N/A'}</td>
                    <td class="text-center">${formatTimeValue(config.targetStartTime) || 'N/A'}</td>
                    <td class="text-center">${config.isActive ?
                    '<span class="badge bg-success">Active</span>' :
                    '<span class="badge bg-danger">Inactive</span>'}</td>
                </tr>`;
        });

        detailsHtml += `</tbody></table></div>`;
    } else {
        detailsHtml += `<div class="alert alert-info">No configurations found for this email setting.</div>`;
    }

    detailsHtml += `</div>`;
    return detailsHtml;
}

function getSearchCriteria() {
    return {
        emp_No: $('#filterPanel input[data-column="emp_No"]').val(),
        emp_Name: $('#filterPanel input[data-column="emp_Name"]').val(),
        emailName: $('#filterPanel input[data-column="emailName"]').val(),
        status: $('#filterPanel select[data-column="status"]').val(),
        linkedConfigurations: $('#filterPanel input[data-column="linkedConfigurations"]').val()
    };
}

function performSearch(criteria) {
    const searchParams = new URLSearchParams();

    if (criteria.emp_No) searchParams.append('emp_No', criteria.emp_No);
    if (criteria.emp_Name) searchParams.append('emp_Name', criteria.emp_Name);
    if (criteria.emailName) searchParams.append('emailName', criteria.emailName);
    if (criteria.status) {
        const isActive = criteria.status === 'active';
        searchParams.append('status', isActive);
    }
    if (criteria.linkedConfigurations) searchParams.append('linkedConfigurations', criteria.linkedConfigurations);

    $.ajax({
        url: `/EmailSetting/SearchEmailSettings?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            // Re-enable button
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            if (response.success) {
                // Set search state as active using utility function
                setSearchActive(criteria);
                processEmailSettingsData(response.data, 1, parseInt($('.displayCount').val()) || 15);
            } else {
                console.error('Search failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            // Re-enable button
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            console.error('Error searching email settings:', error);
            showInfoDialog('Error', 'An error occurred while searching email settings', 'error');
        }
    });
}

// Function to handle search with pagination (maintains search results)
function performSearchWithPagination(criteria, pageNumber, pageSize) {
    const searchParams = new URLSearchParams();

    if (criteria.emp_No) searchParams.append('emp_No', criteria.emp_No);
    if (criteria.emp_Name) searchParams.append('emp_Name', criteria.emp_Name);
    if (criteria.emailName) searchParams.append('emailName', criteria.emailName);
    if (criteria.status) {
        const isActive = criteria.status === 'active';
        searchParams.append('status', isActive);
    }
    if (criteria.linkedConfigurations) searchParams.append('linkedConfigurations', criteria.linkedConfigurations);

    $.ajax({
        url: `/EmailSetting/SearchEmailSettings?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.success) {
                processEmailSettingsData(response.data, pageNumber, pageSize);
            } else {
                console.error('Search pagination failed:', response.message);
                showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            console.error('Error searching email settings during pagination:', error);
            showInfoDialog('Error', 'An error occurred while searching email settings', 'error');
        }
    });
}

function prepareDataForExport(data) {
    return data.map((item, index) => ({
        'Employee No': item.emp_No || '',
        'Employee Name': item.emp_Name || '',
        'Email Name': item.emailName || '',
        'Linked Configurations': item.associatedConfigurations?.map(config => config.configurationName || config.name).join(', ') || '',
        'Status': item.status ? 'Active' : 'Inactive',
        'Created By': item.createdBy || '',
        'Created Date': item.createdDate ? new Date(item.createdDate).toLocaleDateString() : ''
    }));
}

function getEmailSettingsCount() {
    $.ajax({
        url: '/EmailSetting/GetEmailSettingsCount',
        type: 'GET',
        success: function (count) {
            $(".doc-badge span").text(count);
        },
        error: function (error) {
            console.error('Error getting email settings count:', error);
        }
    });
}

function getEmailSettingById(id) {
    $.ajax({
        url: `/EmailSetting/GetEmailSettingById?id=${id}`,
        type: 'GET',
        success: function (data) {
            console.log("Email setting data received:", data);

            clearValidationErrors();

            // Step 1: Populate form fields
            $("#txtEmpNo").val(data.emp_No || "");
            $("#txtEmpName").val(data.emp_Name || "");
            $("#txtEmailName").val(data.emailName || "");
            $("#IsActive").val(data.status ? "1" : "0").trigger('change');

            // Step 2: Set the email ID for update
            $("#addemailsetting").data("emailId", data.id);

            // Step 3: Update Select2 dropdown with configurations
            $("#SelectConfigurationID").empty();

            // Get configuration options - these should be unique per ID
            const configOptions = {};

            // Either get from data attribute or window global
            if ($('#SelectConfigurationID').data('configOptions')) {
                Object.assign(configOptions, $('#SelectConfigurationID').data('configOptions'));
            } else if (window.configOptions) {
                Object.assign(configOptions, window.configOptions);
            }

            // Log available configuration options for debugging
            console.log("Available configuration options:", configOptions);

            // If we have configuration options, add them to the dropdown without duplicates
            if (Object.keys(configOptions).length > 0) {
                Object.keys(configOptions).forEach(function (key) {
                    if (!$("#SelectConfigurationID option[value='" + key + "']").length) {
                        const configName = configOptions[key];
                        const newOption = new Option(configName, key, false, false);
                        $("#SelectConfigurationID").append(newOption);
                    }
                });
            } else {
                console.warn("No configuration options found in data sources");
            }

            // Now select the configurations that are associated with this email setting
            var selectedConfigIds = [];

            // Check if linkedConfigurations exists and has items
            if (data.linkedConfigurations && data.linkedConfigurations.length > 0) {
                console.log("Associated configurations found:", data.linkedConfigurations);

                selectedConfigIds = data.linkedConfigurations.map(function (config) {
                    const configId = config.id.toString();

                    // If this configuration ID doesn't exist in our dropdown yet, add it
                    if (!$("#SelectConfigurationID option[value='" + configId + "']").length) {
                        const configName = config.configurationName || config.applicationName || ('Configuration ' + configId);
                        const newOption = new Option(configName, configId, false, false);
                        $("#SelectConfigurationID").append(newOption);
                    }

                    return configId;
                });

                console.log("Selected configuration IDs:", selectedConfigIds);
            }

            // Set selected values in dropdown
            $("#SelectConfigurationID").val(selectedConfigIds).trigger('change');

            // Update modal title and button text
            $("#addemailsetting .modal-header-title h3").text("Edit Email Setting");
            $("#btnSave span").text(" Update");

            // Show modal
            $("#addemailsetting").modal("show");
        },
        error: function (error) {
            console.error('Error fetching email setting:', error);
            showInfoDialog('Error', 'Failed to fetch email setting details', 'error');
        }
    });
}

// Helper function to format time value 
function formatTimeValue(timeStr) {
    if (!timeStr) return '';

    // If timeStr is in a format like "06:11:32.8170000"
    if (typeof timeStr === 'string' && timeStr.includes('.')) {
        // Remove milliseconds and just keep HH:MM:SS or HH:MM
        timeStr = timeStr.split('.')[0];
    }

    return timeStr;
}

function createEmailSetting(emailSettingData) {
    $.ajax({
        url: '/EmailSetting/CreateEmailSetting',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(emailSettingData),
        success: function (response) {
            loadEmailSettings();
            getEmailSettingsCount();
            showInfoDialog('Success', `Email Setting "${emailSettingData.emp_Name || emailSettingData.emailName}" created successfully`, 'success');
        },
        error: function (xhr, status, error) {
            console.error('Error creating email setting:', error);
            let errorMessage = 'Failed to create email setting';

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

function updateEmailSetting(emailSettingData) {
    console.log("Sending update request with data:", emailSettingData);

    // Make a copy to ensure we don't modify the original object
    const formattedData = {
        id: emailSettingData.id,
        emp_No: emailSettingData.emp_No,
        emp_Name: emailSettingData.emp_Name,
        emailName: emailSettingData.emailName,
        configurationSettingIds: emailSettingData.configurationSettingIds,
        status: emailSettingData.status
    };

    $.ajax({
        url: '/EmailSetting/UpdateEmailSetting',
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(formattedData),
        success: function (response) {
            loadEmailSettings();
            showInfoDialog('Success', `Email Setting "${formattedData.emailName || formattedData.emp_Name}" updated successfully`, 'success');
        },
        error: function (xhr, status, error) {
            console.error('Error updating email setting:', error);
            console.error('Response text:', xhr.responseText);

            let errorMessage = 'Failed to update email setting';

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

function deleteEmailSetting(id) {
    $.ajax({
        url: `/EmailSetting/DeleteEmailSetting?id=${id}`,
        type: 'DELETE',
        success: function (response) {
            loadEmailSettings();
            getEmailSettingsCount();
            showInfoDialog('Success', 'Email Setting deleted successfully', 'success');
        },
        error: function (error) {
            console.error('Error deleting email setting:', error);
            showInfoDialog('Error', 'Failed to delete email setting', 'error');
        }
    });
}

function validateForm() {
    clearValidationErrors();
    let isValid = true;
    const requiredFields = [
        { field: "#SelectConfigurationID", message: "Configuration is required" },
        { field: "#txtEmpNo", message: "Employee Number is required" },
        { field: "#txtEmpName", message: "Employee Name is required" },
        { field: "#txtEmailName", message: "Email Name is required" },
        { field: "#IsActive", message: "Status is required" }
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