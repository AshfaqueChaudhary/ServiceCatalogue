document.addEventListener("DOMContentLoaded", () => {
    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadServerZones);
    setupRealTimeValidation();
    loadServerZones();
    getServerZoneCount();
    setupSelect2();

    // Clear the form and reset validation when modal is opened
    $(".btn-add").on("click", function () {
        $("#addServerZoneForm")[0].reset();
        $("#addserverzone").removeData("serverzoneid");
        $('#IsActive').val(null).trigger('change');
        $("#addserverzone .modal-header-title h3").text("Add Server Zone");
        clearValidationErrors();
    });

    // Form submit handlers
    $("#addServerZoneForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) {
            return false;
        }

        const serverZoneId = $("#addserverzone").data("serverzoneid");

        const serverZoneData = {
            ZoneName: $("#txtServerZoneName").val().trim(),
            IsActive: $("#IsActive").val() === "1",
            CreatedBy: 1 // Default value for now
        };

        // If we have an ID, it's an update operation
        if (serverZoneId) {
            serverZoneData.Id = serverZoneId;
            serverZoneData.LastUpdatedUser = 1; // Default value for now
            updateServerZone(serverZoneData);
        } else {
            createServerZone(serverZoneData);
        }

        $("#addserverzone").modal("hide");
    });

    // Handle click events for view/delete through event delegation
    $('#tabledisplaydata').on('click', '.viewBtn', function () {
        const id = $(this).data("id");
        getServerZoneById(id);
    });

    $('#tabledisplaydata').on('click', '.deleteBtn', function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        showConfirmDialog(name, () => {
            deleteServerZone(id);
            showInfoDialog('Success', `Server Zone "${name}" deleted successfully`, 'success');
        }, 'delete');
    });
});
function setupSelect2() {
    setupDefaultSelect2(
        ['#IsActive'],
        '#addserverzone'
    );
}
function loadServerZones() {
    const pageNumber = parseInt($('#hfPagenumber').val()) || 1;
    const pageSize = parseInt($('.displayCount').val()) || 15;
    const searchTerm = $('#txtTableSearch').val()?.toLowerCase() || '';

    $.ajax({
        url: '/ServerZone/GetAllServerZones',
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
            const paginatedServerZones = filteredData.slice(startIndex, startIndex + pageSize);

            renderServerZones(paginatedServerZones);
            updatePaginationButtons();
        },
        error: function (error) {
            console.error('Error loading server zones:', error);
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading server zones</div>');
        }
    });
}

function renderServerZones(data) {
    const container = document.getElementById("tabledisplaydata");
    if (!data || data.length === 0) {
        container.innerHTML = '<div class="alert alert-info">No server zones found</div>';
        return;
    }

    // Calculate starting serial number based on pagination
    const startingSerialNumber = getStartingSerialNumber();

    let html = `
    <div class="mb-3">
        <div id="tableSearch"></div>
    </div>
    <div class="table-responsive">
    <table id="serverZoneTable" class="table card-table table-vcenter text-nowrap table-striped">
      <thead class="thead-light">
        <tr>
            <th class="text-center hidden-column">ID</th>
            <th class="text-center">S.No</th>
            <th class="text-center">Zone Name</th>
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
            <td class="text-center">${item.zoneName}</td>
            <td class="text-center">${getActiveText(item.isActive)}</td>
            <td class="text-center">${createdDate}</td>
            <td class="text-end">
                <a href="#" data-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                    <i class="fa fa-eye"></i> View
                </a>
                <a href="#" data-id="${item.id}" data-name="${item.zoneName}" class="btn btn-sm btn-danger deleteBtn">
                    <i class="fa fa-trash"></i> Delete
                </a>
            </td>
        </tr>`;
    });

    html += `</tbody></table>`;
    container.innerHTML = html;

    setupTableSearch(loadServerZones);
    setupExcelDownloadHandler(prepareDataForExport);
}

function prepareDataForExport(data) {
    const startingSerialNumber = getStartingSerialNumber();

    return data.map((item, index) => ({
        'S.No': startingSerialNumber + index,
        'Zone Name': item.serverZoneName || '',
        'Status': item.isActive ? 'Active' : 'Inactive',
        'Created Date': item.createdDate ? new Date(item.createdDate).toLocaleDateString() : ''
    }));
}

function getServerZoneCount() {
    $.ajax({
        url: '/ServerZone/GetServerZoneCount',
        type: 'GET',
        success: function (count) {
            $(".doc-badge span").text(count);
        },
        error: function (error) {
            console.error('Error getting server zone count:', error);
        }
    });
}

function getServerZoneById(id) {
    $.ajax({
        url: `/ServerZone/GetServerZoneById?id=${id}`,
        type: 'GET',
        success: function (data) {
            clearValidationErrors();
            // Populate modal with server zone data
            $("#txtServerZoneName").val(data.zoneName || "");
            $("#IsActive").val(data.isActive ? "1" : "0").trigger('change');

            // Set server zone ID to use for update
            $("#addserverzone").data("serverzoneid", data.id);

            // Update modal title
            $("#addserverzone .modal-header-title h3").text("Update Server Zone");

            // Show modal
            $("#addserverzone").modal("show");
        },
        error: function (error) {
            console.error('Error fetching server zone:', error);
            showInfoDialog('Error', 'Failed to fetch server zone details', 'error');
        }
    });
}

function createServerZone(serverZoneData) {
    $.ajax({
        url: '/ServerZone/CreateServerZone',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(serverZoneData),
        success: function (response) {
            loadServerZones();
            getServerZoneCount();
            showInfoDialog('Success', `Server Zone "${serverZoneData.ServerZoneName}" created successfully`, 'success');
        },
        error: function (error) {
            console.error('Error creating server zone:', error);
            showInfoDialog('Error', 'Failed to create server zone', 'error');
        }
    });
}

function updateServerZone(serverZoneData) {
    $.ajax({
        url: '/ServerZone/UpdateServerZone',
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(serverZoneData),
        success: function (response) {
            loadServerZones();
            showInfoDialog('Success', `Server Zone "${serverZoneData.ServerZoneName}" updated successfully`, 'success');
        },
        error: function (error) {
            console.error('Error updating server zone:', error);
            showInfoDialog('Error', 'Failed to update server zone', 'error');
        }
    });
}

function deleteServerZone(id) {
    $.ajax({
        url: `/ServerZone/DeleteServerZone?id=${id}`,
        type: 'DELETE',
        success: function (response) {
            loadServerZones();
            getServerZoneCount();
        },
        error: function (error) {
            console.error('Error deleting server zone:', error);
            showInfoDialog('Error', 'Failed to delete server zone', 'error');
        }
    });
}

function validateForm() {
    clearValidationErrors();
    let isValid = true;

    const requiredFields = [
        { field: "#txtServerZoneName", message: "Zone name is required" },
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
