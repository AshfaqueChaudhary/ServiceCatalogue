document.addEventListener("DOMContentLoaded", () => {
    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadPage);
    setupRealTimeValidation();
    loadPage();
    fetchOSCount();
    setupSelect2();

    // Clear the form and reset validation when modal is opened
    $(".btn-add").on("click", function () {
        $("#addOSversionForm")[0].reset();
        $("#addosversions").removeData("osId");
        $('#IsActive').val(null).trigger('change');
        $("#addosversions .modal-header-title h3").text("Add OS Versions");
        clearValidationErrors();
    });

    // Save button click event
    $("#addOSversionForm").on("submit", function (e) {
        e.preventDefault();
        if (!validateForm()) {
            return false;
        }

        const osData = {
            Id: $("#addosversions").data("osId") || 0,
            ServerOsverName: $("#txtOSVersion").val().trim(),
            IsActive: $("#IsActive").val() === "1"
        };

        if (osData.Id > 0) {
            updateOSVer(osData);
        } else {
            insertOSVer(osData);
        }
        $("#addosversions").modal("hide");
    });

    // Delegate clicks for view and delete on table rows
    const container = document.getElementById("tabledisplaydata");
    container.addEventListener("click", (e) => {
        const viewBtn = e.target.closest(".viewBtn");
        const deleteBtn = e.target.closest(".deleteBtn");

        if (viewBtn) {
            const osId = viewBtn.dataset.osId;
            fetchOSVerById(osId);
        }

        if (deleteBtn) {
            const osId = deleteBtn.dataset.osId;
            const row = deleteBtn.closest("tr");
            const osName = row.cells[2]?.textContent.trim() || "OS Version";

            // Use utility.js showConfirmDialog
            showConfirmDialog(osName, () => {
                deleteOSVer(osId);
            }, 'delete');
        }
    });
});

function setupSelect2() {
    setupDefaultSelect2(
        ['#IsActive'],
        '#addosversions'
    );
}

function loadPage() {
    const pageNumber = parseInt($('#hfPagenumber').val(), 10) || 1;
    const pageSize = parseInt($('.displayCount option:selected').val(), 10) || 15;
    const searchTerm = $('#txtTableSearch').val()?.toLowerCase() || '';

    fetch("/OSVersions/GetAllOSVer")
        .then(response => {
            if (!response.ok) throw new Error("Network response was not ok");
            return response.json();
        })
        .then(allOS => {
            // Store data for export functionality
            all_Data = allOS;

            // Filter data if search term exists
            let filteredData = searchTerm ? filterData(allOS, searchTerm) : allOS;

            const totalPages = Math.ceil(filteredData.length / pageSize) || 1;
            $('#totalPagenumber').text(totalPages);

            const startIndex = (pageNumber - 1) * pageSize;
            const paginatedOS = filteredData.slice(startIndex, startIndex + pageSize);

            renderOS(paginatedOS);
            updatePaginationButtons();
        })
        .catch(error => {
            console.error("Error fetching OS data:", error);
            document.getElementById("tabledisplaydata").innerHTML =
                '<div class="alert alert-danger">Error loading OS data</div>';
        });
}

function renderOS(osData) {
    const container = document.getElementById("tabledisplaydata");
    if (!osData || osData.length === 0) {
        container.innerHTML = '<div class="alert alert-info">No OS versions found</div>';
        return;
    }

    // Calculate starting serial number based on pagination
    const startingSerialNumber = getStartingSerialNumber();

    let html = `
    <div class="mb-3">
        <div id="tableSearch"></div>
    </div>
    <div class="table-responsive">
    <table id="osverTable" class="table card-table table-vcenter text-nowrap table-striped">
      <thead class="thead-light">
        <tr>
            <th class="text-center hidden-column">ID</th>
            <th class="text-center">S.No</th>
            <th class="text-center">OS Versions</th>
            <th class="text-center">Active</th>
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
    osData.forEach((os, index) => {
        const serialNumber = startingSerialNumber + index;
        html += `
        <tr>
            <td class="text-center hidden-column">${os.id}</td>
            <td class="text-center">${serialNumber}</td>
            <td class="text-center">${os.serverOsverName}</td>
            <td class="text-center">${getActiveText(os.isActive)}</td>
            <td class="text-center">${new Date(os.createdDate).toLocaleDateString()}</td>
            <td class="text-end">
                <a href="#" data-os-id="${os.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                    <i class="fa fa-eye"></i> View
                </a>
                <a href="#" data-os-id="${os.id}" class="btn btn-sm btn-danger deleteBtn">
                    <i class="fa fa-trash"></i> Delete
                </a>
            </td>
        </tr>`;
    });
    html += `</tbody></table>`;
    container.innerHTML = html;
    $("<style>")
        .prop("type", "text/css")
        .html(`
            #osverTable th, #osverTable td {
                vertical-align: middle;
            }
        `)
        .appendTo("head");

    setupTableSearch(loadPage);
    setupExcelDownloadHandler(prepareDataForExport);
}

function prepareDataForExport(data) {
    const startingSerialNumber = getStartingSerialNumber();

    return data.map((item, index) => ({
        /*'S.No': startingSerialNumber + index,*/
        'OS Version': item.serverOsverName || '',
        'Status': item.isActive ? 'Active' : 'Inactive',
        'Created Date': item.createdDate ? new Date(item.createdDate).toLocaleDateString() : ''
    }));
}

function fetchOSCount() {
    fetch("/OSVersions/GetOSVerCount")
        .then(response => response.json())
        .then(count => {
            document.querySelector(".doc-badge span.ms-1").textContent = count;
        })
        .catch(error => console.error("Error fetching OS count:", error));
}

function fetchOSVerById(id) {
    fetch(`/OSVersions/GetOSVerById/${id}`)
        .then(response => response.json())
        .then(os => {
            clearValidationErrors();
            const $modal = $("#addosversions");
            /*$modal.find("#txtOSVersion").val(os.serverOsverName || "");*/
            /*$modal.find("#IsActive").val((os.isActive == true || os.isActive === "1") ? "1" : "0");*/
            
            $("#txtOSVersion").val(os.serverOsverName || "");
            $("#IsActive").val(os.isActive ? "1" : "0").trigger('change');

            $("#addosversions").data("osId", os.id);
            $modal.find(".modal-header-title h3").text("Update OS Version");
            $modal.modal("show");
        })
        .catch(error => console.error("Error fetching OS by id:", error));
}

function insertOSVer(osData) {
    fetch("/OSVersions/CreateOSVer", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(osData)
    })
        .then(response => {
            if (response.ok) {
                loadPage();
                fetchOSCount();
                showInfoDialog('Success', `OS Version "${osData.ServerOsverName}" created successfully`, 'success');
            } else {
                showInfoDialog('Error', `Failed to create OS Version`, 'error');
            }
        })
        .catch(error => console.error("Error creating OS:", error));
}

function updateOSVer(osData) {
    fetch("/OSVersions/UpdateOSVer", {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(osData)
    })
        .then(response => {
            if (response.ok) {
                loadPage();
                showInfoDialog('Success', `OS Version "${osData.ServerOsverName}" updated successfully`, 'success');
            } else {
                showInfoDialog('Error', `Failed to update OS Version`, 'error');
            }
        })
        .catch(error => console.error("Error updating OS:", error));
}

function deleteOSVer(id) {
    fetch(`/OSVersions/DeleteOSVer/${id}`, {
        method: "DELETE"
    })
        .then(response => {
            if (response.ok) {
                loadPage();
                fetchOSCount();
                showInfoDialog('Success', "OS Version deleted successfully", 'success');
            } else {
                showInfoDialog('Error', "Failed to delete OS Version", 'error');
            }
        })
        .catch(error => console.error("Error deleting OS:", error));
}

function validateForm() {
    clearValidationErrors();
    let isValid = true;
    const requiredFields = [
        { field: "#txtOSVersion", message: "OS version name is required" },
        { field: "#IsActive", message: "Status is required" }
    ];
    requiredFields.forEach(item => {
        const $field = $(item.field);
        if (!$field.val() || $field.val().trim() === "" || $field.val() === "-1") {
            //$field.addClass("is-invalid");
            //$field.after(`<small class="text-danger error-text">${item.message}</small>`);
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
