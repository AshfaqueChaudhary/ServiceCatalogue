document.addEventListener("DOMContentLoaded", () => {
    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadDBObjectTypes);
    setupRealTimeValidation();
    loadDBObjectTypes();
    getDBObjectTypesCount();
    setupTableSearch(loadDBObjectTypes);
    setupSelect2();

    // Reset modal on open
    $('.btn-add').click(function () {
        $("#addDBObjectTypeForm")[0].reset();
        $("#addDBObjectType").removeData("dbobjecttypeid");
        $('#IsActive').val(null).trigger('change');
        $("#addDBObjectType .modal-header-title h3").text("Add DB Object Type");
        $("#btnSave span").text(" Save");
        clearValidationErrors();
    });

    // Form submit handlers
    $("#addDBObjectTypeForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) return false;

        const dbObjectTypeId = $("#addDBObjectType").data("dbobjecttypeid");
        const dbObjectTypeData = {
            ObjectTypeName: $("#txtObjectTypeName").val().trim(),
            Description: $("#txtDescription").val().trim(),
            IsActive: $("#IsActive").val() === "1",
            CreatedBy: 1
        };

        if (dbObjectTypeId) {
            dbObjectTypeData.Id = dbObjectTypeId;
            dbObjectTypeData.LastUpdatedUser = 1;
            updateDBObjectType(dbObjectTypeData);
        } else {
            createDBObjectType(dbObjectTypeData);
        }
        $("#addDBObjectType").modal("hide");
    });

    // View button
    $('#tabledisplaydata').on('click', '.viewBtn', function () {
        const id = $(this).data("id");
        getDBObjectTypeById(id);
    });

    // Delete button
    $('#tabledisplaydata').on('click', '.deleteBtn', function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        showConfirmDialog(name, () => {
            deleteDBObjectType(id);
        }, 'delete');
    });
});

function setupSelect2() {
    setupDefaultSelect2(
        ['#IsActive'],
        '#addDBObjectType'
    );
}
function loadDBObjectTypes() {
    const pageNumber = parseInt($('#hfPagenumber').val()) || 1;
    const pageSize = parseInt($('.displayCount').val()) || 15;
    const searchTerm = $('#txtTableSearch').val()?.toLowerCase() || '';

    $.ajax({
        url: '/DBObjectTypes/GetAllDBObjectTypes',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (!data || !Array.isArray(data)) {
                data = [];
            }

            // Store all data globally
            window.all_Data = data;

            // Apply search filter
            let filteredData = data;
            if (searchTerm) {
                filteredData = filterData(data, searchTerm);
            }

            // Apply client-side pagination
            const totalPages = Math.ceil(filteredData.length / pageSize) || 1;
            $('#totalPagenumber').text(totalPages);
            const startIndex = (pageNumber - 1) * pageSize;
            const paginatedData = filteredData.slice(startIndex, startIndex + pageSize);

            renderDBObjectTypes(paginatedData);
            updatePaginationButtons();
        },
        error: function (error) {
            console.error('Error loading DB Object Types:', error);
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading DB Object Types from server</div>');
        }
    });
}

function renderDBObjectTypes(data) {
    const container = document.getElementById("tabledisplaydata");
    const startingSerialNumber = getStartingSerialNumber();

    let html = `
        <div class="table-responsive">
            <table class="table card-table table-vcenter text-nowrap table-striped" style="width: 100%;">
                <thead class="thead-light">
                    <tr>
                        <th class="text-center hidden-column">ID</th>
                        <th class="text-center" style="width: 10%;">S.No</th>
                        <th class="text-center" style="width: 25%;">Object Type Name</th>
                        <th class="text-center" style="width: 35%;">Description</th>
                        <th class="text-center" style="width: 15%;">Status</th>
                        <th class="text-end" style="width: 15%;">
                            Actions
                            <a href="#" class="ms-5 text-info table-download-btn" title="Download Table Data">
                                <i class="fa fa-download"></i>
                            </a>
                        </th>
                    </tr>
                </thead>
                <tbody>`;

    if (!data || data.length === 0) {
        const colSpan = 6;
        html += `
            <tr>
                <td colspan="${colSpan}" class="text-center py-4">
                    <div class="alert alert-warning mb-0" style="border: none; background-color: #fff3cd; color: #856404;">
                        <i class="fas fa-exclamation-triangle me-2"></i>
                        No DB Object Types found.
                    </div>
                </td>
            </tr>`;
    } else {
        data.forEach((item, index) => {
            try {
                const serialNumber = startingSerialNumber + index;
                const status = getActiveText(item.isActive);

                html += `
                <tr>
                    <td class="text-center hidden-column">${item.id}</td>
                    <td class="text-center">${serialNumber}</td>
                    <td class="text-center" title="${item.objectTypeName || ''}">${item.objectTypeName || ''}</td>
                    <td class="text-center" title="${item.description || ''}">${item.description || 'N/A'}</td>
                    <td class="text-center">${status}</td>
                    <td class="text-end">
                        <a href="#" data-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                            <i class="fa fa-eye"></i> View
                        </a>
                        <a href="#" data-id="${item.id}" data-name="${item.objectTypeName}" class="btn btn-sm btn-danger deleteBtn">
                            <i class="fa fa-trash"></i> Delete
                        </a>
                    </td>
                </tr>`;
            } catch (error) {
                console.error('Error rendering DB Object Type item:', error, 'Item:', item);
            }
        });
    }

    html += `</tbody></table></div>`;
    container.innerHTML = html;

    // Setup Excel download handler
    setupExcelDownloadHandler(prepareDataForExport);
}

function prepareDataForExport(data) {
    return data.map((item, index) => ({
        'Object Type Name': item.objectTypeName || '',
        'Description': item.description || '',
        'Status': item.isActive ? 'Active' : 'Inactive',
        'Created Date': formatDateToDDMMYYYY(item.createdDate)
    }));
}

function getDBObjectTypesCount() {
    $.ajax({
        url: '/DBObjectTypes/GetDBObjectTypesCount',
        type: 'GET',
        success: function (count) {
            $(".doc-badge span").text(count);
        },
        error: function (error) {
            console.error('Error getting DB Object Types count:', error);
        }
    });
}

function getDBObjectTypeById(id) {
    $.ajax({
        url: `/DBObjectTypes/GetDBObjectTypeById?id=${id}`,
        type: 'GET',
        success: function (data) {
            clearValidationErrors();
            $("#txtObjectTypeName").val(data.objectTypeName || "");
            $("#txtDescription").val(data.description || "");
            $("#IsActive").val(data.isActive ? "1" : "0").trigger('change');

            $("#addDBObjectType").data("dbobjecttypeid", data.id);
            $("#addDBObjectType .modal-header-title h3").text("Edit DB Object Type");
            $("#btnSave span").text(" Update");
            $("#addDBObjectType").modal("show");
        },
        error: function (error) {
            console.error('Error fetching DB Object Type:', error);
            showInfoDialog('Error', 'Failed to fetch DB Object Type details', 'error');
        }
    });
}

function createDBObjectType(dbObjectTypeData) {
    $.ajax({
        url: '/DBObjectTypes/CreateDBObjectType',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(dbObjectTypeData),
        success: function (response) {
            loadDBObjectTypes();
            getDBObjectTypesCount();
            showInfoDialog('Success', `DB Object Type "${dbObjectTypeData.ObjectTypeName}" created successfully`, 'success');
        },
        error: function (xhr) {
            let errorMessage = 'Failed to create DB Object Type';
            try {
                const response = xhr.responseJSON;
                if (response && response.message) {
                    errorMessage = response.message;
                } else if (xhr.responseText) {
                    errorMessage = xhr.responseText;
                }
            } catch (e) {
                console.error('Error parsing error response:', e);
            }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function updateDBObjectType(dbObjectTypeData) {
    $.ajax({
        url: '/DBObjectTypes/UpdateDBObjectType',
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(dbObjectTypeData),
        success: function (response) {
            loadDBObjectTypes();
            showInfoDialog('Success', `DB Object Type "${dbObjectTypeData.ObjectTypeName}" updated successfully`, 'success');
        },
        error: function (xhr) {
            let errorMessage = 'Failed to update DB Object Type';
            try {
                const response = xhr.responseJSON;
                if (response && response.message) {
                    errorMessage = response.message;
                } else if (xhr.responseText) {
                    errorMessage = xhr.responseText;
                }
            } catch (e) {
                console.error('Error parsing error response:', e);
            }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function deleteDBObjectType(id) {
    $.ajax({
        url: `/DBObjectTypes/DeleteDBObjectType?id=${id}`,
        type: 'DELETE',
        success: function (response) {
            loadDBObjectTypes();
            getDBObjectTypesCount();
            showInfoDialog('Success', 'DB Object Type deleted successfully', 'success');
        },
        error: function (xhr) {
            let errorMessage = 'Failed to delete DB Object Type';
            try {
                const response = xhr.responseJSON;
                if (response && response.error) {
                    errorMessage = response.error;
                } else if (xhr.responseText) {
                    const parsed = JSON.parse(xhr.responseText);
                    errorMessage = parsed.error || parsed.message || errorMessage;
                }
            } catch (e) {
                console.error('Error parsing error response:', e);
            }
            showInfoDialog('Error', errorMessage, 'error');
        }
    });
}

function validateForm() {
    clearValidationErrors();
    let isValid = true;

    const requiredFields = [
        { field: "#txtObjectTypeName", message: "Object Type Name is required" },
        { field: "#IsActive", message: "Status is required" }
    ];

    requiredFields.forEach(item => {
        const $field = $(item.field);
        if (!$field.val() || $field.val().trim() === "" || $field.val() === "-1") {
            $field.parent().append(`<small class="text-danger error-text">${item.message}</small>`);
            isValid = false;
        }
    });

    return isValid;
}