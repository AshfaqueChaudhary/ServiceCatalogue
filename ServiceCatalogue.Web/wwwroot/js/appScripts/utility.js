/**
 * Contains reusable functions for pagination, search, data export, and common UI operations
 */

// Global variables
let all_Data = []; // Will be populated by individual page scripts

/**
 * PAGINATION FUNCTIONS
 */

// Initialize pagination controls with default values

function setupPasswordToggle() {
    // Remove any existing click handlers first to avoid duplicates
    $(document).off('click', '.toggle-password');

    // Add a direct click handler to the specific toggle-password element
    $('.toggle-password').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();

        // Toggle the icon classes
        $(this).toggleClass("fa-eye fa-eye-slash");

        // Find the closest password input and toggle its type
        var input = $(this).closest('.pass-group').find('.pass-input');

        // Toggle the input type between password and text
        if (input.attr("type") === "password") {
            input.attr("type", "text");
        } else {
            input.attr("type", "password");
        }

        return false;
    });
}

function setupPagination() {
    $('#hfPagenumber').val(1);
    $('#pagenumber').text(1);
    $('#moveTo').val(1);
    $('#totalPagenumber').text(1);
    $('#btnPrevious, #btnNext, #btnMoveTo').prop('disabled', true);
}

// Update pagination button states based on current page and total pages
function updatePaginationButtons() {
    let currentPage = Number($('#pagenumber').text());
    let totalPages = Number($('#totalPagenumber').text());

    $('#btnPrevious, #btnNext, #btnMoveTo').prop('disabled', false);

    if (totalPages === 1 || currentPage === 1) {
        $('#btnPrevious').prop('disabled', true);
    }

    if (currentPage === totalPages) {
        $('#btnNext').prop('disabled', true);
    }

    if (totalPages === 0) {
        $('#btnNext, #btnMoveTo').prop('disabled', true);
    }
}

// Setup pagination event handlers - call from document ready function
function setupPaginationHandlers(loadPageFunction) {
    // Display count change (items per page)
    $('.displayCount').on('change', function () {
        $('#hfPagenumber').val(1);
        $('#pagenumber').text(1);
        $('#moveTo').val(1);
        loadPageFunction();
    });

    // Next page button
    $('#btnNext').on('click', function () {
        const totalPages = Number($('#totalPagenumber').text());
        let currentPage = Number($('#hfPagenumber').val());

        if (totalPages - currentPage >= 1) {
            currentPage++;
            $('#hfPagenumber').val(currentPage);
            $('#pagenumber').text(currentPage);
            $('#moveTo').val(currentPage);
            $('#btnPrevious').prop('disabled', false);
            loadPageFunction();

            if (totalPages - currentPage === 0) {
                $('#btnNext').prop('disabled', true);
            }
        } else {
            $('#btnNext').prop('disabled', true);
        }
    });

    // Previous page button
    $('#btnPrevious').on('click', function () {
        let currentPage = Number($('#hfPagenumber').val());

        if (currentPage > 1) {
            currentPage--;
            $('#hfPagenumber').val(currentPage);
            $('#pagenumber').text(currentPage);
            $('#moveTo').val(currentPage);
            $('#btnNext').prop('disabled', false);

            if (currentPage === 1) {
                $('#btnPrevious').prop('disabled', true);
            }
            loadPageFunction();
        }
    });

    // Go to page input field
    $('#moveTo').on('blur', function () {
        let pageNum = Number($(this).val());
        const totalPages = Number($('#totalPagenumber').text());

        if (pageNum > 0 && pageNum <= totalPages) {
            $('#hfPagenumber').val(pageNum);
            $('#pagenumber').text(pageNum);
            loadPageFunction();
            updatePaginationButtons();
        } else {
            $(this).val('');
        }
    });

    // Go to page button
    $('#btnMoveTo').on('click', function () {
        let pageNum = Number($('#moveTo').val());
        const totalPages = Number($('#totalPagenumber').text());

        if (pageNum > 0 && pageNum <= totalPages) {
            $('#hfPagenumber').val(pageNum);
            $('#pagenumber').text(pageNum);
            loadPageFunction();
            updatePaginationButtons();
        }
    });
}

/**
 * SEARCH FUNCTIONS
 */

// Setup table search functionality
function setupTableSearch(loadPageFunction) {
    const searchInput = $('#tableSearch input');
    if (searchInput.length === 0) {
        const searchHtml = `
            <div class="input-group">
                <span class="input-group-text"><i class="fas fa-search"></i></span>
                <input type="text" class="form-control form-control-sm" placeholder="Search..." id="txtTableSearch">
            </div>
        `;
        $('#tableSearch').html(searchHtml);
        $('#txtTableSearch').on('keyup', function () {
            // Reset to page 1 when searching
            $('#hfPagenumber').val(1);
            $('#pagenumber').text(1);
            $('#moveTo').val(1);

            // Reload with the current search term
            loadPageFunction();
        });
    }
}

// Filter data based on search term
function filterData(data, searchTerm) {
    if (!searchTerm) return data;

    return data.filter(item => {
        return Object.values(item).some(value =>
            String(value).toLowerCase().includes(searchTerm.toLowerCase())
        );
    });
}

/**
 * EXCEL EXPORT FUNCTIONS
 */

// Setup Excel download button handler
function setupExcelDownloadHandler(prepareDataForExportFn) {
    $('.table-download-btn').off('click').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();

        // Get current search term
        const searchTerm = $('#txtTableSearch').val()?.toLowerCase() || '';

        // Get the current filtered data
        let exportData = [];

        if (all_Data && all_Data.length > 0) {
            exportData = searchTerm ?
                filterData(all_Data, searchTerm) : all_Data;
        }

        // Prepare formatted data
        const formattedData = prepareDataForExportFn(exportData);

        // Generate filename
        const tableName = $('h3.page-title').text() || $('.card-title').first().text() || 'Table_Data';
        const filename = `${tableName.replace(/\s+/g, '_')}_${new Date().toISOString().slice(0, 10)}`;

        // Export to Excel
        exportToExcel(formattedData, filename);
    });
}

//new legacy function 
//function setupExcelDownloadHandler(prepareDataForExportFn) {
//    $('.table-download-btn').off('click').on('click', function (e) {
//        e.preventDefault();
//        e.stopPropagation();

//        console.log('Legacy Export button clicked');

//        // Get current search term from legacy search
//        const searchTerm = $('#txtTableSearch').val()?.toLowerCase() || '';

//        // Get the current filtered data
//        let exportData = [];

//        if (window.all_Data && window.all_Data.length > 0) {
//            exportData = searchTerm ?
//                filterData(window.all_Data, searchTerm) : window.all_Data;
//        }

//        console.log('Legacy search term:', searchTerm);
//        console.log('All data length:', window.all_Data ? window.all_Data.length : 0);
//        console.log('Export data length:', exportData.length);

//        // Check if we have data to export
//        if (!exportData || exportData.length === 0) {
//            console.warn('No data available for export');
//            showInfoDialog('No Data', 'No data available to export', 'info');
//            return;
//        }

//        // Prepare formatted data
//        const formattedData = prepareDataForExportFn(exportData);

//        if (!formattedData || formattedData.length === 0) {
//            console.warn('No formatted data available for export');
//            showInfoDialog('No Data', 'No data available to export after formatting', 'info');
//            return;
//        }

//        // Generate filename (simple approach for legacy)
//        const tableName = $('h3.page-title').text() || $('.card-title').first().text() || document.title || 'Table_Data';
//        const exportType = searchTerm ? 'SearchResults' : 'AllData';
//        const filename = `${tableName.replace(/\s+/g, '_')}_${exportType}_${new Date().toISOString().slice(0, 10)}`;

//        console.log('Exporting to file:', filename);

//        // Export to Excel
//        exportToExcel(formattedData, filename);
//    });
//}
//new legacy function 

// separate search download working with this
//function setupExcelDownloadHandler(prepareDataForExportFn, options = {}) {
//    $('.table-download-btn').off('click').on('click', function (e) {
//        e.preventDefault();
//        e.stopPropagation();

//        console.log('Export button clicked');
//        console.log('Search state active:', isSearchActive());
//        console.log('All data length:', window.all_Data ? window.all_Data.length : 0);

//        let exportData = [];
//        let exportType = '';

//        // Check if we're using the new search state management system
//        if (typeof isSearchActive === 'function') {
//            // NEW SEARCH STATE SYSTEM (Servers, Configurations, Applications)
//            if (isSearchActive()) {
//                // If search is active, export only the search results
//                exportData = window.all_Data || [];
//                exportType = 'Search Results';
//                console.log('Exporting search results:', exportData.length, 'records');
//            } else {
//                // If no search is active, export all data
//                exportData = window.all_Data || [];
//                exportType = 'All Data';
//                console.log('Exporting all data:', exportData.length, 'records');
//            }
//        } else {
//            // LEGACY SEARCH SYSTEM (Domain and other older pages)
//            const searchTerm = $('#txtTableSearch').val()?.toLowerCase() || '';

//            if (window.all_Data && window.all_Data.length > 0) {
//                if (searchTerm) {
//                    exportData = filterData(window.all_Data, searchTerm);
//                    exportType = 'Search Results';
//                    console.log('Exporting legacy search results:', exportData.length, 'records');
//                } else {
//                    exportData = window.all_Data;
//                    exportType = 'All Data';
//                    console.log('Exporting all legacy data:', exportData.length, 'records');
//                }
//            }
//        }

//        // Check if we have data to export
//        if (!exportData || exportData.length === 0) {
//            console.warn('No data available for export');
//            showInfoDialog('No Data', 'No data available to export', 'info');
//            return;
//        }

//        // Prepare formatted data using the provided function
//        const formattedData = prepareDataForExportFn(exportData);
//        console.log('Formatted data for export:', formattedData.length, 'records');

//        if (!formattedData || formattedData.length === 0) {
//            console.warn('No formatted data available for export');
//            showInfoDialog('No Data', 'No data available to export after formatting', 'info');
//            return;
//        }

//        // Generate filename
//        const defaultTableName = options.tableName ||
//            $('h3.page-title').text() ||
//            $('.card-title').first().text() ||
//            'Table_Data';

//        const tableName = defaultTableName.replace(/\s+/g, '_');
//        const searchSuffix = exportType === 'Search Results' ? '_SearchResults' : '_AllData';
//        const filename = `${tableName}${searchSuffix}_${new Date().toISOString().slice(0, 10)}`;

//        console.log('Exporting to file:', filename);

//        // Export to Excel
//        exportToExcel(formattedData, filename);
//    });
//}

//for both download legacy and filter search
/**
 * EXCEL EXPORT FUNCTIONS
 */


// test separted
function setupAdvancedExcelDownloadHandler(prepareDataForExportFn, options = {}) {
    $('.table-download-btn').off('click').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();

        let exportData = [];
        let exportType = '';

        // Check if search is active in the new system
        if (isSearchActive()) {
            // If search is active, export only the search results
            exportData = window.all_Data || [];
            exportType = 'Search Results';
        } else {
            // If no search is active, export all data
            exportData = window.all_Data || [];
            exportType = 'All Data';
        }
        // Check if we have data to export
        if (!exportData || exportData.length === 0) {
            console.warn('No data available for export');
            showInfoDialog('No Data', 'No data available to export', 'info');
            return;
        }
        // Prepare formatted data using the provided function
        const formattedData = prepareDataForExportFn(exportData);

        if (!formattedData || formattedData.length === 0) {
            console.warn('No formatted data available for export');
            showInfoDialog('No Data', 'No data available to export after formatting', 'info');
            return;
        }

        // Generate filename
        const defaultTableName = options.tableName ||
            $('h3.page-title').text() ||
            $('.card-title').first().text() ||
            document.title ||
            'Table_Data';

        const tableName = defaultTableName.replace(/\s+/g, '_');
        const searchSuffix = exportType === 'Search Results' ? '_SearchResults' : '_AllData';
        const filename = `${tableName}${searchSuffix}_${new Date().toISOString().slice(0, 10)}`;

        // Export to Excel
        exportToExcel(formattedData, filename);
    });
}
// test separted 


// Export data to Excel file
function exportToExcel(data, filename) {
    if (!data || data.length === 0) {
        showInfoDialog('No Data', 'No data available to export', 'info');
        return;
    }

    try {
        // Load SheetJS library if not already loaded
        if (typeof XLSX === 'undefined') {
            console.error("XLSX library not loaded");
            showInfoDialog('Export Error', 'Excel export requires the XLSX library', 'error');
            return;
        }

        const ws = XLSX.utils.json_to_sheet(data);
        const wb = XLSX.utils.book_new();
        XLSX.utils.book_append_sheet(wb, ws, "Data");
        XLSX.writeFile(wb, `${filename}.xlsx`);
    } catch (error) {
        console.error("Export to Excel failed:", error);
        showInfoDialog('Export Error', `Failed to export Excel: ${error.message}`, 'error');
    }
}

/**
 * FORM VALIDATION FUNCTIONS
 */

// Clear validation errors from a form
//function clearValidationErrors() {
//    $(".error-text, .text-danger, .invalid-feedback").remove();
//    $(".is-invalid").removeClass("is-invalid");
//}

//for real time error
function validateField($field) {
    clearValidationForField($field);

    // Get field value and trim if it's a string
    let value = $field.val();
    if (typeof value === 'string') {
        value = value.trim();
    }

    // Check if field is required
    const isRequired = $field.attr('required') !== undefined || $field.hasClass('required');

    // Empty check for required fields
    if (isRequired && (!value || value === "-1")) {
        const fieldName = $field.attr('placeholder') || $field.attr('name') || "This field";
        showFieldError($field, `${fieldName} is required`);
        return false;
    }

    // Skip other validations if empty and not required
    if (!value && !isRequired) {
        return true;
    }

    // Email validation
    if ($field.attr('type') === 'email' || $field.hasClass('email')) {
        const emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
        if (!emailRegex.test(value)) {
            showFieldError($field, 'Please enter a valid email address');
            return false;
        }
    }

    // Number validation
    if ($field.attr('type') === 'number' || $field.hasClass('number')) {
        if (isNaN(parseFloat(value)) || !isFinite(value)) {
            showFieldError($field, 'Please enter a valid number');
            return false;
        }

        // Min/max validation for numbers
        const min = parseFloat($field.attr('min'));
        const max = parseFloat($field.attr('max'));

        if (!isNaN(min) && parseFloat(value) < min) {
            showFieldError($field, `Value must be at least ${min}`);
            return false;
        }

        if (!isNaN(max) && parseFloat(value) > max) {
            showFieldError($field, `Value must be at most ${max}`);
            return false;
        }
    }

    // Min length validation
    const minLength = parseInt($field.attr('minlength'));
    if (!isNaN(minLength) && value.length < minLength) {
        showFieldError($field, `Must be at least ${minLength} characters`);
        return false;
    }

    // Max length validation
    const maxLength = parseInt($field.attr('maxlength'));
    if (!isNaN(maxLength) && value.length > maxLength) {
        showFieldError($field, `Cannot exceed ${maxLength} characters`);
        return false;
    }

    // URL validation
    if ($field.hasClass('url-field')) {
        const urlRegex = /^(https?:\/\/)?([\da-z.-]+)\.([a-z.]{2,6})([/\w .-]*)*\/?$/;
        if (!urlRegex.test(value)) {
            showFieldError($field, 'Please enter a valid URL');
            return false;
        }
    }

    // Password strength validation
    if ($field.hasClass('password-strength')) {
        const passwordRegex = /^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*#?&])[A-Za-z\d@$!%*#?&]{8,}$/;
        if (!passwordRegex.test(value)) {
            showFieldError($field, 'Password must be at least 8 characters with letters, numbers, and special characters');
            return false;
        }
    }

    // Custom pattern validation
    const pattern = $field.attr('pattern');
    if (pattern && value) {
        const regex = new RegExp(pattern);
        if (!regex.test(value)) {
            const patternMessage = $field.attr('data-pattern-message') || 'Please enter a valid value';
            showFieldError($field, patternMessage);
            return false;
        }
    }

    // Validation passed
    return true;
}
function clearValidationForField($field) {
    // Remove error messages
    const $parent = $field.parent();
    $parent.find('.error-text').remove();
    /*$field.removeClass('is-invalid').addClass('is-valid');*/
    $field.removeClass('is-invalid');

    // Handle special case for select2
    if ($field.hasClass('select2-hidden-accessible')) {
        $parent.find('.select2-container').removeClass('is-invalid').addClass('is-valid');
    }

    // Handle special case for password fields with toggle
    if ($field.parent().hasClass('password-field-wrapper')) {
        $field.parent().next('.error-text').remove();
    }
}
function showFieldError($field, message) {
    // For normal fields
    $field.removeClass('is-valid').addClass('is-invalid');

    // For select2 fields
    if ($field.hasClass('select2-hidden-accessible')) {
        $field.next('.select2-container').removeClass('is-valid').addClass('is-invalid');
    }

    // Insert error message after the field or its wrapper
    let $target = $field;

    // Special handling for password fields with toggle button
    if ($field.parent().hasClass('password-field-wrapper')) {
        $target = $field.parent();
    }

    // Check if error message already exists
    if ($target.next('.error-text').length === 0) {
        $target.after(`<small class="text-danger error-text">${message}</small>`);
    } else {
        $target.next('.error-text').text(message);
    }
}
function clearValidationErrors() {
    $('.error-text').remove();
    $('.is-invalid').removeClass('is-invalid');
    $('.is-valid').removeClass('is-valid');
}
/**
 * Validates a single field and shows/hides error messages
 * @param {jQuery} $field - The jQuery element representing the field to validate
 * @returns {boolean} - Whether the field is valid
 */
//for real time error
// Handle real-time validation as user types or changes fields
function setupRealTimeValidation() {
    //$(document).off('input change', 'input, select, textarea');

    //$(document).on('input change', 'input, select, textarea', function () {
    //    const $field = $(this);

    //    // If the field has a value now, remove any error message
    //    if ($field.val() && $field.val().trim() !== '' && $field.val() !== '-1') {
    //        // Find and remove adjacent error messages
    //        const errorElement = $field.next('.error-text, .invalid-feedback, .text-danger');
    //        if (errorElement.length) {
    //            errorElement.remove();
    //        }
    //    }
    //});

    // Apply validation on blur for all text inputs, textareas and select elements
    $(document).on('blur', 'input[type="text"], input[type="password"],input[type="time"], input[type="email"], input[type="number"], textarea, select', function () {
        validateField($(this));
    });

    // Apply validation on change for select elements and checkboxes
    $(document).on('change', 'select, input[type="checkbox"], input[type="radio"]', function () {
        validateField($(this));
    });

    // Apply validation as user types (with delay)
    let typingTimer;
    $(document).on('keyup', 'input[type="text"], input[type="password"], input[type="time"], input[type="email"], input[type="number"], textarea', function () {
        const $input = $(this);
        clearTimeout(typingTimer);
        typingTimer = setTimeout(function () {
            validateField($input);
        }, 500); // 500ms delay to avoid validating on each keystroke
    });

    // Clear timer on keydown
    $(document).on('keydown', 'input[type="text"], input[type="password"], input[type="time"], input[type="email"], input[type="number"], textarea', function () {
        clearTimeout(typingTimer);
    });

    // Special handling for Select2 controls
    $(document).on('select2:select change', '.select2', function () {
        const $field = $(this);

        if ($field.val() && $field.val().trim() !== '' && $field.val() !== '-1') {
            // Find and remove adjacent error messages
            const errorElement = $field.parent().find('.error-text, .invalid-feedback, .text-danger');
            if (errorElement.length) {
                errorElement.remove();
            }
        }
    });
}

/*for separate columns search.*/
/**
 * @param {string} toggleButtonSelector - The selector for the toggle button (e.g., '#searchToggleBtn').
 * @param {string} filterRowSelector - The selector for the filter row to be shown/hidden (e.g., '#filterRow').
 */
function setupSearchPanelToggle(toggleButtonSelector, filterRowSelector) {
    let filtersVisible = false; // State is managed within this closure

    $(document).on('click', toggleButtonSelector, function () {
        const $filterRow = $(filterRowSelector);
        const $searchIcon = $(this).find('i');

        if (filtersVisible) {
            // Hide filters
            $filterRow.hide();
            $searchIcon.removeClass('fa-search-minus').addClass('fa-search');
            $(this).removeClass('btn-primary').addClass('btn-outline-primary');
            filtersVisible = false;
        } else {
            // Show filters
            $filterRow.show();
            $searchIcon.removeClass('fa-search').addClass('fa-search-minus');
            $(this).removeClass('btn-outline-primary').addClass('btn-primary');
            filtersVisible = true;
        }
    });
}
/*for separate columns search.*/


/**
 * DIALOG FUNCTIONS
 */

// Show an information dialog
function showInfoDialog(title, message, type = 'info') {
    let iconClass = 'feather-info-circle text-info';

    if (type === 'success') {
        iconClass = 'feather-check-circle text-success';
    } else if (type === 'error') {
        iconClass = 'feather-x-circle text-danger';
    } else if (type === 'warning') {
        iconClass = 'feather-alert-circle text-warning';
    }

    $(".delete-wrap").html(`
        <div class="del-icon"><i class="${iconClass}"></i></div>
        <h2>${title}</h2>
        <p>${message}</p>
        <div class="submit-section">
            <a href="#" class="btn btn-primary" data-bs-dismiss="modal">OK</a>
        </div>
    `);

    $("#infoModal").modal("show");
}

// Show a confirmation dialog
function showConfirmDialog(itemName, confirmCallback, actionType = 'delete') {
    $(".delete-wrap").html(`
        <div class="del-icon"><i class="feather-x-circle"></i></div>
        <h2>Are you sure you want to ${actionType}</h2>
        <p id="deleteItemName">"${itemName}"</p>
        <div class="submit-section">
            <a href="#" id="confirmAction" class="btn btn-success me-2">Yes</a>
            <a href="#" class="btn btn-danger" data-bs-dismiss="modal">No</a>
        </div>
    `);

    $("#infoModal").modal("show");
    $("#confirmAction").one("click", function (e) {
        e.preventDefault();
        confirmCallback();
    });
}

/**
 * UTILITY FUNCTIONS
 */

// Get text representation of active/inactive status
function getActiveText(value) {
    if (value === true || value === "1" || value === 1) {
        return "Active";
    }
    return "Inactive";
}

// Check if a string is a valid IP address
function isValidIP(ip) {
    const pattern = /^(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$/;
    return pattern.test(ip);
}

// Calculate starting serial number for tables based on pagination
function getStartingSerialNumber() {
    const pageNumber = parseInt($('#hfPagenumber').val(), 10) || 1;
    const pageSize = parseInt($('.displayCount option:selected').val(), 10) || 15;
    return (pageNumber - 1) * pageSize + 1;
}

// Setup Select2 controls with default options
function setupDefaultSelect2(selectorArray, modalId) {
    selectorArray.forEach(selector => {
        $(selector).prepend('<option value="-1" disabled hidden>Select an option</option>').val('-1').select2({
            dropdownParent: $(modalId),
            placeholder: "Select an option",
            allowClear: true,
            width: '100%',
            theme: 'default',
            minimumResultsForSearch: Infinity // Disable search box
        });

        // Disable the -1 option if it exists
        //if ($(selector + " option[value='-1']").length > 0) {
        //    $(selector + " option[value='-1']").prop('disabled', true);
        //}
    });
}

function formatDateToDDMMYYYY(dateStr) {
    if (!dateStr) return 'N/A';
    const date = new Date(dateStr);
    if (isNaN(date)) return 'N/A';
    const day = String(date.getDate()).padStart(2, '0');
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const year = date.getFullYear();
    return `${day}/${month}/${year}`;
}

/*SEARCH STATE MANAGEMENT STARTS*/

// Global search state variables
window.searchStateManager = {
    isSearchActive: false,
    lastSearchCriteria: null,
    columnFilters: {},
    focusedElement: null
};

/**
 * Initialize search state management for a page
 * @param {Object} initialFilters - Initial filter structure (e.g., {serverName: '', serverIP: ''})
 */
function initializeSearchState(initialFilters) {
    window.searchStateManager.isSearchActive = false;
    window.searchStateManager.lastSearchCriteria = null;
    window.searchStateManager.columnFilters = { ...initialFilters };
    window.searchStateManager.focusedElement = null;
}

/**
 * Set search state as active with criteria
 * @param {Object} criteria - Search criteria object
 */
function setSearchActive(criteria) {
    window.searchStateManager.isSearchActive = true;
    window.searchStateManager.lastSearchCriteria = { ...criteria };

    // Update column filters with search criteria
    Object.keys(criteria).forEach(key => {
        if (criteria[key]) {
            window.searchStateManager.columnFilters[key] = criteria[key];
        }
    });
}

/**
 * Clear search state and reset to show all data
 */
function clearSearchState() {
    window.searchStateManager.isSearchActive = false;
    window.searchStateManager.lastSearchCriteria = null;
    window.searchStateManager.focusedElement = null;

    // Reset all filter values
    Object.keys(window.searchStateManager.columnFilters).forEach(key => {
        window.searchStateManager.columnFilters[key] = '';
    });
}

/**
 * Check if search is currently active
 * @returns {boolean}
 */
function isSearchActive() {
    return window.searchStateManager.isSearchActive;
}

/**
 * Get last search criteria
 * @returns {Object|null}
 */
function getLastSearchCriteria() {
    return window.searchStateManager.lastSearchCriteria;
}

/**
 * Get current column filters
 * @returns {Object}
 */
function getColumnFilters() {
    return window.searchStateManager.columnFilters;
}

/**
 * Update a specific column filter
 * @param {string} column - Column name
 * @param {string} value - Filter value
 */
function updateColumnFilter(column, value) {
    window.searchStateManager.columnFilters[column] = value || '';
}

/**
 * Store focused element information for restoration after search
 * @param {string} column - Column name
 * @param {number} cursorPosition - Cursor position in input field
 */
function storeFocusedElement(column, cursorPosition = 0) {
    window.searchStateManager.focusedElement = {
        column: column,
        cursorPosition: cursorPosition
    };
}

/**
 * Restore focus to previously focused element
 * @param {string} filterPanelSelector - Selector for the filter panel (e.g., '#filterPanel')
 */
function restoreFocusedElement(filterPanelSelector = '#filterPanel') {
    const focusedElement = window.searchStateManager.focusedElement;
    if (focusedElement) {
        setTimeout(() => {
            const targetInput = $(`${filterPanelSelector} input[data-column="${focusedElement.column}"], ${filterPanelSelector} select[data-column="${focusedElement.column}"]`);
            if (targetInput.length) {
                targetInput.focus();

                // Restore cursor position for text inputs
                if (targetInput.is('input[type="text"]') && focusedElement.cursorPosition !== undefined) {
                    const inputElement = targetInput[0];
                    if (inputElement.setSelectionRange) {
                        inputElement.setSelectionRange(focusedElement.cursorPosition, focusedElement.cursorPosition);
                    }
                }
            }
            // Clear the focused element after restoration
            window.searchStateManager.focusedElement = null;
        }, 10); // Small delay to ensure DOM is ready
    }
}

/**
 * Generic column filters setup function
 * @param {string} filterPanelSelector - Selector for the filter panel (e.g., '#filterPanel')
 */
function setupColumnFilters(filterPanelSelector = '#filterPanel') {
    // Clear existing filters
    $(`${filterPanelSelector} input, ${filterPanelSelector} select`).off('keyup change');

    // Setup text input filters - NO AUTO-SEARCH
    $(`${filterPanelSelector} input[type="text"]`).on('keyup', function () {
        const column = $(this).data('column');
        const value = $(this).val();

        // Store focused element info
        storeFocusedElement(column, this.selectionStart);

        // Only update the filter values, don't trigger search
        updateColumnFilter(column, value);
    });

    // Setup select dropdown filters - NO AUTO-SEARCH
    $(`${filterPanelSelector} select`).on('change', function () {
        const column = $(this).data('column');
        const value = $(this).val();

        storeFocusedElement(column, 0);
        updateColumnFilter(column, value);
    });
}

/**
 * Generic search button setup
 * @param {string} searchButtonSelector - Selector for search button (e.g., '#searchBtn')
 * @param {Function} performSearchFunction - Function to call when search is triggered
 * @param {Function} getSearchCriteriaFunction - Function that returns current search criteria
 */
function setupSearchButton(searchButtonSelector, performSearchFunction, getSearchCriteriaFunction) {
    $(searchButtonSelector).off('click').on('click', function () {
        // Disable button to prevent multiple clicks
        $(this).prop('disabled', true);
        $(this).html('<i class="fas fa-spinner fa-spin me-1"></i>Searching...');

        // Get current filter values
        const searchCriteria = getSearchCriteriaFunction();

        // Reset to page 1
        resetToFirstPage();

        // Perform search
        performSearchFunction(searchCriteria);
    });
}

/**
 * Generic clear all filters function
 * @param {Object} initialFilters - Initial filter structure to reset to
 * @param {Function} loadDataFunction - Function to call to reload data
 * @param {string} filterPanelSelector - Selector for the filter panel
 */
function clearAllFilters(initialFilters, loadDataFunction, filterPanelSelector = '#filterPanel') {
    // Clear search state
    clearSearchState();

    // Reset filter structure
    window.searchStateManager.columnFilters = { ...initialFilters };

    // Clear all input values
    $(`${filterPanelSelector} input`).val('');
    $(`${filterPanelSelector} select:not(.searchable-select)`).prop('selectedIndex', 0);

    // Clear Select2 dropdowns (generic approach)
    $(`${filterPanelSelector} .searchable-select`).each(function () {
        if ($(this).length) {
            $(this).val(null).trigger('change');
        }
    });

    // Reset to page 1
    resetToFirstPage();

    // Reload data
    loadDataFunction();
}

/**
 * Reset pagination to first page
 */
function resetToFirstPage() {
    $('#hfPagenumber').val(1);
    $('#pagenumber').text(1);
    $('#moveTo').val(1);
}

/**
 * Enhanced debounce function with better error handling
 * @param {Function} func - Function to debounce
 * @param {number} wait - Wait time in milliseconds
 * @returns {Function} - Debounced function
 */
function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            try {
                func.apply(this, args);
            } catch (error) {
                console.error('Error in debounced function:', error);
            }
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}

/**
 * Generic function to handle pagination-aware data loading
 * @param {Function} getAllDataFunction - Function to get all data
 * @param {Function} performSearchWithPaginationFunction - Function to perform search with pagination
 */
function loadDataWithSearchState(getAllDataFunction, performSearchWithPaginationFunction) {
    const pageNumber = parseInt($('#hfPagenumber').val()) || 1;
    const pageSize = parseInt($('.displayCount').val()) || 15;

    // Check if search is active and maintain search results
    if (isSearchActive() && getLastSearchCriteria()) {
        console.log('Maintaining search state for pagination');
        performSearchWithPaginationFunction(getLastSearchCriteria(), pageNumber, pageSize);
    } else {
        // Use regular GetAll only when no search is active
        getAllDataFunction(pageNumber, pageSize);
    }
}

/**
 * Build options HTML for select dropdowns
 * @param {Object} lookupData - Object with id->name mappings
 * @param {string} filterKey - Key in columnFilters to check for selected value
 * @param {string} defaultText - Default option text (e.g., "All Servers")
 * @returns {string} - HTML string for options
 */
function buildSelectOptionsHtml(lookupData, filterKey, defaultText) {
    let optionsHtml = `<option value="">${defaultText}</option>`;
    const columnFilters = getColumnFilters();

    if (typeof lookupData === 'object' && lookupData) {
        Object.entries(lookupData).forEach(([id, name]) => {
            const selected = columnFilters[filterKey] == id ? 'selected' : '';
            optionsHtml += `<option value="${id}" ${selected}>${name}</option>`;
        });
    }

    return optionsHtml;
}

/**
 * Generic setup for Select2 filter dropdowns
 * @param {Array} selectConfig - Array of objects with {selector, placeholder, filterKey} 
 */
function setupFilterSelect2Dropdowns(selectConfig) {
    selectConfig.forEach(config => {
        if ($(config.selector).length) {
            $(config.selector).select2({
                placeholder: config.placeholder,
                allowClear: true,
                width: '100%',
                theme: 'default'
            }).on('change', function () {
                const value = $(this).val();
                updateColumnFilter(config.filterKey, value);
                storeFocusedElement(config.filterKey, 0);
            });
        }
    });
}
/*SEARCH STATE MANAGEMENT ENDS*/

/*Notification Alert*/
function showNotification(message, type = 'info', options = {}) {
    $('.custom-notification').remove();

    const config = {
        success: { class: 'snackbar-success', icon: 'feather-check-circle' },
        error: { class: 'snackbar-error', icon: 'feather-x-circle' },
        info: { class: 'snackbar-info', icon: 'feather-info' },
        warning: { class: 'snackbar-warning', icon: 'feather-alert-triangle' }
    };
    const { class: typeClass, icon } = config[type] || config.info;
    const duration = options.duration || 4000;

    const notification = `
        <div class="custom-notification ${typeClass}">
            <i class="${icon} me-2"></i>
            <span>${message}</span>
            <button type="button" class="btn-close" aria-label="Close"></button>
        </div>
    `;
    $('body').append(notification);
    setTimeout(() => $('.custom-notification').addClass('show'), 10);
    setTimeout(() => $('.custom-notification').removeClass('show'), duration);
    setTimeout(() => $('.custom-notification').remove(), duration + 300);
    $('.custom-notification .btn-close').on('click', function () {
        $('.custom-notification').removeClass('show');
        setTimeout(() => $('.custom-notification').remove(), 300);
    });
}

