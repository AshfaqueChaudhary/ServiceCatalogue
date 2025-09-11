/**
 * Users Management JavaScript
 * Handles CRUD operations for user management with search functionality
 * Uses consistent patterns with other main pages and proper table design
 */

// Global variables
let userTypes = [];

document.addEventListener("DOMContentLoaded", () => {
    console.log('Users page initializing...');

    try {
        // Check if required utility functions are available
        if (typeof initializeSearchState === 'undefined') {
            console.error('Utility functions not loaded. Cannot initialize Users page.');
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error: Required JavaScript files are not loaded properly. Please refresh the page.</div>');
            return;
        }

        // Initialize search state with user-specific filters
        initializeSearchState({
            userName: '',
            employeeName: '',
            userType: '',
            tokenExpiryMinutes: '',
            useActiveDirectoryAuth: '',
            status: ''
        });

        // Initialize with utility functions
        setupPagination();
        setupPaginationHandlers(loadUserData);
        setupRealTimeValidation();
        setupFormHandlers();
        setupPasswordToggle(); // Add password toggle functionality

        // Load user types FIRST, then initialize Select2
        loadUserTypes();

        // Load data
        loadUserData();
        getUserCount();

        // Setup the search panel toggle using the new utility function
        setupSearchPanelToggle('#searchToggleBtn', '#filterPanel');

        // Reset modal on open - FIXED similar to Accounts page
        $('.btn-add').click(function () {
            try {
                $("#userForm")[0].reset();
                $("#addUserModal").removeData("userid");
                $("#addUserModal .modal-header-title h3").text("Add User");
                $("#btnSave span").text(" Save");
                clearValidationErrors();

                // FIXED: Reset dropdowns to empty values like regular HTML selects
                $('#userTypeId').val('');
                $('#IsValid').val('1'); // Default to Active

                openAddUserModal();
            } catch (error) {
                console.error('Error opening add user modal:', error);
                showNotification('Error opening form. Please try again.', 'error');
            }
        });

        // Form submit handlers - consistent with other main pages
        $("#userForm").submit(function (e) {
            e.preventDefault();
            if (!validateForm()) return false;
            saveUser();
        });

        // View button - consistent with other main pages
        $('#tabledisplaydata').on('click', '.viewBtn', function () {
            const id = $(this).data("id");
            editUser(id);
        });

        // Delete button - consistent with other main pages
        $('#tabledisplaydata').on('click', '.deleteBtn', function () {
            const id = $(this).data("id");
            const name = $(this).data("name");
            deleteUser(id, name);
        });

        console.log('Users page initialized successfully');

    } catch (error) {
        console.error('Error initializing Users page:', error);
        $('#tabledisplaydata').html('<div class="alert alert-danger">Error initializing page. Please refresh the browser.</div>');
    }
});

// Password toggle functionality - EXACTLY matching Accounts page  
function setupPasswordToggle() {
    try {
        // Remove any existing click handlers first to avoid duplicates
        $(document).off('click', '.toggle-password');

        // FIXED: Use the EXACT same approach as Accounts page
        $('.toggle-password').on('click', function (e) {
            e.preventDefault();
            e.stopPropagation();

            // Toggle the icon classes EXACTLY like Accounts page
            $(this).toggleClass("fa-eye fa-eye-slash");

            // Find the closest password input EXACTLY like Accounts page  
            var input = $(this).closest('.pass-group').find('.pass-input');

            // Toggle the input type between password and text EXACTLY like Accounts page
            if (input.attr("type") === "password") {
                input.attr("type", "text");
            } else {
                input.attr("type", "password");
            }

            return false;
        });
    } catch (error) {
        console.error('Error setting up password toggle:', error);
    }
}

function setupFormHandlers() {
    try {
        // Modal event handlers
        $('#addUserModal').off('show.bs.modal').on('show.bs.modal', function () {
            if ($('#userId').val() === '') {
                openAddUserModal();
            }
        });
    } catch (error) {
        console.error('Error setting up form handlers:', error);
    }
}

function setupSelect2() {
    try {
        // Setup filter dropdowns using utility function with FIXED select2 for searchable user types
        if (typeof setupFilterSelect2Dropdowns === 'function') {
            setupFilterSelect2Dropdowns([
                {
                    selector: '#filterUserTypeSelect',
                    placeholder: 'Search and Select User Type...',
                    filterKey: 'userType',
                    allowClear: true
                }
            ]);
        } else {
            console.warn('setupFilterSelect2Dropdowns function not available');
            // Fallback: Initialize basic select2 for user type filter
            $('#filterUserTypeSelect').select2({
                placeholder: 'Search and Select User Type...',
                allowClear: true,
                width: '100%'
            });
        }
    } catch (error) {
        console.error('Error setting up Select2:', error);
    }
}

function loadUserTypes() {
    $.get('/UserTypes/GetUserTypesForDropdown')
        .done(function (data) {
            try {
                userTypes = data;

                // FIXED: Populate modal select with proper options
                const select = $('#userTypeId');
                select.empty().append('<option value="">-- Select User Type --</option>');
                data.forEach(function (userType) {
                    select.append(`<option value="${userType.value}">${userType.text}</option>`);
                });

                // FIXED: Populate filter select with proper options 
                const filterSelect = $('#filterUserTypeSelect');
                filterSelect.empty().append('<option value="">All User Types</option>');
                data.forEach(function (userType) {
                    filterSelect.append(`<option value="${userType.value}">${userType.text}</option>`);
                });

                // Initialize Select2 for filter AFTER populating options
                setupSelect2();

                console.log('User types loaded successfully:', data.length, 'types');
            } catch (error) {
                console.error('Error processing user types:', error);
                showNotification('Error loading user types', 'error');
            }
        })
        .fail(function (xhr, status, error) {
            console.error('Failed to load user types:', error);
            showNotification('Failed to load user types', 'error');
        });
}

function getUserCount() {
    $.get('/Users/GetUserCount')
        .done(function (count) {
            $('.doc-badge span').text(count);
        })
        .fail(function (xhr, status, error) {
            console.error('Failed to get user count:', error);
        });
}

// Simplified loadUserData using utility function
function loadUserData() {
    try {
        // Use utility function for search-aware data loading
        if (typeof loadDataWithSearchState === 'function') {
            loadDataWithSearchState(getAllUsers, performSearchWithPagination);
        } else {
            console.error('loadDataWithSearchState function not available, falling back to direct load');
            getAllUsers(1, 15);
        }
    } catch (error) {
        console.error('Error in loadUserData:', error);
        getAllUsers(1, 15); // Fallback
    }
}

function getAllUsers(pageNumber, pageSize) {
    $.ajax({
        url: '/Users/GetAllUsers',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            try {
                // Reset search state when loading all data
                if (typeof clearSearchState === 'function') {
                    clearSearchState();
                }
                processUsersData(data, pageNumber, pageSize);
            } catch (error) {
                console.error('Error processing users data:', error);
                $('#tabledisplaydata').html('<div class="alert alert-danger">Error processing user data</div>');
            }
        },
        error: function (xhr) {
            console.error('Failed to load users:', xhr);
            showNotification('Failed to load users', 'error');
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading users from server</div>');
        }
    });
}

function processUsersData(data, pageNumber, pageSize) {
    try {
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
        const paginatedUsers = data.slice(startIndex, startIndex + pageSize);

        renderUsersTable(paginatedUsers);

        // Update pagination buttons with error handling
        if (typeof updatePaginationButtons === 'function') {
            updatePaginationButtons();
        } else {
            console.warn('updatePaginationButtons function is not available');
        }
    } catch (error) {
        console.error('Error rendering users:', error);
        $('#tabledisplaydata').html('<div class="alert alert-danger">Error rendering users. Please check the console for details.</div>');
    }
}

function renderUsersTable(data) {
    try {
        const container = document.getElementById("tabledisplaydata");
        if (!container) {
            console.error('Table container not found');
            return;
        }

        // Check if required utility functions are available
        if (typeof getStartingSerialNumber === 'undefined') {
            console.error('getStartingSerialNumber function is not available');
            container.innerHTML = '<div class="alert alert-danger">Error: Missing utility functions. Please ensure utility.js is loaded.</div>';
            return;
        }

        const startingSerialNumber = getStartingSerialNumber();

        // Build filter options using utility function
        const columnFilters = typeof getColumnFilters === 'function' ? getColumnFilters() : {};

        // FIXED: Apply consistent datatable design using style.css lines 8014-8205 with usersTable class
        let html = `
        <!-- Responsive Filter Panel - shown/hidden based on toggle -->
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
                            <label class="form-label small fw-bold text-muted mb-2">Username</label>
                            <input type="text" class="form-control form-control-sm" 
                                   placeholder="Filter Username" 
                                   data-column="userName"
                                   value="${columnFilters.userName || ''}">
                        </div>
                        <div class="col-lg-2 col-md-3 col-sm-6">
                            <label class="form-label small fw-bold text-muted mb-2">Employee Name</label>
                            <input type="text" class="form-control form-control-sm" 
                                   placeholder="Filter Employee Name" 
                                   data-column="employeeName"
                                   value="${columnFilters.employeeName || ''}">
                        </div>
                        <div class="col-lg-2 col-md-3 col-sm-6">
                            <label class="form-label small fw-bold text-muted mb-2">User Type</label>
                            <select class="form-control searchable-select" id="filterUserTypeSelect" data-column="userType">
                                <option value="">All User Types</option>
                            </select>
                        </div>
                        <div class="col-lg-2 col-md-3 col-sm-6">
                            <label class="form-label small fw-bold text-muted mb-2">Token Expiry (Minutes)</label>
                            <input type="number" class="form-control form-control-sm" 
                                   placeholder="Filter Token Expiry" 
                                   data-column="tokenExpiryMinutes"
                                   value="${columnFilters.tokenExpiryMinutes || ''}">
                        </div>
                        <div class="col-lg-2 col-md-3 col-sm-6">
                            <label class="form-label small fw-bold text-muted mb-2">AD Authentication</label>
                            <select class="form-select form-select-sm" data-column="useActiveDirectoryAuth">
                                <option value="">All</option>
                                <option value="true" ${columnFilters.useActiveDirectoryAuth === 'true' ? 'selected' : ''}>Yes</option>
                                <option value="false" ${columnFilters.useActiveDirectoryAuth === 'false' ? 'selected' : ''}>No</option>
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
                    </div>
                </div>
            </div>
        </div>

        <!-- Data Table with consistent styling - ADDED usersTable class for CSS targeting -->
        <div class="table-responsive">
            <table id="usersTable" class="table card-table table-vcenter text-nowrap table-striped">
                <thead class="thead-light">
                    <tr>
                        <th class="text-center hidden-column">ID</th>
                        <th class="text-center">S.No</th>
                        <th class="text-center">Username</th>
                        <th class="text-center">Employee Name</th>
                        <th class="text-center">User Type</th>
                        <th class="text-center">AD Auth</th>
                        <th class="text-center">Token Expiry (min)</th>
                        <th class="text-center">Status</th>
                        <th class="text-end">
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

                    // Use proper property names from API
                    const adAuth = item.useActiveDirectoryAuth ?
                        '<span class="badge badge-success">Yes</span>' :
                        '<span class="badge badge-secondary">No</span>';
                    const status = typeof getActiveText === 'function' ?
                        getActiveText(item.valid) :
                        (item.valid ? '<span class="badge badge-success">Active</span>' : '<span class="badge badge-secondary">Inactive</span>');

                    // Check different possible property names for ID
                    const userId = item.userID || item.id || item.Id || item.UserID;

                    html += `
                    <tr>
                        <td class="text-center hidden-column">${item.userID}</td>
                        <td class="text-center">${serialNumber}</td>
                        <td class="text-center" title="${item.userName || ''}">${item.userName || ''}</td>
                        <td class="text-center" title="${item.employeeName || ''}">${item.employeeName || ''}</td>
                        <td class="text-center" title="${item.userTypeName || ''}">${item.userTypeName || ''}</td>
                        <td class="text-center">${adAuth}</td>
                        <td class="text-center">${item.tokenExpiryMinutes || 60}</td>
                        <td class="text-center">${status}</td>
                        <td class="text-end">
                            <a href="#" data-id="${userId}" class="btn btn-sm btn-primary me-1 viewBtn">
                                <i class="fa fa-eye"></i> View
                            </a>
                            <a href="#" data-id="${userId}" data-name="${item.userName || ''}" class="btn btn-sm btn-danger deleteBtn">
                                <i class="fa fa-trash"></i> Delete
                            </a>
                        </td>
                    </tr>`;
                } catch (error) {
                    console.error('Error rendering user item:', error, 'Item:', item);
                    // Continue with next item instead of breaking the entire render
                }
            });
        }

        html += `</tbody></table></div>`;
        container.innerHTML = html;

        // FIXED: Populate filter dropdown with user types after table is rendered
        populateUserTypeFilter();

        // Setup using utility functions with error handling
        try {
            if (typeof setupColumnFilters === 'function') {
                setupColumnFilters('#filterPanel');
            }

            if (typeof setupSearchButton === 'function') {
                setupSearchButton('#searchBtn', performSearch, getSearchCriteria);
            }

            // Setup Clear All button using event delegation
            $('#clearFiltersBtn').off('click').on('click', function () {
                try {
                    const initialFilters = {
                        userName: '',
                        employeeName: '',
                        userType: '',
                        tokenExpiryMinutes: '',
                        useActiveDirectoryAuth: '',
                        status: ''
                    };

                    // Call the utility function
                    if (typeof clearAllFilters === 'function') {
                        clearAllFilters(initialFilters, loadUserData, '#filterPanel');
                    } else {
                        console.warn('clearAllFilters function not available');
                        loadUserData(); // Fallback
                    }
                } catch (error) {
                    console.error('Error clearing filters:', error);
                }
            });

            if ($('#filterPanel').length > 0 && typeof restoreFocusedElement === 'function') {
                restoreFocusedElement('#filterPanel');
            }

            // Setup Excel download handler with error handling
            if (typeof setupAdvancedExcelDownloadHandler === 'function') {
                setupAdvancedExcelDownloadHandler(prepareDataForExport, { tableName: 'Users' });
            }
        } catch (error) {
            console.error('Error setting up table handlers:', error);
        }
    } catch (error) {
        console.error('Error in renderUsersTable:', error);
        $('#tabledisplaydata').html('<div class="alert alert-danger">Error rendering user table. Please refresh the page.</div>');
    }
}

// FIXED: Populate user type filter dropdown after table is rendered
function populateUserTypeFilter() {
    try {
        if (userTypes && userTypes.length > 0) {
            const filterSelect = $('#filterUserTypeSelect');
            const currentValue = filterSelect.val(); // Preserve current selection

            filterSelect.empty().append('<option value="">All User Types</option>');
            userTypes.forEach(function (userType) {
                filterSelect.append(`<option value="${userType.value}">${userType.text}</option>`);
            });

            // Restore previous selection if any
            if (currentValue) {
                filterSelect.val(currentValue);
            }

            // Re-initialize Select2 for the filter dropdown
            setupSelect2();
        }
    } catch (error) {
        console.error('Error populating user type filter:', error);
    }
}

// Get current search criteria
function getSearchCriteria() {
    try {
        return {
            userName: $('#filterPanel input[data-column="userName"]').val(),
            employeeName: $('#filterPanel input[data-column="employeeName"]').val(),
            userType: $('#filterUserTypeSelect').val(),
            tokenExpiryMinutes: $('#filterPanel input[data-column="tokenExpiryMinutes"]').val(),
            useActiveDirectoryAuth: $('#filterPanel select[data-column="useActiveDirectoryAuth"]').val(),
            status: $('#filterPanel select[data-column="status"]').val()
        };
    } catch (error) {
        console.error('Error getting search criteria:', error);
        return {};
    }
}

function performSearch(criteria) {
    try {
        // Disable search button during request
        $('#searchBtn').prop('disabled', true);
        $('#searchBtn').html('<i class="fas fa-spinner fa-spin me-1"></i>Searching...');

        // Build search parameters
        const searchParams = new URLSearchParams();

        if (criteria.userName) searchParams.append('userName', criteria.userName);
        if (criteria.employeeName) searchParams.append('employeeName', criteria.employeeName);
        if (criteria.userType) searchParams.append('typeID', criteria.userType);
        if (criteria.tokenExpiryMinutes) searchParams.append('tokenExpiryMinutes', criteria.tokenExpiryMinutes);
        if (criteria.useActiveDirectoryAuth) {
            const useAD = criteria.useActiveDirectoryAuth === 'true';
            searchParams.append('useActiveDirectoryAuth', useAD);
        }
        if (criteria.status) {
            const isActive = criteria.status === 'active';
            searchParams.append('valid', isActive);
        }

        $.ajax({
            url: `/Users/SearchUsers?${searchParams.toString()}`,
            type: 'GET',
            dataType: 'json',
            success: function (response) {
                // Re-enable button
                $('#searchBtn').prop('disabled', false);
                $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

                if (response.success !== false && Array.isArray(response)) {
                    // Set search state as active using utility function
                    if (typeof setSearchActive === 'function') {
                        setSearchActive(criteria);
                    }
                    processUsersData(response, 1, parseInt($('.displayCount').val()) || 15);
                } else if (response.success !== undefined && !response.success) {
                    console.error('Search failed:', response.message);
                    if (typeof showInfoDialog === 'function') {
                        showInfoDialog('Search Failed', response.message || 'Search failed', 'error');
                    }
                } else if (response.data && Array.isArray(response.data)) {
                    if (typeof setSearchActive === 'function') {
                        setSearchActive(criteria);
                    }
                    processUsersData(response.data, 1, parseInt($('.displayCount').val()) || 15);
                } else {
                    if (typeof setSearchActive === 'function') {
                        setSearchActive(criteria);
                    }
                    processUsersData(response, 1, parseInt($('.displayCount').val()) || 15);
                }
            },
            error: function (error) {
                // Re-enable button
                $('#searchBtn').prop('disabled', false);
                $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

                console.error('Error searching users:', error);
                if (typeof showInfoDialog === 'function') {
                    showInfoDialog('Error', 'An error occurred while searching users', 'error');
                }
            }
        });
    } catch (error) {
        console.error('Error in performSearch:', error);
    }
}

// Function to handle search with pagination (maintains search results)
function performSearchWithPagination(criteria, pageNumber, pageSize) {
    try {
        const searchParams = new URLSearchParams();

        if (criteria.userName) searchParams.append('userName', criteria.userName);
        if (criteria.employeeName) searchParams.append('employeeName', criteria.employeeName);
        if (criteria.userType) searchParams.append('typeID', criteria.userType);
        if (criteria.tokenExpiryMinutes) searchParams.append('tokenExpiryMinutes', criteria.tokenExpiryMinutes);
        if (criteria.useActiveDirectoryAuth) {
            const useAD = criteria.useActiveDirectoryAuth === 'true';
            searchParams.append('useActiveDirectoryAuth', useAD);
        }
        if (criteria.status) {
            const isActive = criteria.status === 'active';
            searchParams.append('valid', isActive);
        }

        $.ajax({
            url: `/Users/SearchUsers?${searchParams.toString()}`,
            type: 'GET',
            dataType: 'json',
            success: function (response) {
                let responseData = response;
                if (response.success !== false && Array.isArray(response)) {
                    responseData = response;
                } else if (response.data && Array.isArray(response.data)) {
                    responseData = response.data;
                }

                processUsersData(responseData, pageNumber, pageSize);
            },
            error: function (error) {
                console.error('Error searching users during pagination:', error);
                if (typeof showInfoDialog === 'function') {
                    showInfoDialog('Error', 'An error occurred while searching users', 'error');
                }
            }
        });
    } catch (error) {
        console.error('Error in performSearchWithPagination:', error);
    }
}

function prepareDataForExport(data) {
    try {
        const startingSerialNumber = typeof getStartingSerialNumber === 'function' ? getStartingSerialNumber() : 1;
        return data.map((item, index) => ({
            'S.No': startingSerialNumber + index,
            'Username': item.userName || '',
            'Employee Name': item.employeeName || '',
            'User Type': item.userTypeName || '',
            'AD Authentication': item.useActiveDirectoryAuth ? 'Yes' : 'No',
            'Token Expiry (Minutes)': item.tokenExpiryMinutes || 60,
            'Status': item.valid ? 'Active' : 'Inactive'
        }));
    } catch (error) {
        console.error('Error preparing data for export:', error);
        return [];
    }
}

function openAddUserModal() {
    try {
        $('.modal-header-title h3').text('Add User');
        $('#userForm')[0].reset();
        $('#userId').val('');
        $('#txtPassword').prop('required', true);
        $('#chkUseActiveDirectoryAuth').prop('checked', false);

        // FIXED: Set default values for regular HTML selects (not Select2)
        $('#IsValid').val('1'); // Default to Active
        $('#txtTokenExpiryMinutes').val('60');

        // FIXED: Clear user type selection for regular HTML select
        $('#userTypeId').val('');
    } catch (error) {
        console.error('Error opening add user modal:', error);
    }
}

// FIXED: Complete rewrite of editUser to work with regular HTML selects (not Select2)
function editUser(id) {
    $.ajax({
        url: `/Users/GetUserById/${id}`,
        type: 'GET',
        success: function (data) {
            try {
                console.log('Raw user data received:', data);

                // FIXED: Clear validation errors first using utility.js function
                if (typeof clearValidationErrors === 'function') {
                    clearValidationErrors();
                }

                // FIXED: Set modal title and button text FIRST (like Accounts page)
                $('#addUserModal .modal-header-title h3').text('Edit User');
                $('#btnSave span').text(' Update');

                // FIXED: Populate form fields EXACTLY like Accounts page - INCLUDING PASSWORD
                $('#txtUserName').val(data.userName || '');
                $('#txtEmployeeName').val(data.employeeName || '');
                $('#txtPassword').val(data.password || ''); // FIXED: Bind password like Accounts page
                $('#txtTokenExpiryMinutes').val(data.tokenExpiryMinutes || 60);
                $('#chkUseActiveDirectoryAuth').prop('checked', !!data.useActiveDirectoryAuth);

                // FIXED: Handle UserType dropdown as regular HTML select (not Select2)
                const userTypeId = data.typeID || data.userTypeId || data.TypeID;
                console.log('Setting userTypeId:', userTypeId);

                if (userTypeId) {
                    // Check if option exists, if not add it (like Accounts page)
                    if ($('#userTypeId option[value="' + userTypeId + '"]').length === 0) {
                        const userTypeName = data.userTypeName || data.typeName || 'Unknown User Type';
                        $('#userTypeId').append(`<option value="${userTypeId}">${userTypeName}</option>`);
                        console.log('Added missing user type option:', userTypeName);
                    }
                    // Set value for regular HTML select (not Select2)
                    $('#userTypeId').val(userTypeId);
                } else {
                    // Clear selection for regular HTML select
                    $('#userTypeId').val('');
                }

                // FIXED: Handle IsValid dropdown as regular HTML select (not Select2)
                const isValid = data.valid !== undefined ? data.valid :
                    data.isValid !== undefined ? data.isValid :
                        data.Valid !== undefined ? data.Valid : true;

                console.log('Setting IsValid status:', isValid);
                // Set value for regular HTML select (not Select2)
                $('#IsValid').val(isValid ? '1' : '0');

                // FIXED: Set password as not required for edit mode (like Accounts page)
                $('#txtPassword').prop('required', false);

                // FIXED: Store user ID in modal data exactly like Accounts page
                const userId = data.userID || data.id || data.Id || data.UserID;
                $('#addUserModal').data('userid', userId);
                $('#userId').val(userId);

                // FIXED: Show modal exactly like Accounts page
                $('#addUserModal').modal('show');

            } catch (error) {
                if (typeof showNotification === 'function') {
                    showNotification('Error loading user data', 'error');
                } else {
                    alert('Error loading user data');
                }
            }
        },
        error: function (xhr, status, error) {
            console.error('Failed to load user data:', xhr);

            // Handle different types of errors like Accounts page
            let errorMessage = 'Failed to load user data';
            if (xhr.responseJSON && xhr.responseJSON.message) {
                errorMessage = xhr.responseJSON.message;
            } else if (xhr.statusText) {
                errorMessage = `Failed to load user data: ${xhr.statusText}`;
            }

            if (typeof showNotification === 'function') {
                showNotification(errorMessage, 'error');
            } else {
                alert(errorMessage);
            }
        }
    });
}

function saveUser() {
    try {
        const userId = $("#addUserModal").data("userid") || $('#userId').val() || 0;
        const formData = {
            userID: userId,
            userName: $('#txtUserName').val(),
            password: $('#txtPassword').val(),
            employeeName: $('#txtEmployeeName').val(),
            typeID: parseInt($('#userTypeId').val()),
            tokenExpiryMinutes: parseInt($('#txtTokenExpiryMinutes').val()),
            useActiveDirectoryAuth: $('#chkUseActiveDirectoryAuth').prop('checked'),
            valid: $('#IsValid').val() === '1'
        };

        const isEdit = formData.userID > 0;
        const url = isEdit ? '/Users/UpdateUser' : '/Users/CreateUser';
        const method = isEdit ? 'PUT' : 'POST';

        $.ajax({
            url: url,
            type: method,
            contentType: 'application/json',
            data: JSON.stringify(formData),
            success: function (response) {
                if (response.isSuccess !== undefined) {
                    if (response.isSuccess) {
                        showNotification(response.message, 'success');
                        $('#addUserModal').modal('hide');
                        loadUserData();
                        getUserCount();
                    } else {
                        showNotification(response.message, 'error');
                    }
                } else if (response.userID || response.userName) {
                    showNotification('User saved successfully.', 'success');
                    $('#addUserModal').modal('hide');
                    loadUserData();
                    getUserCount();
                } else {
                    showNotification('Unknown response from server.', 'error');
                }
            },
            error: function (xhr) {
                const response = xhr.responseJSON;
                showNotification(response?.message || 'Failed to save user', 'error');
            }
        });
    } catch (error) {
        console.error('Error saving user:', error);
        showNotification('Error saving user data', 'error');
    }
}

function deleteUser(id, userName) {
    try {
        if (typeof showConfirmDialog === 'function') {
            showConfirmDialog(userName, function () {
                $.ajax({
                    url: `/Users/DeleteUser/${id}`,
                    type: 'DELETE',
                    success: function (response) {
                        if (response.isSuccess) {
                            showNotification(response.message, 'success');
                            loadUserData();
                            getUserCount();
                        } else {
                            showNotification(response.message, 'error');
                        }
                    },
                    error: function (xhr) {
                        const response = xhr.responseJSON;
                        showNotification(response?.message || 'Failed to delete user', 'error');
                    }
                });
            }, 'delete');
        } else {
            console.warn('showConfirmDialog function not available');
            if (confirm(`Are you sure you want to delete user "${userName}"?`)) {
                $.ajax({
                    url: `/Users/DeleteUser/${id}`,
                    type: 'DELETE',
                    success: function (response) {
                        if (response.isSuccess) {
                            showNotification(response.message, 'success');
                            loadUserData();
                            getUserCount();
                        } else {
                            showNotification(response.message, 'error');
                        }
                    },
                    error: function (xhr) {
                        const response = xhr.responseJSON;
                        showNotification(response?.message || 'Failed to delete user', 'error');
                    }
                });
            }
        }
    } catch (error) {
        console.error('Error deleting user:', error);
        showNotification('Error deleting user', 'error');
    }
}

// FIXED: Validation similar to Accounts page pattern
function validateForm() {
    try {
        if (typeof clearValidationErrors === 'function') {
            clearValidationErrors();
        }

        let isValid = true;
        const requiredFields = [
            { field: "#txtUserName", message: "Username is required" },
            { field: "#txtEmployeeName", message: "Employee Name is required" },
            { field: "#userTypeId", message: "User Type is required" },
            { field: "#txtTokenExpiryMinutes", message: "Token Expiry is required" },
            { field: "#IsValid", message: "Status is required" }
        ];

        // FIXED: Password is only required for new users - check using modal data like Accounts page
        const userId = $("#addUserModal").data("userid") || $('#userId').val();
        if (!userId || userId === '0') {
            requiredFields.push({ field: "#txtPassword", message: "Password is required" });
        }

        requiredFields.forEach(item => {
            const $field = $(item.field);
            let value = $field.val();

            // FIXED: Check for empty values more comprehensively like Accounts page
            const isEmpty = !value || value.trim() === "" || value === "-1";

            if (isEmpty) {
                if ($field.hasClass('select2-hidden-accessible')) {
                    $field.parent().append(`<small class="text-danger error-text">${item.message}</small>`);
                } else {
                    $field.after(`<small class="text-danger error-text">${item.message}</small>`);
                }
                isValid = false;
            }
        });

        // Validate token expiry range
        const tokenExpiry = parseInt($('#txtTokenExpiryMinutes').val());
        if (tokenExpiry && (tokenExpiry < 2 || tokenExpiry > 1440)) {
            const $field = $('#txtTokenExpiryMinutes');
            if (!$field.next('.error-text').length) {
                $field.after('<small class="text-danger error-text">Token expiry must be between 15 minutes and 24 hours (1440 minutes)</small>');
            }
            isValid = false;
        }

        return isValid;
    } catch (error) {
        console.error('Error validating form:', error);
        return false;
    }
}

// Fallback notification function if showNotification is not available
//function showNotification(message, type = 'info') {
//    try {
//        if (typeof SessionManager !== 'undefined' && SessionManager.showNotification) {
//            SessionManager.showNotification(message, type);
//        } else {
//            console.log(`${type.toUpperCase()}: ${message}`);
//            alert(message); // Fallback to alert
//        }
//    } catch (error) {
//        console.error('Error showing notification:', error);
//        console.log(`${type.toUpperCase()}: ${message}`);
//    }
//}