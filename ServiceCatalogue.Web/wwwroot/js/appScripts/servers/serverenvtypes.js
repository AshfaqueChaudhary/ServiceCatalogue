document.addEventListener("DOMContentLoaded", () => {
    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadServerEnvTypes);
    setupRealTimeValidation();
    loadServerEnvTypes();
    getServerEnvTypeCount();
    setupSelect2();

    // Clear the form and reset validation when modal is opened
    $(".btn-add").on("click", function () {
        $("#addServerEnvTypeForm")[0].reset();
        $("#addserverenvtype").removeData("serverenvtypeid");
        $('#IsActive').val(null).trigger('change');
        $("#addserverenvtype .modal-header-title h3").text("Add Server Environment Type");
        clearValidationErrors();
    });

    // Form submit handlers
    $("#addServerEnvTypeForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) {
            return false;
        }

        const serverEnvTypeId = $("#addserverenvtype").data("serverenvtypeid");

        const serverEnvTypeData = {
            ServerEnvName: $("#txtServerEnvName").val().trim(),
            IsActive: $("#IsActive").val() === "1",
            CreatedBy: 1 // Default value for now
        };

        // If we have an ID, it's an update operation
        if (serverEnvTypeId) {
            serverEnvTypeData.Id = serverEnvTypeId;
            serverEnvTypeData.LastUpdatedUser = 1; // Default value for now
            updateServerEnvType(serverEnvTypeData);
        } else {
            createServerEnvType(serverEnvTypeData);
        }

        $("#addserverenvtype").modal("hide");
    });
});

function setupSelect2() {
    setupDefaultSelect2(
        ['#IsActive'],
        '#addserverenvtype'
    );
}
function loadServerEnvTypes() {
    const pageNumber = parseInt($('#hfPagenumber').val()) || 1;
    const pageSize = parseInt($('.displayCount').val()) || 15;
    const searchTerm = $('#txtTableSearch').val()?.toLowerCase() || '';

    $.ajax({
        url: '/ServerEnvTypes/GetAllServerEnvTypes',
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
            const paginatedServerEnvTypes = filteredData.slice(startIndex, startIndex + pageSize);

            renderServerEnvTypes(paginatedServerEnvTypes);
            updatePaginationButtons();
        },
        error: function (error) {
            console.error('Error loading server environment types:', error);
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading server environment types</div>');
        }
    });
}

function renderServerEnvTypes(data) {
    const container = document.getElementById("tabledisplaydata");
    if (!data || data.length === 0) {
        container.innerHTML = '<div class="alert alert-info">No server environment types found</div>';
        return;
    }

    // Calculate starting serial number based on pagination
    const startingSerialNumber = getStartingSerialNumber();

    let html = `
    <div class="mb-3">
        <div id="tableSearch"></div>
    </div>
    <div class="table-responsive">
    <table id="serverEnvTypeTable" class="table card-table table-vcenter text-nowrap table-striped">
      <thead class="thead-light">
        <tr>
            <th class="text-center hidden-column">ID</th>
            <th class="text-center">S.No</th>
            <th class="text-center">Environment Name</th>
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
            <td class="text-center">${item.serverEnvName}</td>
            <td class="text-center">${getActiveText(item.isActive)}</td>
            <td class="text-center">${createdDate}</td>
            <td class="text-end">
                <a href="#" data-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                    <i class="fa fa-eye"></i> View
                </a>
                <a href="#" data-id="${item.id}" data-name="${item.serverEnvName}" class="btn btn-sm btn-danger deleteBtn">
                    <i class="fa fa-trash"></i> Delete
                </a>
            </td>
        </tr>`;
    });

    html += `</tbody></table>`;
    container.innerHTML = html;

    // Add style for better table appearance
    $("<style>")
        .prop("type", "text/css")
        .html(`
            #serverEnvTypeTable th, #serverEnvTypeTable td {
                vertical-align: middle;
            }
        `)
        .appendTo("head");

    // Set up event handlers for view and delete buttons
    $(".viewBtn").click(function () {
        const id = $(this).data("id");
        getServerEnvTypeById(id);
    });

    $(".deleteBtn").click(function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        showConfirmDialog(name, () => {
            deleteServerEnvType(id);
            showInfoDialog('Success', `Server Environment Type "${name}" deleted successfully`, 'success');
        }, 'delete');
    });

    setupTableSearch(loadServerEnvTypes);
    setupExcelDownloadHandler(prepareDataForExport);
}

function prepareDataForExport(data) {
    const startingSerialNumber = getStartingSerialNumber();

    return data.map((item, index) => ({
        /*'S.No': startingSerialNumber + index,*/
        'Environment Name': item.serverEnvName || '',
        'Status': item.isActive ? 'Active' : 'Inactive',
        'Created Date': item.createdDate ? new Date(item.createdDate).toLocaleDateString() : ''
    }));
}

function getServerEnvTypeCount() {
    $.ajax({
        url: '/ServerEnvTypes/GetServerEnvTypeCount',
        type: 'GET',
        success: function (count) {
            $(".doc-badge span").text(count);
        },
        error: function (error) {
            console.error('Error getting server environment type count:', error);
        }
    });
}

function getServerEnvTypeById(id) {
    $.ajax({
        url: `/ServerEnvTypes/GetServerEnvTypeById?id=${id}`,
        type: 'GET',
        success: function (data) {
            clearValidationErrors();
            // Populate modal with server environment type data
            $("#txtServerEnvName").val(data.serverEnvName || "");
            /*$("#IsActive").val(data.isActive ? "1" : "0");*/
            $("#IsActive").val(data.isActive ? "1" : "0").trigger('change');

            // Set server environment type ID to use for update
            $("#addserverenvtype").data("serverenvtypeid", data.id);

            // Update modal title
            $("#addserverenvtype .modal-header-title h3").text("Update Server Environment Type");

            // Show modal
            $("#addserverenvtype").modal("show");
        },
        error: function (error) {
            console.error('Error fetching server environment type:', error);
            showInfoDialog('Error', 'Failed to fetch server environment type details', 'error');
        }
    });
}

function createServerEnvType(serverEnvTypeData) {
    $.ajax({
        url: '/ServerEnvTypes/CreateServerEnvType',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(serverEnvTypeData),
        success: function (response) {
            loadServerEnvTypes();
            getServerEnvTypeCount();
            showInfoDialog('Success', `Server Environment Type "${serverEnvTypeData.ServerEnvName}" created successfully`, 'success');
        },
        error: function (error) {
            console.error('Error creating server environment type:', error);
            showInfoDialog('Error', 'Failed to create server environment type', 'error');
        }
    });
}

function updateServerEnvType(serverEnvTypeData) {
    $.ajax({
        url: '/ServerEnvTypes/UpdateServerEnvType',
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(serverEnvTypeData),
        success: function (response) {
            loadServerEnvTypes();
            showInfoDialog('Success', `Server Environment Type "${serverEnvTypeData.ServerEnvName}" updated successfully`, 'success');
        },
        error: function (error) {
            console.error('Error updating server environment type:', error);
            showInfoDialog('Error', 'Failed to update server environment type', 'error');
        }
    });
}

function deleteServerEnvType(id) {
    $.ajax({
        url: `/ServerEnvTypes/DeleteServerEnvType?id=${id}`,
        type: 'DELETE',
        success: function (response) {
            loadServerEnvTypes();
            getServerEnvTypeCount();
        },
        error: function (error) {
            console.error('Error deleting server environment type:', error);
            showInfoDialog('Error', 'Failed to delete server environment type', 'error');
        }
    });
}

function validateForm() {
    clearValidationErrors();
    let isValid = true;

    const requiredFields = [
        { field: "#txtServerEnvName", message: "Environment name is required" },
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
