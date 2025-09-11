document.addEventListener("DOMContentLoaded", () => {
    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadServerTypes);
    setupRealTimeValidation();
    loadServerTypes();
    getServerTypeCount();
    setupSelect2();

    // Clear the form and reset validation when modal is opened
    $(".btn-add").on("click", function () {
        $("#addServerTypeForm")[0].reset();
        $("#addservertype").removeData("servertypeid");
        $('#IsActive').val(null).trigger('change');
        $("#addservertype .modal-header-title h3").text("Add Server Type");
        clearValidationErrors();
    });

    // Form submit handlers
    $("#addServerTypeForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) {
            return false;
        }

        const serverTypeId = $("#addservertype").data("servertypeid");

        const serverTypeData = {
            ServerTypeName: $("#txtServerTypeName").val().trim(),
            IsActive: $("#IsActive").val() === "1",
            CreatedBy: 1 // Default value for now
        };

        // If we have an ID, it's an update operation
        if (serverTypeId) {
            serverTypeData.Id = serverTypeId;
            serverTypeData.LastUpdatedUser = 1; // Default value for now
            updateServerType(serverTypeData);
        } else {
            createServerType(serverTypeData);
        }

        $("#addservertype").modal("hide");
    });

    // Handle click events for view/delete through event delegation
    $('#tabledisplaydata').on('click', '.viewBtn', function () {
        const id = $(this).data("id");
        getServerTypeById(id);
    });

    $('#tabledisplaydata').on('click', '.deleteBtn', function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        showConfirmDialog(name, () => {
            deleteServerType(id);
            showInfoDialog('Success', `Server Type "${name}" deleted successfully`, 'success');
        }, 'delete');
    });
});

function setupSelect2() {
    setupDefaultSelect2(
        ['#IsActive'],
        '#addservertype'
    );
}
function loadServerTypes() {
    const pageNumber = parseInt($('#hfPagenumber').val()) || 1;
    const pageSize = parseInt($('.displayCount').val()) || 15;
    const searchTerm = $('#txtTableSearch').val()?.toLowerCase() || '';

    $.ajax({
        url: '/ServerTypes/GetAllServerTypes',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            // Store all data for export and filtering
            all_Data = data;

            // Filter data if search term exists
            let filteredData = searchTerm ? filterData(data, searchTerm) : data;

            const totalPages = Math.ceil(filteredData.length / pageSize) || 1;
            $('#totalPagenumber').text(totalPages);

            // Apply pagination to filtered data
            const startIndex = (pageNumber - 1) * pageSize;
            const paginatedServerTypes = filteredData.slice(startIndex, startIndex + pageSize);

            renderServerTypes(paginatedServerTypes);
            updatePaginationButtons();
        },
        error: function (error) {
            console.error('Error loading server types:', error);
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading server types</div>');
        }
    });
}

function renderServerTypes(data) {
    const container = document.getElementById("tabledisplaydata");
    if (!data || data.length === 0) {
        container.innerHTML = '<div class="alert alert-info">No server types found</div>';
        return;
    }

    // Calculate starting serial number based on pagination
    const startingSerialNumber = getStartingSerialNumber();

    let html = `
    <div class="mb-3">
        <div id="tableSearch"></div>
    </div>
    <div class="table-responsive">
    <table id="serverTypeTable" class="table card-table table-vcenter text-nowrap table-striped">
      <thead class="thead-light">
        <tr>
            <th class="text-center hidden-column">ID</th>
            <th class="text-center">S.No</th>
            <th class="text-center">Server Type</th>
            <th class="text-center">Status</th>
            <th class="text-center">Created Date</th>
            <th class="text-end">
                Actions
                <a href="#" class="ms-5 text-info table-download-btn" title="Download Table Data">
                    <i class="fa fa-download"></i>
                </a>
            </th>
        </tr>
      </thead>
      <tbody>`;

    data.forEach((item, index) => {
        const serialNumber = startingSerialNumber + index;
        const createdDate = item.createdDate ? new Date(item.createdDate).toLocaleDateString() : '';

        html += `
        <tr>
            <td class="text-center hidden-column">${item.id}</td>
            <td class="text-center">${serialNumber}</td>
            <td class="text-center">${item.serverTypeName}</td>
            <td class="text-center">${getActiveText(item.isActive)}</td>
            <td class="text-center">${createdDate}</td>
            <td class="text-end">
                <a href="#" data-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                    <i class="fa fa-eye"></i> View
                </a>
                <a href="#" data-id="${item.id}" data-name="${item.serverTypeName}" class="btn btn-sm btn-danger deleteBtn">
                    <i class="fa fa-trash"></i> Delete
                </a>
            </td>
        </tr>`;
    });

    html += `</tbody></table>`;
    container.innerHTML = html;

    setupTableSearch(loadServerTypes);
    setupExcelDownloadHandler(prepareDataForExport);
}

function prepareDataForExport(data) {
    const startingSerialNumber = getStartingSerialNumber();

    return data.map((item, index) => ({
        'S.No': startingSerialNumber + index,
        'Server Type': item.serverTypeName || '',
        'Status': item.isActive ? 'Active' : 'Inactive',
        'Created Date': item.createdDate ? new Date(item.createdDate).toLocaleDateString() : ''
    }));
}

function getServerTypeCount() {
    $.ajax({
        url: '/ServerTypes/GetServerTypeCount',
        type: 'GET',
        success: function (count) {
            $(".doc-badge span").text(count);
        },
        error: function (error) {
            console.error('Error getting server type count:', error);
        }
    });
}

function getServerTypeById(id) {
    $.ajax({
        url: `/ServerTypes/GetServerTypeById?id=${id}`,
        type: 'GET',
        success: function (data) {
            clearValidationErrors();
            // Populate modal with server type data
            $("#txtServerTypeName").val(data.serverTypeName);
            $("#IsActive").val(data.isActive ? "1" : "0").trigger('change');

            // Set server type ID to use for update
            $("#addservertype").data("servertypeid", data.id);

            // Update modal title
            $("#addservertype .modal-header-title h3").text("Update Server Type");

            // Show modal
            $("#addservertype").modal("show");
        },
        error: function (error) {
            console.error('Error fetching server type:', error);
            showInfoDialog('Error', 'Failed to fetch server type details', 'error');
        }
    });
}

function createServerType(serverTypeData) {
    $.ajax({
        url: '/ServerTypes/CreateServerType',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(serverTypeData),
        success: function (response) {
            loadServerTypes();
            getServerTypeCount();
            showInfoDialog('Success', `Server Type "${serverTypeData.ServerTypeName}" created successfully`, 'success');
        },
        error: function (error) {
            console.error('Error creating server type:', error);
            showInfoDialog('Error', 'Failed to create server type', 'error');
        }
    });
}

function updateServerType(serverTypeData) {
    $.ajax({
        url: '/ServerTypes/UpdateServerType',
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(serverTypeData),
        success: function (response) {
            loadServerTypes();
            showInfoDialog('Success', `Server Type "${serverTypeData.ServerTypeName}" updated successfully`, 'success');
        },
        error: function (error) {
            console.error('Error updating server type:', error);
            showInfoDialog('Error', 'Failed to update server type', 'error');
        }
    });
}

function deleteServerType(id) {
    $.ajax({
        url: `/ServerTypes/DeleteServerType?id=${id}`,
        type: 'DELETE',
        success: function (response) {
            loadServerTypes();
            getServerTypeCount();
        },
        error: function (error) {
            console.error('Error deleting server type:', error);
            showInfoDialog('Error', 'Failed to delete server type', 'error');
        }
    });
}

function validateForm() {
    clearValidationErrors();
    let isValid = true;

    const requiredFields = [
        { field: "#txtServerTypeName", message: "Server Type name is required" },
        { field: "#IsActive", message: "Status is required" }
    ];

    requiredFields.forEach(item => {
        const $field = $(item.field);
        if (!$field.val() || $field.val().trim() === "" || $field.val() === "-1") {

            /*$field.after(`<small class="text-danger error-text">${item.message}</small>`);*/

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
