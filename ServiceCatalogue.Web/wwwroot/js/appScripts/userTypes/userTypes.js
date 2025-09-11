/**
 * User Types Management JavaScript
 * Handles CRUD operations for user types management
 */

$(document).ready(function () {
    setupPagination();
    setupPaginationHandlers(loadUserTypesData);
    loadUserTypesData();
    setupFormHandlers();
    getUserTypesCount();
});

function setupFormHandlers() {
    $('#userTypeForm').on('submit', function (e) {
        e.preventDefault();
        saveUserType();
    });

    // Modal event handlers
    $('#addUserTypeModal').on('show.bs.modal', function () {
        if ($('#userTypeId').val() === '') {
            openAddUserTypeModal();
        }
    });
}

function getUserTypesCount() {
    $.get('/UserTypes/GetUserTypeCount')
        .done(function (count) {
            $('.doc-badge span').text(count);
        })
        .fail(function () {
            console.error('Failed to get user types count');
        });
}

function loadUserTypesData() {
    const pageNumber = parseInt($('#hfPagenumber').val()) || 1;
    const pageSize = parseInt($('.displayCount option:selected').val()) || 15;

    $.ajax({
        url: '/UserTypes/GetAllUserTypes',
        type: 'GET',
        success: function (data) {
            window.all_Data = data || [];
            
            // Update total count
            $('.doc-badge span').text(window.all_Data.length);
            
            // Calculate pagination
            const totalItems = window.all_Data.length;
            const totalPages = Math.ceil(totalItems / pageSize) || 1;
            const startIndex = (pageNumber - 1) * pageSize;
            const endIndex = Math.min(startIndex + pageSize, totalItems);
            
            // Update pagination info
            $('#totalPagenumber').text(totalPages);
            updatePaginationButtons();
            
            // Get current page data
            const currentPageData = window.all_Data.slice(startIndex, endIndex);
            renderUserTypesTable(currentPageData);
        },
        error: function (xhr) {
            console.error('Failed to load user types:', xhr);
            showNotification('Failed to load user types', 'error');
            renderUserTypesTable([]);
        }
    });
}

function renderUserTypesTable(data) {
    const container = document.getElementById('tabledisplaydata');
    if (!container) return;

    if (!data || data.length === 0) {
        container.innerHTML = `
            <div class="text-center py-4">
                <p class="text-muted">No user types found</p>
            </div>
        `;
        return;
    }

    const startingSerialNumber = getStartingSerialNumber();

    let html = `
        <div class="table-responsive">
            <table class="table table-striped">
                <thead class="table-header">
                    <tr>
                        <th style="width: 5%;">#</th>
                        <th style="width: 25%;">Type Name</th>
                        <th style="width: 35%;">Description</th>
                        <th style="width: 10%;">Status</th>
                        <th style="width: 15%;">Created Date</th>
                        <th style="width: 10%;">Actions</th>
                    </tr>
                </thead>
                <tbody>
    `;

    data.forEach((item, index) => {
        try {
            const serialNumber = startingSerialNumber + index;
            const status = item.isActive ? '<span class="badge badge-success">Active</span>' : '<span class="badge badge-danger">Inactive</span>';
            const createdDate = new Date(item.createdDate).toLocaleDateString();

            html += `
                <tr>
                    <td>${serialNumber}</td>
                    <td>${item.typeName || ''}</td>
                    <td>${item.description || ''}</td>
                    <td>${status}</td>
                    <td>${createdDate}</td>
                    <td>
                        <button class="btn btn-sm btn-primary viewBtn me-1" onclick="editUserType(${item.id})" title="View">
                            <i class="fa fa-eye"></i> View
                        </button>
                        <button class="btn btn-sm btn-danger deleteBtn" onclick="deleteUserType(${item.id}, '${item.typeName}')" title="Delete">
                            <i class="fa fa-trash"></i> Delete
                        </button>
                    </td>
                </tr>
            `;
        } catch (error) {
            console.error('Error rendering user type item:', error, 'Item:', item);
        }
    });

    html += `</tbody></table></div>`;
    container.innerHTML = html;
}

function openAddUserTypeModal() {
    $('#userTypeModalTitle').text('Add User Type');
    $('#userTypeForm')[0].reset();
    $('#userTypeId').val('');
    $('#IsActive').val('1');
}

function editUserType(id) {
    $.get(`/UserTypes/GetUserTypeById/${id}`)
        .done(function (data) {
            $('#userTypeModalTitle').text('Edit User Type');
            $('#userTypeId').val(data.id);
            $('#txtTypeName').val(data.typeName);
            $('#txtDescription').val(data.description);
            $('#IsActive').val(data.isActive ? '1' : '0');
            $('#addUserTypeModal').modal('show');
        })
        .fail(function () {
            showNotification('Failed to load user type data', 'error');
        });
}

function saveUserType() {
    const formData = {
        id: $('#userTypeId').val() || 0,
        typeName: $('#txtTypeName').val(),
        description: $('#txtDescription').val(),
        isActive: $('#IsActive').val() === '1'
    };

    const isEdit = formData.id > 0;
    const url = isEdit ? '/UserTypes/UpdateUserType' : '/UserTypes/CreateUserType';
    const method = isEdit ? 'PUT' : 'POST';

    $.ajax({
        url: url,
        type: method,
        contentType: 'application/json',
        data: JSON.stringify(formData),
        success: function (response) {
            if (response.isSuccess) {
                showNotification(response.message, 'success');
                $('#addUserTypeModal').modal('hide');
                loadUserTypesData();
                getUserTypesCount();
            } else {
                showNotification(response.message, 'error');
            }
        },
        error: function (xhr) {
            const response = xhr.responseJSON;
            showNotification(response?.message || 'Failed to save user type', 'error');
        }
    });
}

function deleteUserType(id, typeName) {
    showConfirmDialog(typeName, function () {
        $.ajax({
            url: `/UserTypes/DeleteUserType/${id}`,
            type: 'DELETE',
            success: function (response) {
                if (response.isSuccess) {
                    showNotification(response.message, 'success');
                    loadUserTypesData();
                    getUserTypesCount();
                } else {
                    showNotification(response.message, 'error');
                }
            },
            error: function (xhr) {
                const response = xhr.responseJSON;
                showNotification(response?.message || 'Failed to delete user type', 'error');
            }
        });
    }, 'delete');
}

function showNotification(message, type = 'info') {
    const alertClass = type === 'success' ? 'alert-success' : type === 'error' ? 'alert-danger' : 'alert-info';
    const iconClass = type === 'success' ? 'feather-check-circle' : type === 'error' ? 'feather-x-circle' : 'feather-info';

    const notification = `
        <div class="alert ${alertClass} alert-dismissible fade show position-fixed" 
             style="top: 20px; right: 20px; z-index: 9999; min-width: 300px;" role="alert">
            <i class="${iconClass} me-2"></i>${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    `;

    $('body').append(notification);

    setTimeout(() => {
        $('.alert').fadeOut();
    }, 5000);
}