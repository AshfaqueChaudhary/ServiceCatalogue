/**
 * Pages Management JavaScript
 * Handles CRUD operations for page management with search functionality
 * Uses consistent patterns with other main pages and proper table design
 */

// Global variables
let currentPageId = null;

document.addEventListener("DOMContentLoaded", () => {
    console.log('Pages management page initializing...');

    try {
        // Check if required utility functions are available
        if (typeof initializeSearchState === 'undefined') {
            console.error('Utility functions not loaded. Cannot initialize Pages page.');
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error: Required JavaScript files are not loaded properly. Please refresh the page.</div>');
            return;
        }

        // Initialize search state with page-specific filters
        initializeSearchState({
            pageName: '',
            controller: '',
            action: '',
            parentPage: '',
            pageType: '',
            status: ''
        });

        // Initialize with utility functions
        setupPagination();
        setupPaginationHandlers(loadPageData);
        setupFormHandlers();
        loadParentPages();
        getPageCount();

        // Setup the search panel toggle using the new utility function
        setupSearchPanelToggle('#searchToggleBtn', '#filterPanel');

        // Load data
        loadPageData();

    } catch (error) {
        console.error('Error initializing Pages management:', error);
        showNotification('Error initializing page. Please try again.', 'error');
    }
});

// Main data loading function - uses utility pattern
function loadPageData() {
    // Use utility function for search-aware data loading
    loadDataWithSearchState(getAllPages, performSearchWithPagination);
}

// Get all pages (without search filters)
function getAllPages(pageNumber, pageSize) {
    $.ajax({
        url: '/Pages/GetAllPages',
        type: 'GET',
        success: function (data) {
            console.log('Raw page data received:', data);

            // Reset search state when loading all data
            clearSearchState();
            processPagesData(data || [], pageNumber, pageSize);
        },
        error: function (xhr) {
            console.error('Failed to load pages:', xhr);
            showNotification('Failed to load pages', 'error');
            processPagesData([], pageNumber, pageSize);
        }
    });
}

// Process pages data (handles both regular load and search results)
function processPagesData(data, pageNumber, pageSize) {
    // Validate data
    if (!data || !Array.isArray(data)) {
        console.warn('Invalid data received from server:', data);
        data = [];
    }

    // Store data globally
    window.all_Data = data;

    // Update total count
    $('#totalPagesCount').text(data.length);

    // Apply client-side pagination
    const totalPages = Math.ceil(data.length / pageSize) || 1;
    $('#totalPagenumber').text(totalPages);
    const startIndex = (pageNumber - 1) * pageSize;
    const paginatedPages = data.slice(startIndex, startIndex + pageSize);

    try {
        renderPagesTable(paginatedPages);
    } catch (error) {
        console.error('Error rendering pages:', error);
        $('#tabledisplaydata').html('<div class="alert alert-danger">Error rendering pages. Please check the console for details.</div>');
    }

    // Update pagination buttons
    if (typeof updatePaginationButtons === 'function') {
        updatePaginationButtons();
    } else {
        fallbackUpdatePaginationButtons();
    }
}

// Get search criteria from filter panel
function getSearchCriteria() {
    return {
        pageName: $('#filterPanel input[data-column="pageName"]').val(),
        pageController: $('#filterPanel input[data-column="controller"]').val(),
        pageAction: $('#filterPanel input[data-column="action"]').val(),
        parentPage: $('#filterPanel input[data-column="parentPage"]').val(),
        pageType: $('#filterPanel select[data-column="pageType"]').val(),
        status: $('#filterPanel select[data-column="status"]').val()
    };
}

// Perform search with filters
function performSearch(criteria) {
    // Disable search button during search
    $('#searchBtn').prop('disabled', true);
    $('#searchBtn').html('<i class="fa fa-spinner fa-spin me-1"></i>Searching...');

    // Build search parameters
    const searchParams = new URLSearchParams();

    //if (criteria.pageName) searchParams.append('pageName', criteria.pageName);
    //if (criteria.controller) searchParams.append('controller', criteria.controller);
    //if (criteria.action) searchParams.append('action', criteria.action);
    //if (criteria.parentPage) searchParams.append('parentPage', criteria.parentPage);
    //if (criteria.pageType) {
    //    const isMainMenu = criteria.pageType === 'main';
    //    searchParams.append('isMainMenu', isMainMenu);
    //}
    //if (criteria.status) {
    //    const isActive = criteria.status === 'active';
    //    searchParams.append('isActive', isActive);
    //}

    if (criteria.pageName && criteria.pageName.trim() !== '') searchParams.append('pageName', criteria.pageName.trim());
    if (criteria.pageController && criteria.pageController.trim() !== '') searchParams.append('pageController', criteria.pageController.trim());
    if (criteria.pageAction && criteria.pageAction.trim() !== '') searchParams.append('pageAction', criteria.pageAction.trim());
    if (criteria.parentPage && criteria.parentPage.trim() !== '') searchParams.append('parentPage', criteria.parentPage.trim());
    if (criteria.pageType && criteria.pageType.trim() !== '') {
        const isMainMenu = criteria.pageType === 'main';
        searchParams.append('isMainMenu', isMainMenu);
    }
    if (criteria.status && criteria.status.trim() !== '') {
        const isActive = criteria.status === 'active';
        searchParams.append('isActive', isActive);
    }

    $.ajax({
        url: `/Pages/SearchPages?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            // Re-enable button
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            if (response.success) {
                // Set search state as active using utility function
                setSearchActive(criteria);
                processPagesData(response.data, 1, parseInt($('.displayCount').val()) || 15);
            } else {
                console.error('Search failed:', response.message);
                showNotification(response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            // Re-enable button
            $('#searchBtn').prop('disabled', false);
            $('#searchBtn').html('<i class="fas fa-search me-1"></i>Search');

            console.error('Error searching pages:', error);
            showNotification('An error occurred while searching pages', 'error');
        }
    });
}

// Function to handle search with pagination (maintains search results)
function performSearchWithPagination(criteria, pageNumber, pageSize) {
    const searchParams = new URLSearchParams();

    if (criteria.pageName && criteria.pageName.trim() !== '') searchParams.append('pageName', criteria.pageName.trim());
    if (criteria.pageController && criteria.pageController.trim() !== '') searchParams.append('pageController', criteria.pageController.trim());
    if (criteria.pageAction && criteria.pageAction.trim() !== '') searchParams.append('pageAction', criteria.pageAction.trim());
    if (criteria.parentPage && criteria.parentPage.trim() !== '') searchParams.append('parentPage', criteria.parentPage.trim());
    if (criteria.pageType) {
        const isMainMenu = criteria.pageType === 'main';
        searchParams.append('isMainMenu', isMainMenu);
    }
    if (criteria.status) {
        const isActive = criteria.status === 'active';
        searchParams.append('isActive', isActive);
    }

    $.ajax({
        url: `/Pages/SearchPages?${searchParams.toString()}`,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.success) {
                processPagesData(response.data, pageNumber, pageSize);
            } else {
                console.error('Search pagination failed:', response.message);
                showNotification(response.message || 'Search failed', 'error');
            }
        },
        error: function (error) {
            console.error('Error searching pages during pagination:', error);
            showNotification('An error occurred while searching pages', 'error');
        }
    });
}

// Render pages table with search panel
function renderPagesTable(data) {
    const container = document.getElementById('tabledisplaydata');
    if (!container) return;

    // Check if required utility functions are available
    if (typeof getStartingSerialNumber === 'undefined') {
        console.error('getStartingSerialNumber function is not available');
        container.innerHTML = '<div class="alert alert-danger">Error: Missing utility functions. Please ensure utility.js is loaded.</div>';
        return;
    }

    const startingSerialNumber = getStartingSerialNumber();

    // Build filter options using utility function
    const columnFilters = getColumnFilters();

    // Responsive Filter Panel - shown/hidden based on toggle
    let html = `
    <!-- Responsive Filter Panel -->
    <div id="filterPanel" style="display: ${$('#searchToggleBtn i').hasClass('fa-search-minus') ? 'block' : 'none'};" class="mb-3">
        <div class="card border-0 shadow-sm">
            <div class="card-header bg-light border-0">
                <div class="d-flex justify-content-between align-items-center">
                    <h6 class="mb-0 text-primary">
                        <i class="fas fa-filter me-2"></i>Search Pages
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
                    <!-- Search Fields -->
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Page Name</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Page Name" 
                               data-column="pageName"
                               value="${columnFilters.pageName || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Controller</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Controller" 
                               data-column="controller"
                               value="${columnFilters.pageController || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Action</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Action" 
                               data-column="action"
                               value="${columnFilters.pageAction || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Parent Page</label>
                        <input type="text" class="form-control form-control-sm" 
                               placeholder="Filter Parent Page" 
                               data-column="parentPage"
                               value="${columnFilters.parentPage || ''}">
                    </div>
                    <div class="col-lg-2 col-md-3 col-sm-6">
                        <label class="form-label small fw-bold text-muted mb-2">Page Type</label>
                        <select class="form-select form-select-sm" data-column="pageType">
                            <option value="">All Types</option>
                            <option value="main" ${columnFilters.pageType === 'main' ? 'selected' : ''}>Main Menu</option>
                            <option value="settings" ${columnFilters.pageType === 'settings' ? 'selected' : ''}>Settings Menu</option>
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

    <!-- Data Table -->
    <div class="table-responsive">
        <table id="pagesTable" class="table card-table table-vcenter text-nowrap table-striped" style="width: 100%; table-layout: fixed;">
            <thead class="thead-light">
                <tr>
                    <th class="text-center" style="width: 5%;">S.No</th>
                    <th class="text-center" style="width: 10%;">Page Name</th>
                    <th class="text-center" style="width: 12%;">Controller/Action</th>
                    <th class="text-center" style="width: 10%;">Parent Page</th>
                    <th class="text-center" style="width: 5%;">Order</th>
                    <th class="text-center" style="width: 10%;">Type</th>
                    <th class="text-center" style="width: 8%;">Status</th>
                    <th class="text-center" style="width: 10%;">Child Pages</th>
                    <th class="text-center" style="width: 10%;">Created Date</th>
                    <th class="text-end" style="width: 20%;">
                        Actions
                        <a href="#" class="ms-5 text-info table-download-btn" title="Download Table Data">
                            <i class="fa fa-download"></i>
                        </a>
                    </th>
                </tr>
            </thead>
            <tbody>`;

    // Check if we have data to display
    if (!data || data.length === 0) {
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
                const icon = item.iconClass ? `<i class="${item.iconClass} me-2"></i>` : '';
                const parentPageName = item.parentPageName || '<span class="text-muted">Top Level</span>';
                const pageType = item.isMainMenu ? '<span class="badge badge-primary">Main Menu</span>' : '<span class="badge badge-secondary">Settings</span>';
                const status = item.isActive ? '<span class="badge badge-success">Active</span>' : '<span class="badge badge-danger">Inactive</span>';
                const childPages = item.childPagesCount > 0 ? `<span class="badge badge-info">${item.childPagesCount} children</span>` : '';
                const createdDate = new Date(item.createdDate).toLocaleDateString();

                // Debug log to verify data
                console.log(`Rendering page: ID=${item.id}, Name=${item.pageName}`);

                html += `
                <tr>
                    <td class="text-center">${serialNumber}</td>
                    <td class="text-center" title="${item.pageName || ''}">${icon}${item.pageName || ''}</td>
                    <td class="text-center" title="${item.controller || ''}/${item.action || ''}">${item.controller || ''}/${item.action || ''}</td>
                    <td class="text-center" title="${item.parentPageName || 'Top Level'}">${parentPageName}</td>
                    <td class="text-center">${item.displayOrder || ''}</td>
                    <td class="text-center">${pageType}</td>
                    <td class="text-center">${status}</td>
                    <td class="text-center">${childPages}</td>
                    <td class="text-center">${createdDate}</td>
                    <td class="text-end">
                        <button class="btn btn-sm btn-primary viewBtn me-1" onclick="editPage(${item.id})" title="View">
                            <i class="fa fa-eye"></i> View
                        </button>
                        <button class="btn btn-sm btn-info me-1" onclick="managePermissions(${item.id}, '${item.pageName}')" title="Manage Permissions">
                            <i class="fa fa-shield-alt"></i> Permissions
                        </button>
                        <button class="btn btn-sm btn-danger deleteBtn" onclick="deletePage(${item.id}, '${item.pageName}')" title="Delete">
                            <i class="fa fa-trash"></i> Delete
                        </button>
                    </td>
                </tr>`;
            } catch (error) {
                console.error('Error rendering page item:', error, 'Item:', item);
            }
        });
    }

    html += `</tbody></table></div>`;
    container.innerHTML = html;

    // Setup search functionality
    setupColumnFilters('#filterPanel');
    setupSearchButton('#searchBtn', performSearch, getSearchCriteria);

    // Setup Clear All button
    $('#clearFiltersBtn').off('click').on('click', function () {
        const initialFilters = {
            pageName: '',
            controller: '',
            action: '',
            parentPage: '',
            pageType: '',
            status: ''
        };
        clearAllFilters(initialFilters, loadPageData, '#filterPanel');
    });

    // Restore focused element
    if ($('#filterPanel').length > 0) {
        restoreFocusedElement('#filterPanel');
    }

    // Setup Excel download handler
    setupAdvancedExcelDownloadHandler(prepareDataForExport, { tableName: 'Pages' });
}

// Prepare data for export
function prepareDataForExport(data) {
    return data.map((item, index) => ({
        'Page Name': item.pageName || '',
        'Controller': item.controller || '',
        'Action': item.action || '',
        'Parent Page': item.parentPageName || 'Top Level',
        'Display Order': item.displayOrder || '',
        'Page Type': item.isMainMenu ? 'Main Menu' : 'Settings Menu',
        'Status': item.isActive ? 'Active' : 'Inactive',
        'Description': item.description || '',
        'Created Date': new Date(item.createdDate).toLocaleDateString()
    }));
}

// Fallback pagination setup if utility.js isn't loaded
function fallbackSetupPagination() {
    $('#hfPagenumber').val(1);
    $('#pagenumber').text(1);
    $('#moveTo').val(1);
    $('#totalPagenumber').text(1);

    // Setup pagination handlers
    $('.displayCount').on('change', function () {
        $('#hfPagenumber').val(1);
        $('#pagenumber').text(1);
        $('#moveTo').val(1);
        loadPageData();
    });

    $('#btnNext').on('click', function () {
        const totalPages = Number($('#totalPagenumber').text());
        let currentPage = Number($('#hfPagenumber').val());
        if (currentPage < totalPages) {
            currentPage++;
            $('#hfPagenumber').val(currentPage);
            $('#pagenumber').text(currentPage);
            $('#moveTo').val(currentPage);
            loadPageData();
        }
    });

    $('#btnPrevious').on('click', function () {
        let currentPage = Number($('#hfPagenumber').val());
        if (currentPage > 1) {
            currentPage--;
            $('#hfPagenumber').val(currentPage);
            $('#pagenumber').text(currentPage);
            $('#moveTo').val(currentPage);
            loadPageData();
        }
    });
}

// Fallback function for getStartingSerialNumber
function fallbackGetStartingSerialNumber() {
    const pageNumber = parseInt($('#hfPagenumber').val(), 10) || 1;
    const pageSize = parseInt($('.displayCount option:selected').val(), 10) || 15;
    return (pageNumber - 1) * pageSize + 1;
}

// Fallback function for updatePaginationButtons
function fallbackUpdatePaginationButtons() {
    const currentPage = Number($('#pagenumber').text());
    const totalPages = Number($('#totalPagenumber').text());

    $('#btnPrevious').prop('disabled', currentPage <= 1);
    $('#btnNext').prop('disabled', currentPage >= totalPages);
    $('#btnMoveTo').prop('disabled', totalPages === 0);
}

function setupFormHandlers() {
    $('#pageForm').on('submit', function (e) {
        e.preventDefault();
        savePage();
    });

    // Modal event handlers
    $('#addPageModal').on('show.bs.modal', function () {
        if ($('#pageId').val() === '') {
            openAddPageModal();
        }
    });
}

function getPageCount() {
    $.get('/Pages/GetPageCount')
        .done(function (count) {
            $('#totalPagesCount').text(count);
        })
        .fail(function () {
            console.error('Failed to get page count');
        });
}

function loadParentPages() {
    $.get('/Pages/GetPagesForDropdown')
        .done(function (data) {
            const select = $('#parentPageId');
            select.empty().append('<option value="">-- No Parent (Top Level) --</option>');

            data.forEach(function (page) {
                const indent = '&nbsp;'.repeat(page.level * 4);
                select.append(`<option value="${page.value}">${indent}${page.text}</option>`);
            });
        })
        .fail(function () {
            showNotification('Failed to load parent pages', 'error');
        });
}

function openAddPageModal() {
    $('#addPageModal .modal-header-title h3').text('Add Page');
    $('#pageForm')[0].reset();
    $('#pageId').val('');
    $('#isMainMenu').val('true');
    $('#isActive').val('true');
    $('#displayOrder').val('1');
}

function editPage(id) {
    $.get(`/Pages/GetPageById/${id}`)
        .done(function (data) {
            $('#addPageModal .modal-header-title h3').text('Edit Page');
            $('#pageId').val(data.id);
            $('#pageName').val(data.pageName);
            $('#controller').val(data.controller);
            $('#action').val(data.action);
            $('#description').val(data.description);
            $('#iconClass').val(data.iconClass);
            $('#parentPageId').val(data.parentPageId || '');
            $('#displayOrder').val(data.displayOrder);
            $('#isMainMenu').val(data.isMainMenu.toString());
            $('#isActive').val(data.isActive.toString());
            $('#addPageModal').modal('show');
        })
        .fail(function () {
            showNotification('Failed to load page data', 'error');
        });
}

function savePage() {
    const formData = {
        id: $('#pageId').val() || 0,
        pageName: $('#pageName').val(),
        controller: $('#controller').val(),
        action: $('#action').val(),
        description: $('#description').val(),
        iconClass: $('#iconClass').val(),
        parentPageId: $('#parentPageId').val() || null,
        displayOrder: parseInt($('#displayOrder').val()),
        isMainMenu: $('#isMainMenu').val() === 'true',
        isActive: $('#isActive').val() === 'true'
    };
    const isEdit = formData.id > 0;
    const url = isEdit ? '/Pages/UpdatePage' : '/Pages/CreatePage';
    const method = isEdit ? 'PUT' : 'POST';
    $.ajax({
        url: url,
        type: method,
        contentType: 'application/json',
        data: JSON.stringify(formData),
        success: function (response) {
            // Accept both {isSuccess, message} and object responses
            if (response.isSuccess !== undefined) {
                if (response.isSuccess) {
                    showNotification(response.message, 'success');
                    $('#addPageModal').modal('hide');
                    loadPageData();
                    loadParentPages();
                    getPageCount();
                } else {
                    showNotification(response.message, 'error');
                }
            } else if (response.id || response.pageName) {
                showNotification('Page saved successfully.', 'success');
                $('#addPageModal').modal('hide');
                loadPageData();
                loadParentPages();
                getPageCount();
            } else {
                showNotification('Unknown response from server.', 'error');
            }
        },
        error: function (xhr) {
            const response = xhr.responseJSON;
            showNotification(response?.message || 'Failed to save page', 'error');
        }
    });
}

function deletePage(id, pageName) {
    // Use utility function if available, otherwise use basic confirm
    if (typeof showConfirmDialog === 'function') {
        showConfirmDialog(pageName, function () {
            performDeletePage(id);
        }, 'delete');
    } else {
        if (confirm(`Are you sure you want to delete "${pageName}"?`)) {
            performDeletePage(id);
        }
    }
}

function performDeletePage(id) {
    $.ajax({
        url: `/Pages/DeletePage/${id}`,
        type: 'DELETE',
        success: function (response) {
            if (response.isSuccess) {
                showNotification(response.message, 'success');
                loadPageData();
                loadParentPages();
                getPageCount();
            } else {
                showNotification(response.message, 'error');
            }
        },
        error: function (xhr) {
            const response = xhr.responseJSON;
            showNotification(response?.message || 'Failed to delete page', 'error');
        }
    });
}

function managePermissions(pageId, pageName) {
    console.log('managePermissions called with:', { pageId, pageName, type: typeof pageId });

    // Ensure pageId is properly set as a number
    currentPageId = parseInt(pageId);

    console.log('currentPageId set to:', currentPageId);

    $('#permissionPageName').text(pageName);
    $('#pagePermissionsModal').modal('show');
    loadPagePermissions(currentPageId);
}

function loadPagePermissions(pageId) {
    // Show loading indicator
    $('#permissionsTableBody').html('<tr><td colspan="6" class="text-center"><i class="fa fa-spinner fa-spin"></i> Loading permissions...</td></tr>');

    console.log('loadPagePermissions called with pageId:', pageId, 'type:', typeof pageId);

    // Ensure pageId is a valid number
    if (!pageId || isNaN(pageId) || pageId <= 0) {
        console.error('Invalid pageId:', pageId);
        $('#permissionsTableBody').html(`
            <tr>
                <td colspan="6" class="text-center text-danger py-4">
                    <i class="fa fa-exclamation-triangle me-2"></i>
                    Invalid page ID: ${pageId}. Please try again.
                </td>
            </tr>
        `);
        return;
    }

    console.log('Loading permissions for page ID:', pageId);

    // Get all user types and their current permissions for this page
    // Using query parameter format like /Pages/GetPagePermissions?pageId=26
    Promise.all([
        $.get('/UserTypes/GetAllUserTypes'),
        $.get(`/Pages/GetPagePermissions?pageId=${pageId}`)
    ]).then(([userTypes, pagePermissions]) => {
        console.log('User types loaded:', userTypes);
        console.log('Page permissions loaded:', pagePermissions);
        console.log('API call made to: /Pages/GetPagePermissions?pageId=' + pageId);

        // Validate data before rendering
        if (!Array.isArray(userTypes)) {
            console.warn('UserTypes is not an array:', userTypes);
        }
        if (!Array.isArray(pagePermissions)) {
            console.warn('PagePermissions is not an array:', pagePermissions);
        }

        // Enhanced data validation
        console.log('Data validation:');
        console.log('  - User types count:', userTypes?.length || 0);
        console.log('  - Page permissions count:', pagePermissions?.length || 0);

        renderPagePermissionsUI(userTypes, pagePermissions);
    }).catch((error) => {
        console.error('Error loading page permissions:', error);
        console.error('Failed API calls for page ID:', pageId);
        console.error('URL called: /Pages/GetPagePermissions?pageId=' + pageId);
        $('#permissionsTableBody').html(`
            <tr>
                <td colspan="6" class="text-center text-danger py-4">
                    <i class="fa fa-exclamation-triangle me-2"></i>
                    Failed to load permissions. Please try again.
                    <br><small class="text-muted mt-2">Error: ${error.message || 'Unknown error'}</small>
                    <br><small class="text-muted">Page ID: ${pageId}</small>
                </td>
            </tr>
        `);
    });
}

//function renderPagePermissionsUI(userTypes, pagePermissions) {
//    console.log('Rendering permissions UI with data:', { userTypes, pagePermissions });

//    let html = '';

//    if (!userTypes || userTypes.length === 0) {
//        html = `
//            <tr>
//                <td colspan="6" class="text-center text-muted py-4">
//                    <i class="feather-alert-triangle me-2"></i>
//                    No user types found. Please create user types first.
//                </td>
//            </tr>
//        `;
//        $('#permissionsTableBody').html(html);
//        return;
//    }

//    userTypes.forEach(function (userType) {
//        // Find existing permissions for this user type
//        const existingPermission = pagePermissions.find(p => p.userTypeId === userType.id) || {
//            canView: false,
//            canCreate: false,
//            canEdit: false,
//            canDelete: false
//        };

//        console.log(`Processing ${userType.typeName} (ID: ${userType.id}):`, existingPermission);

//        // Enhanced validation for toggle states
//        const checkedView = existingPermission.canView ? 'checked' : '';
//        const checkedCreate = existingPermission.canCreate ? 'checked' : '';
//        const checkedEdit = existingPermission.canEdit ? 'checked' : '';
//        const checkedDelete = existingPermission.canDelete ? 'checked' : '';

//        console.log(`Toggle states for ${userType.typeName}:`, {
//            view: checkedView,
//            create: checkedCreate,
//            edit: checkedEdit,
//            delete: checkedDelete
//        });

//        // Create permission summary badges
//        const permissionBadges = [];
//        if (existingPermission.canView) permissionBadges.push('<span class="permission-badge view">View</span>');
//        if (existingPermission.canCreate) permissionBadges.push('<span class="permission-badge create">Create</span>');
//        if (existingPermission.canEdit) permissionBadges.push('<span class="permission-badge edit">Edit</span>');
//        if (existingPermission.canDelete) permissionBadges.push('<span class="permission-badge delete">Delete</span>');

//        const summaryHtml = permissionBadges.length > 0 ?
//            `<div class="permission-summary">${permissionBadges.join('')}</div>` :
//            '<span class="text-muted">No permissions</span>';

//        html += `
//            <tr data-user-type-id="${userType.id}">
//                <td class="user-type-name">
//                    <div>
//                        <strong>${userType.typeName}</strong>
//                        <br><span class="badge ${userType.isActive ? 'badge-success' : 'badge-secondary'} mt-1">
//                            ${userType.isActive ? 'Active' : 'Inactive'}
//                        </span>
//                    </div>
//                </td>
//                <td class="toggle-cell">
//                    <label class="toggle-switch">
//                        <input type="checkbox" id="view_${userType.id}" ${checkedView}>
//                        <span class="toggle-slider"></span>
//                    </label>
//                </td>
//                <td class="toggle-cell">
//                    <label class="toggle-switch">
//                        <input type="checkbox" id="create_${userType.id}" ${checkedCreate}>
//                        <span class="toggle-slider"></span>
//                    </label>
//                </td>
//                <td class="toggle-cell">
//                    <label class="toggle-switch">
//                        <input type="checkbox" id="edit_${userType.id}" ${checkedEdit}>
//                        <span class="toggle-slider"></span>
//                    </label>
//                </td>
//                <td class="toggle-cell">
//                    <label class="toggle-switch">
//                        <input type="checkbox" id="delete_${userType.id}" ${checkedDelete}>
//                        <span class="toggle-slider"></span>
//                    </label>
//                </td>
//                <td class="permission-summary-cell">
//                    ${summaryHtml}
//                </td>
//            </tr>
//        `;
//    });

//    $('#permissionsTableBody').html(html);

//    // Add event listeners to update summary when toggles change
//    $('#permissionsTableBody').off('change', '.toggle-switch input').on('change', '.toggle-switch input', function () {
//        const row = $(this).closest('tr');
//        updatePermissionSummary(row);

//        // Enhanced logging for toggle changes
//        const userTypeId = row.data('user-type-id');
//        const toggleType = this.id.split('_')[0];
//        const isChecked = $(this).is(':checked');
//        const userTypeName = row.find('.user-type-name strong').text();
//        console.log(`Toggle changed: ${userTypeName} (ID: ${userTypeId}) - ${toggleType.toUpperCase()}: ${isChecked}`);
//    });

//    // Validate toggles after rendering
//    setTimeout(() => {
//        validateRenderedToggles();
//    }, 100);
//}

//exclusing Super Admin from renderPagePermissionsUI
function renderPagePermissionsUI(userTypes, pagePermissions) {
    console.log('Rendering permissions UI with data:', { userTypes, pagePermissions });

    let html = '';

    // Filter out Super Admin (userTypeId = 1) from permission management
    const configurableUserTypes = userTypes.filter(userType => userType.id !== 1);

    if (!configurableUserTypes || configurableUserTypes.length === 0) {
        html = `
            <tr>
                <td colspan="6" class="text-center text-muted py-4">
                    <i class="feather-info me-2"></i>
                    Only configurable user types are shown here. Super Admin has inherent access to all pages.
                </td>
            </tr>
        `;
        $('#permissionsTableBody').html(html);
        return;
    }

    // Add info banner about Super Admin
    //const infoBanner = `
    //    <tr class="table-info">
    //        <td colspan="6" class="text-center py-2">
    //            <small class="text-info">
    //                <i class="feather-info-circle me-1"></i>
    //                <strong>Note:</strong> Super Admin has inherent access to all pages and is not shown in this list.
    //            </small>
    //        </td>
    //    </tr>
    //`;
    //html += infoBanner;

    configurableUserTypes.forEach(function (userType) {
        // Find existing permissions for this user type
        const existingPermission = pagePermissions.find(p => p.userTypeId === userType.id) || {
            canView: false,
            canCreate: false,
            canEdit: false,
            canDelete: false
        };

        console.log(`Processing ${userType.typeName} (ID: ${userType.id}):`, existingPermission);

        // Enhanced validation for toggle states
        const checkedView = existingPermission.canView ? 'checked' : '';
        const checkedCreate = existingPermission.canCreate ? 'checked' : '';
        const checkedEdit = existingPermission.canEdit ? 'checked' : '';
        const checkedDelete = existingPermission.canDelete ? 'checked' : '';

        console.log(`Toggle states for ${userType.typeName}:`, {
            view: checkedView,
            create: checkedCreate,
            edit: checkedEdit,
            delete: checkedDelete
        });

        // Create permission summary badges
        const permissionBadges = [];
        if (existingPermission.canView) permissionBadges.push('<span class="permission-badge view">View</span>');
        if (existingPermission.canCreate) permissionBadges.push('<span class="permission-badge create">Create</span>');
        if (existingPermission.canEdit) permissionBadges.push('<span class="permission-badge edit">Edit</span>');
        if (existingPermission.canDelete) permissionBadges.push('<span class="permission-badge delete">Delete</span>');

        const summaryHtml = permissionBadges.length > 0 ?
            `<div class="permission-summary">${permissionBadges.join('')}</div>` :
            '<span class="text-muted">No permissions</span>';

        html += `
            <tr data-user-type-id="${userType.id}">
                <td class="user-type-name">
                    <div>
                        <strong>${userType.typeName}</strong>
                        <br><span class="badge ${userType.isActive ? 'badge-success' : 'badge-secondary'} mt-1">
                            ${userType.isActive ? 'Active' : 'Inactive'}
                        </span>
                    </div>
                </td>
                <td class="toggle-cell">
                    <label class="toggle-switch">
                        <input type="checkbox" id="view_${userType.id}" ${checkedView}>
                        <span class="toggle-slider"></span>
                    </label>
                </td>
                <td class="toggle-cell">
                    <label class="toggle-switch">
                        <input type="checkbox" id="create_${userType.id}" ${checkedCreate}>
                        <span class="toggle-slider"></span>
                    </label>
                </td>
                <td class="toggle-cell">
                    <label class="toggle-switch">
                        <input type="checkbox" id="edit_${userType.id}" ${checkedEdit}>
                        <span class="toggle-slider"></span>
                    </label>
                </td>
                <td class="toggle-cell">
                    <label class="toggle-switch">
                        <input type="checkbox" id="delete_${userType.id}" ${checkedDelete}>
                        <span class="toggle-slider"></span>
                    </label>
                </td>
                <td class="permission-summary-cell">
                    ${summaryHtml}
                </td>
            </tr>
        `;
    });

    $('#permissionsTableBody').html(html);

    // Add event listeners to update summary when toggles change
    $('#permissionsTableBody').off('change', '.toggle-switch input').on('change', '.toggle-switch input', function () {
        const row = $(this).closest('tr');
        updatePermissionSummary(row);

        // Enhanced logging for toggle changes
        const userTypeId = row.data('user-type-id');
        const toggleType = this.id.split('_')[0];
        const isChecked = $(this).is(':checked');
        const userTypeName = row.find('.user-type-name strong').text();
        console.log(`Toggle changed: ${userTypeName} (ID: ${userTypeId}) - ${toggleType.toUpperCase()}: ${isChecked}`);
    });

    // Validate toggles after rendering
    setTimeout(() => {
        validateRenderedToggles();
    }, 100);
}

// Validate rendered toggles
function validateRenderedToggles() {
    console.log('Validating rendered toggles...');

    let totalToggles = 0;
    let checkedToggles = 0;
    const issues = [];

    $('#permissionsTableBody tr[data-user-type-id]').each(function () {
        const row = $(this);
        const userTypeId = row.data('user-type-id');
        const userTypeName = row.find('.user-type-name strong').text();

        const toggles = {
            view: row.find(`#view_${userTypeId}`),
            create: row.find(`#create_${userTypeId}`),
            edit: row.find(`#edit_${userTypeId}`),
            delete: row.find(`#delete_${userTypeId}`)
        };

        Object.keys(toggles).forEach(type => {
            totalToggles++;
            const toggle = toggles[type];

            if (toggle.length === 0) {
                issues.push(`Missing ${type} toggle for ${userTypeName}`);
            } else {
                if (toggle.is(':checked')) {
                    checkedToggles++;
                }
                console.log(`${userTypeName} - ${type}: ${toggle.is(':checked') ? 'ON' : 'OFF'}`);
            }
        });
    });

    console.log('Toggle validation summary:');
    console.log(`  - Total toggles: ${totalToggles}`);
    console.log(`  - Checked toggles: ${checkedToggles}`);
    console.log(`  - Issues found: ${issues.length}`);

    if (issues.length > 0) {
        console.error('Toggle issues:', issues);
    } else {
        console.log('All toggles validated successfully');
    }

    return {
        totalToggles,
        checkedToggles,
        issues
    };
}

function updatePermissionSummary(row) {
    const userTypeId = row.data('user-type-id');
    const userTypeName = row.find('.user-type-name strong').text();

    const canView = row.find(`#view_${userTypeId}`).is(':checked');
    const canCreate = row.find(`#create_${userTypeId}`).is(':checked');
    const canEdit = row.find(`#edit_${userTypeId}`).is(':checked');
    const canDelete = row.find(`#delete_${userTypeId}`).is(':checked');

    console.log(`Updating summary for ${userTypeName} (ID: ${userTypeId}):`, {
        view: canView,
        create: canCreate,
        edit: canEdit,
        delete: canDelete
    });

    const permissionBadges = [];
    if (canView) permissionBadges.push('<span class="permission-badge view">View</span>');
    if (canCreate) permissionBadges.push('<span class="permission-badge create">Create</span>');
    if (canEdit) permissionBadges.push('<span class="permission-badge edit">Edit</span>');
    if (canDelete) permissionBadges.push('<span class="permission-badge delete">Delete</span>');

    const summaryHtml = permissionBadges.length > 0 ?
        `<div class="permission-summary">${permissionBadges.join('')}</div>` :
        '<span class="text-muted">No permissions</span>';

    row.find('.permission-summary-cell').html(summaryHtml);

    // Add visual feedback
    row.find('.permission-summary-cell').addClass('permissions-loading');
    setTimeout(() => {
        row.find('.permission-summary-cell').removeClass('permissions-loading');
    }, 300);
}

// Function to verify toggle state consistency after save/reload
function verifyToggleStateConsistency() {
    console.log('Verifying toggle state consistency...');

    const beforeSave = {};
    const afterReload = {};

    // Capture current states before save
    $('#permissionsTableBody tr[data-user-type-id]').each(function () {
        const row = $(this);
        const userTypeId = row.data('user-type-id');
        const userTypeName = row.find('.user-type-name strong').text();

        beforeSave[userTypeId] = {
            userTypeName: userTypeName,
            view: row.find(`#view_${userTypeId}`).is(':checked'),
            create: row.find(`#create_${userTypeId}`).is(':checked'),
            edit: row.find(`#edit_${userTypeId}`).is(':checked'),
            delete: row.find(`#delete_${userTypeId}`).is(':checked')
        };
    });

    console.log('States before save:', beforeSave);

    // Return a function to check consistency after reload
    return function () {
        console.log('Checking consistency after reload...');

        $('#permissionsTableBody tr[data-user-type-id]').each(function () {
            const row = $(this);
            const userTypeId = row.data('user-type-id');
            const userTypeName = row.find('.user-type-name strong').text();

            afterReload[userTypeId] = {
                userTypeName: userTypeName,
                view: row.find(`#view_${userTypeId}`).is(':checked'),
                create: row.find(`#create_${userTypeId}`).is(':checked'),
                edit: row.find(`#edit_${userTypeId}`).is(':checked'),
                delete: row.find(`#delete_${userTypeId}`).is(':checked')
            };
        });

        console.log('States after reload:', afterReload);

        // Compare states
        const inconsistencies = [];
        Object.keys(beforeSave).forEach(userTypeId => {
            const before = beforeSave[userTypeId];
            const after = afterReload[userTypeId];

            if (!after) {
                inconsistencies.push(`User type ${userTypeId} (${before.userTypeName}) missing after reload`);
                return;
            }

            ['view', 'create', 'edit', 'delete'].forEach(permission => {
                if (before[permission] !== after[permission]) {
                    inconsistencies.push(`${before.userTypeName} - ${permission}: ${before[permission]} -> ${after[permission]}`);
                }
            });
        });

        if (inconsistencies.length > 0) {
            console.error('Toggle state inconsistencies found:', inconsistencies);
            showNotification(`Found ${inconsistencies.length} toggle state inconsistencies. Check console for details.`, 'error');
        } else {
            console.log('All toggle states are consistent');
            showNotification('Toggle states verified - all consistent!', 'success');
        }

        return { beforeSave, afterReload, inconsistencies };
    };
}

function savePagePermissions() {
    if (!currentPageId) {
        showNotification('Invalid page selected', 'error');
        return;
    }

    // Capture states before save for consistency checking
    const consistencyChecker = verifyToggleStateConsistency();

    const permissions = [];

    // Iterate through each row in the permissions table
    $('#permissionsTableBody tr[data-user-type-id]').each(function () {
        const row = $(this);
        const userTypeId = parseInt(row.data('user-type-id'));
        const userTypeName = row.find('.user-type-name strong').text();

        const permissionData = {
            userTypeId: userTypeId,
            userTypeName: userTypeName,
            canView: row.find(`#view_${userTypeId}`).is(':checked'),
            canCreate: row.find(`#create_${userTypeId}`).is(':checked'),
            canEdit: row.find(`#edit_${userTypeId}`).is(':checked'),
            canDelete: row.find(`#delete_${userTypeId}`).is(':checked')
        };

        permissions.push(permissionData);

        console.log(`Saving permissions for ${userTypeName}:`, permissionData);
    });

    console.log('Saving permissions for pageId:', currentPageId);
    console.log('Full permissions data:', permissions);

    // Show saving indicator
    const saveButton = $('.modal-footer .btn-primary');
    const originalText = saveButton.html();
    saveButton.prop('disabled', true).html('<i class="fa fa-spinner fa-spin me-1"></i> Saving...');

    $.ajax({
        url: `/Pages/SavePagePermissions`,
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            pageId: currentPageId,
            permissions: permissions
        }),
        success: function (response) {
            console.log('Save response:', response);

            if (response.isSuccess) {
                showNotification('Permissions saved successfully!', 'success');
                $('#pagePermissionsModal').modal('hide');

                // Reload permissions and verify consistency
                setTimeout(() => {
                    console.log('Reloading permissions to verify consistency...');
                    loadPagePermissions(currentPageId);

                    // Check consistency after reload
                    setTimeout(() => {
                        consistencyChecker();
                    }, 1000);
                }, 500);
            } else {
                showNotification(response.message || 'Failed to save permissions', 'error');
                console.error('Save failed:', response);
            }
        },
        error: function (xhr) {
            console.error('Error saving permissions:', xhr);
            console.error('Response text:', xhr.responseText);

            let errorMessage = 'Failed to save permissions';
            try {
                const response = xhr.responseJSON;
                if (response?.message) {
                    errorMessage = response.message;
                } else if (response?.error) {
                    errorMessage = response.error;
                } else if (xhr.responseText) {
                    const errorObj = JSON.parse(xhr.responseText);
                    errorMessage = errorObj.message || errorObj.error || errorMessage;
                }
            } catch (e) {
                errorMessage = xhr.responseText || errorMessage;
            }

            showNotification(errorMessage, 'error');
        },
        complete: function () {
            // Restore save button
            saveButton.prop('disabled', false).html(originalText);
        }
    });
}