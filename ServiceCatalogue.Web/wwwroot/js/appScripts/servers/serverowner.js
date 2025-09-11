document.addEventListener("DOMContentLoaded", () => {
    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadServerOwners);
    setupRealTimeValidation();
    loadServerOwners();
    getServerOwnerCount();
    setupSelect2();

    // Clear the form and reset validation when modal is opened
    $(".btn-add").on("click", function () {
        $("#addServerOwnerForm")[0].reset();
        $("#addserverowner").removeData("serverownerid");
        $('#IsActive').val(null).trigger('change');
        $("#addserverowner .modal-header-title h3").text("Add Server Owner");
        clearValidationErrors();
    });

    // Form submit handlers
    $("#addServerOwnerForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) {
            return false;
        }

        const serverOwnerId = $("#addserverowner").data("serverownerid");

        const serverOwnerData = {
            ServerOwnerName: $("#txtServerOwnerName").val().trim(),
            IsActive: $("#IsActive").val() === "1",
            CreatedBy: "1" // Default value for now
        };

        // If we have an ID, it's an update operation
        if (serverOwnerId) {
            serverOwnerData.Id = serverOwnerId;
            serverOwnerData.LastUpdatedUser = 1; // Default value for now
            updateServerOwner(serverOwnerData);
        } else {
            createServerOwner(serverOwnerData);
        }

        $("#addserverowner").modal("hide");
    });

    // Handle click events for view/delete through event delegation
    $('#tabledisplaydata').on('click', '.viewBtn', function () {
        const id = $(this).data("id");
        getServerOwnerById(id);
    });

    $('#tabledisplaydata').on('click', '.deleteBtn', function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        showConfirmDialog(name, () => {
            deleteServerOwner(id);
            showInfoDialog('Success', `Server Owner "${name}" deleted successfully`, 'success');
        }, 'delete');
    });
});

function setupSelect2() {
    setupDefaultSelect2(
        ['#IsActive'],
        '#addserverowner'
    );
}

function loadServerOwners() {
    const pageNumber = parseInt($('#hfPagenumber').val()) || 1;
    const pageSize = parseInt($('.displayCount').val()) || 15;
    const searchTerm = $('#txtTableSearch').val()?.toLowerCase() || '';

    $.ajax({
        url: '/ServerOwner/GetAllServerOwners',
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
            const paginatedServerOwners = filteredData.slice(startIndex, startIndex + pageSize);

            renderServerOwners(paginatedServerOwners);
            updatePaginationButtons();
        },
        error: function (error) {
            console.error('Error loading server owners:', error);
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading server owners</div>');
        }
    });
}

function renderServerOwners(data) {
    const container = document.getElementById("tabledisplaydata");
    if (!data || data.length === 0) {
        container.innerHTML = '<div class="alert alert-info">No server owners found</div>';
        return;
    }

    // Calculate starting serial number based on pagination
    const startingSerialNumber = getStartingSerialNumber();

    let html = `
    <div class="mb-3">
        <div id="tableSearch"></div>
    </div>
    <div class="table-responsive">
    <table id="serverOwnerTable" class="table card-table table-vcenter text-nowrap table-striped">
      <thead class="thead-light">
        <tr>
            <th class="text-center hidden-column">ID</th>
            <th class="text-center">S.No</th>
            <th class="text-center">Owner Name</th>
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
            <td class="text-center">${item.serverOwnerName}</td>
            <td class="text-center">${getActiveText(item.isActive)}</td>
            <td class="text-center">${createdDate}</td>
            <td class="text-end">
                <a href="#" data-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                    <i class="fa fa-eye"></i> View
                </a>
                <a href="#" data-id="${item.id}" data-name="${item.serverOwnerName}" class="btn btn-sm btn-danger deleteBtn">
                    <i class="fa fa-trash"></i> Delete
                </a>
            </td>
        </tr>`;
    });

    html += `</tbody></table>`;
    container.innerHTML = html;

    setupTableSearch(loadServerOwners);
    setupExcelDownloadHandler(prepareDataForExport);
}

function prepareDataForExport(data) {
    const startingSerialNumber = getStartingSerialNumber();

    return data.map((item, index) => ({
        /*'S.No': startingSerialNumber + index,*/
        'Owner Name': item.serverOwnerName || '',
        'Status': item.isActive ? 'Active' : 'Inactive',
        'Created Date': item.createdDate ? new Date(item.createdDate).toLocaleDateString() : ''
    }));
}

function getServerOwnerCount() {
    $.ajax({
        url: '/ServerOwner/GetServerOwnerCount',
        type: 'GET',
        success: function (count) {
            $(".doc-badge span").text(count);
        },
        error: function (error) {
            console.error('Error getting server owner count:', error);
        }
    });
}

function getServerOwnerById(id) {
    $.ajax({
        url: `/ServerOwner/GetServerOwnerById?id=${id}`,
        type: 'GET',
        success: function (data) {
            clearValidationErrors();
            // Populate modal with server owner data
            $("#txtServerOwnerName").val(data.serverOwnerName || "");
            $("#IsActive").val(data.isActive ? "1" : "0").trigger('change');

            // Set server owner ID to use for update
            $("#addserverowner").data("serverownerid", data.id);

            // Update modal title
            $("#addserverowner .modal-header-title h3").text("Update Server Owner");

            // Show modal
            $("#addserverowner").modal("show");
        },
        error: function (error) {
            console.error('Error fetching server owner:', error);
            showInfoDialog('Error', 'Failed to fetch server owner details', 'error');
        }
    });
}

function createServerOwner(serverOwnerData) {
    $.ajax({
        url: '/ServerOwner/CreateServerOwner',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(serverOwnerData),
        success: function (response) {
            loadServerOwners();
            getServerOwnerCount();
            showInfoDialog('Success', `Server Owner "${serverOwnerData.ServerOwnerName}" created successfully`, 'success');
        },
        error: function (error) {
            console.error('Error creating server owner:', error);
            showInfoDialog('Error', 'Failed to create server owner', 'error');
        }
    });
}

function updateServerOwner(serverOwnerData) {
    $.ajax({
        url: '/ServerOwner/UpdateServerOwner',
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(serverOwnerData),
        success: function (response) {
            loadServerOwners();
            showInfoDialog('Success', `Server Owner "${serverOwnerData.ServerOwnerName}" updated successfully`, 'success');
        },
        error: function (error) {
            console.error('Error updating server owner:', error);
            showInfoDialog('Error', 'Failed to update server owner', 'error');
        }
    });
}

function deleteServerOwner(id) {
    $.ajax({
        url: `/ServerOwner/DeleteServerOwner?id=${id}`,
        type: 'DELETE',
        success: function (response) {
            loadServerOwners();
            getServerOwnerCount();
        },
        error: function (error) {
            console.error('Error deleting server owner:', error);
            showInfoDialog('Error', 'Failed to delete server owner', 'error');
        }
    });
}

function validateForm() {
    clearValidationErrors();
    let isValid = true;

    const requiredFields = [
        { field: "#txtServerOwnerName", message: "Owner name is required" },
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
