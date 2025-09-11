document.addEventListener("DOMContentLoaded", () => {
    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadAppTypes);
    setupRealTimeValidation();
    loadAppTypes();
    getAppTypeCount();
    setupSelect2();

    // Clear the form and reset validation when modal is opened
    $(".btn-add").on("click", function () {
        $("#addAppTypeForm")[0].reset();
        $("#addapptype").removeData("apptypeid");
        $('#IsActive').val(null).trigger('change');
        $("#addapptype .modal-header-title h3").text("Add Application Type");
        $("#btnSave span").text(" Save");
        clearValidationErrors();
    });

    // Form submit handlers
    $("#addAppTypeForm").submit(function (e) {
        e.preventDefault();
        if (!validateForm()) {
            return false;
        }

        const appTypeId = $("#addapptype").data("apptypeid");

        const appTypeData = {
            Name: $("#txtAppTypeName").val().trim(),
            IsActive: $("#IsActive").val() === "1",
            CreatedBy: 1 // Default value for now
        };

        // If we have an ID, it's an update operation
        if (appTypeId) {
            appTypeData.Id = appTypeId;
            appTypeData.LastUpdatedUser = 1; // Default value for now
            updateAppType(appTypeData);
        } else {
            createAppType(appTypeData);
        }

        $("#addapptype").modal("hide");
    });

    // Handle click events for view/delete through event delegation
    $('#tabledisplaydata').on('click', '.viewBtn', function () {
        const id = $(this).data("id");
        getAppTypeById(id);
    });

    $('#tabledisplaydata').on('click', '.deleteBtn', function () {
        const id = $(this).data("id");
        const name = $(this).data("name");

        // Use utility.js showConfirmDialog
        showConfirmDialog(name, () => {
            deleteAppType(id);
            showInfoDialog('Success', `Application Type "${name}" deleted successfully`, 'success');
        }, 'delete');
    });
});

function setupSelect2() {
    setupDefaultSelect2(
        ['#IsActive'],
        '#addapptype'
    );
}

function loadAppTypes() {
    const pageNumber = parseInt($('#hfPagenumber').val()) || 1;
    const pageSize = parseInt($('.displayCount').val()) || 15;
    const searchTerm = $('#txtTableSearch').val()?.toLowerCase() || '';

    $.ajax({
        url: '/AppTypes/GetAllAppTypes',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            // Store all data in global variable
            all_Data = data;

            // Log data for debugging property names
            console.log("App Types data:", data);

            // Filter data using utility.js filterData function
            const filteredData = searchTerm ? filterData(data, searchTerm) : data;

            const totalPages = Math.ceil(filteredData.length / pageSize) || 1;
            $('#totalPagenumber').text(totalPages);

            // Apply pagination to filtered data
            const startIndex = (pageNumber - 1) * pageSize;
            const paginatedAppTypes = filteredData.slice(startIndex, startIndex + pageSize);

            renderAppTypes(paginatedAppTypes);
            updatePaginationButtons();
        },
        error: function (error) {
            console.error('Error loading app types:', error);
            $('#tabledisplaydata').html('<div class="alert alert-danger">Error loading application types</div>');
        }
    });
}

function renderAppTypes(data) {
    const container = document.getElementById("tabledisplaydata");
    if (!data || data.length === 0) {
        container.innerHTML = '<div class="alert alert-info">No application types found</div>';
        return;
    }

    // Calculate starting serial number using utility.js function
    const startingSerialNumber = getStartingSerialNumber();

    let html = `
    <div class="mb-3">
        <div id="tableSearch"></div>
    </div>
    <div class="table-responsive">
    <table id="appTypesTable" class="table card-table table-vcenter text-nowrap table-striped">
      <thead class="thead-light">
        <tr>
            <th class="text-center hidden-column">ID</th>
            <th class="text-center">S.No</th>
            <th class="text-center">Application Type Name</th>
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
        // Use utility.js getActiveText function
        const status = getActiveText(item.isActive);
        const createdDate = item.createdDate ? new Date(item.createdDate).toLocaleDateString() : '';

        html += `
        <tr>
            <td class="text-center hidden-column">${item.id}</td>
            <td class="text-center">${serialNumber}</td>
            <td class="text-center">${item.name}</td>
            <td class="text-center">${status}</td>
            <td class="text-center">${createdDate}</td>
            <td class="text-end">
                <a href="#" data-id="${item.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                    <i class="fa fa-eye"></i> View
                </a>
                <a href="#" data-id="${item.id}" data-name="${item.name}" class="btn btn-sm btn-danger deleteBtn">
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
            #appTypesTable th, #appTypesTable td {
                vertical-align: middle;
                overflow: hidden;
                text-overflow: ellipsis;
                white-space: nowrap;
            }
        `)
        .appendTo("head");

    // Use utility.js search and export functions
    setupTableSearch(loadAppTypes);
    setupExcelDownloadHandler(prepareDataForExport);
}

function prepareDataForExport(data) {
    const startingSerialNumber = getStartingSerialNumber();

    return data.map((item, index) => ({
        /*'S.No': startingSerialNumber + index,*/
        'Application Type Name': item.name || '',
        'Status': item.isActive ? 'Active' : 'Inactive',
        'Created Date': item.createdDate ? new Date(item.createdDate).toLocaleDateString() : ''
    }));
}

function getAppTypeCount() {
    $.ajax({
        url: '/AppTypes/GetAppTypeCount',
        type: 'GET',
        success: function (count) {
            $(".doc-badge span").text(count);
        },
        error: function (error) {
            console.error('Error getting application type count:', error);
        }
    });
}

function getAppTypeById(id) {
    $.ajax({
        url: `/AppTypes/GetAppTypeById?id=${id}`,
        type: 'GET',
        success: function (data) {
            clearValidationErrors();
            
            // Populate modal with application type data
            $("#txtAppTypeName").val(data.name || "");
            $("#IsActive").val(data.isActive ? "1" : "0").trigger('change');

            // Set application type ID to use for update
            $("#addapptype").data("apptypeid", data.id);

            // Update modal title and button text
            $("#addapptype .modal-header-title h3").text("Update Application Type");
            $("#btnSave span").text(" Update");

            // Show modal
            $("#addapptype").modal("show");
        },
        error: function (error) {
            console.error('Error fetching application type:', error);
            showInfoDialog('Error', 'Failed to fetch application type details', 'error');
        }
    });
}

function createAppType(appTypeData) {
    $.ajax({
        url: '/AppTypes/CreateAppType',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(appTypeData),
        success: function (response) {
            loadAppTypes();
            getAppTypeCount();
            showInfoDialog('Success', `Application Type "${appTypeData.Name}" created successfully`, 'success');
        },
        error: function (error) {
            console.error('Error creating application type:', error);
            showInfoDialog('Error', 'Failed to create application type', 'error');
        }
    });
}

function updateAppType(appTypeData) {
    $.ajax({
        url: '/AppTypes/UpdateAppType',
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(appTypeData),
        success: function (response) {
            loadAppTypes();
            showInfoDialog('Success', `Application Type "${appTypeData.Name}" updated successfully`, 'success');
        },
        error: function (error) {
            console.error('Error updating application type:', error);
            showInfoDialog('Error', 'Failed to update application type', 'error');
        }
    });
}

function deleteAppType(id) {
    $.ajax({
        url: `/AppTypes/DeleteAppType?id=${id}`,
        type: 'DELETE',
        success: function (response) {
            loadAppTypes();
            getAppTypeCount();
        },
        error: function (error) {
            console.error('Error deleting application type:', error);
            showInfoDialog('Error', 'Failed to delete application type', 'error');
        }
    });
}

function validateForm() {
    clearValidationErrors();
    let isValid = true;

    const requiredFields = [
        { field: "#txtAppTypeName", message: "Application Type Name is required" },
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
