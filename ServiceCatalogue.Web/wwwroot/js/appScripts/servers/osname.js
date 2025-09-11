document.addEventListener("DOMContentLoaded", () => {
    // Initialize with utility functions
    setupPagination();
    setupPaginationHandlers(loadPage);
    setupRealTimeValidation();
    loadPage();
    fetchOSNameCount();
    setupSelect2();

    // Clear the form and reset validation when modal is opened
    //$(".btn-add").on("click", function () {
    //    $("#addosname")[0].reset();
    //    $("#addosname").removeData("osNameId");
    //    $("#addosname .modal-header-title h3").text("Add OS Name");
    //    clearValidationErrors();
    //});

    $(".btn-add").on("click", function () {
        //const form = $("#addosname")[0];
        //if (form && form.reset) {
        //    form.reset();
        //}
        $("#addOSForm")[0].reset();
        $("#addosname").removeData("osNameId");
        $('#IsActive').val(null).trigger('change');
        $("#addosname .modal-header-title h3").text("Add OS Name");
        clearValidationErrors();
        
    });
    
    // Save button click event
    $("#addosname").on("submit", function (e) {
        e.preventDefault();
        if (!validateForm()) {
            return false;
        }

        const osNameData = {
            Id: $("#addosname").data("osNameId") || 0,
            ServerOSName: $("#txtOSName").val().trim(),
            IsActive: $("#IsActive").val() === "1"
        };

        if (osNameData.Id > 0) {
            updateOSName(osNameData);
        } else {
            insertOSName(osNameData);
        }

        $("#addosname").modal("hide");
    });

    // Delegate clicks for view and delete on table rows
    const container = document.getElementById("tabledisplaydata");
    container.addEventListener("click", (e) => {
        const viewBtn = e.target.closest(".viewBtn");
        const deleteBtn = e.target.closest(".deleteBtn");

        if (viewBtn) {
            const osNameId = viewBtn.dataset.osNameId;
            fetchOSNameById(osNameId);
        }

        if (deleteBtn) {
            const osNameId = deleteBtn.dataset.osNameId;
            const row = deleteBtn.closest("tr");
            const osName = row.cells[2]?.textContent.trim() || "OS Name";

            // Use utility.js showConfirmDialog
            showConfirmDialog(osName, () => {
                deleteOSName(osNameId);
            }, 'delete');
        }
    });
});

function setupSelect2() {
    setupDefaultSelect2(
        ['#IsActive'],
        '#addosname'
    );
}
function loadPage() {
    const pageNumber = parseInt($('#hfPagenumber').val(), 10) || 1;
    const pageSize = parseInt($('.displayCount option:selected').val(), 10) || 15;
    const searchTerm = $('#txtTableSearch').val()?.toLowerCase() || '';

    fetch("/OSName/GetAllOS")
        .then(response => {
            if (!response.ok) throw new Error("Network response was not ok");
            return response.json();
        })
        .then(allOSNames => {
            // Store data for export functionality
            all_Data = allOSNames;

            // Filter data if search term exists
            let filteredData = searchTerm ? filterData(allOSNames, searchTerm) : allOSNames;

            const totalPages = Math.ceil(filteredData.length / pageSize) || 1;
            $('#totalPagenumber').text(totalPages);

            const startIndex = (pageNumber - 1) * pageSize;
            const paginatedOSNames = filteredData.slice(startIndex, startIndex + pageSize);

            renderOSNames(paginatedOSNames);
            updatePaginationButtons();
        })
        .catch(error => {
            console.error("Error fetching OS Name data:", error);
            document.getElementById("tabledisplaydata").innerHTML =
                '<div class="alert alert-danger">Error loading OS Name data</div>';
        });
}

function renderOSNames(osNameData) {
    const container = document.getElementById("tabledisplaydata");
    if (!osNameData || osNameData.length === 0) {
        container.innerHTML = '<div class="alert alert-info">No OS Names found</div>';
        return;
    }

    // Calculate starting serial number based on pagination
    const startingSerialNumber = getStartingSerialNumber();

    let html = `
    <div class="mb-3">
        <div id="tableSearch"></div>
    </div>
    <div class="table-responsive">
    <table id="osNameTable" class="table card-table table-vcenter text-nowrap table-striped">
      <thead class="thead-light">
        <tr>
            <th class="text-center hidden-column">ID</th>
            <th class="text-center">S.No</th>
            <th class="text-center">OS Name</th>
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
    osNameData.forEach((osName, index) => {
        const serialNumber = startingSerialNumber + index;
        html += `
        <tr>
            <td class="text-center hidden-column">${osName.id}</td>
            <td class="text-center">${serialNumber}</td>
            <td class="text-center">${osName.serverOsname}</td>
            <td class="text-center">${getActiveText(osName.isActive)}</td>
            <td class="text-center">${new Date(osName.createdDate).toLocaleDateString()}</td>
            <td class="text-end">
                <a href="#" data-os-name-id="${osName.id}" class="btn btn-sm btn-primary me-1 viewBtn">
                    <i class="fa fa-eye"></i> View
                </a>
                <a href="#" data-os-name-id="${osName.id}" class="btn btn-sm btn-danger deleteBtn">
                    <i class="fa fa-trash"></i> Delete
                </a>
            </td>
        </tr>`;
    });
    html += `</tbody></table>`;
    container.innerHTML = html;

    setupTableSearch(loadPage);
    /*setupExcelDownloadHandler(prepareDataForExport);*/
    setupExcelDownloadHandler(prepareDataForExport);
}

function prepareDataForExport(data) {
    const startingSerialNumber = getStartingSerialNumber();

    return data.map((item, index) => ({
        /*'S.No': startingSerialNumber + index,*/
        'OS Name': item.serverOsname || '',
        'Status': item.isActive ? 'Active' : 'Inactive',
        'Created Date': item.createdDate ? new Date(item.createdDate).toLocaleDateString() : ''
    }));
}

function fetchOSNameCount() {
    fetch("/OSName/GetOSCount")
        .then(response => response.json())
        .then(count => {
            document.querySelector(".doc-badge span.ms-1").textContent = count;
        })
        .catch(error => console.error("Error fetching OS Name count:", error));
}

//function fetchOSNameById(id) {
//    fetch(`/OSName/GetOSById/${id}`)
//        .then(response => response.json())
//        .then(osName => {
//            const $modal = $("#addosname");
//            $modal.find("#txtOSName").val(osName.serverOsname || "");
//            /*$modal.find("#IsActive").val((osName.isActive == true || osName.isActive === "1") ? "1" : "0");*/
//            $("#IsActive").val(osName.isActive ? "1" : "0").trigger('change');

//            $("#addosname").data("osNameId", osName.id);
//            $modal.find(".modal-header-title h3").text("Update OS Name");
//            $modal.modal("show");
//        })
//        .catch(error => console.error("Error fetching OS Name by id:", error));
//}

/*with new real time validation*/
function fetchOSNameById(id) {
    fetch(`/OSName/GetOSById/${id}`)
        .then(response => response.json())
        .then(osName => {
            clearValidationErrors();
            const $modal = $("#addosname");
            $("#txtOSName").val(osName.serverOsname || "");
            $("#IsActive").val(osName.isActive ? "1" : "0").trigger('change');

            // Store id for update operation
            $("#addosname").data("osNameId", osName.id);

            // Update modal title
            $modal.find(".modal-header-title h3").text("Update OS Name");

            // Update button text if needed
            if ($("#btnSave").length) {
                $("#btnSave span").text(" Update");
            }

            // Show the modal
            $modal.modal("show");
        })
        .catch(error => {
            console.error("Error fetching OS Name by id:", error);
            showInfoDialog('Error', 'Failed to fetch OS Name details', 'error');
        });
}

function insertOSName(osNameData) {
    fetch("/OSName/CreateOS", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(osNameData)
    })
        .then(response => {
            if (response.ok) {
                loadPage();
                fetchOSNameCount();
                showInfoDialog('Success', `OS Name "${osNameData.ServerOSName}" created successfully`, 'success');
            } else {
                showInfoDialog('Error', `Failed to create OS Name`, 'error');
            }
        })
        .catch(error => console.error("Error creating OS Name:", error));
}

function updateOSName(osNameData) {
    fetch("/OSName/UpdateOS", {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(osNameData)
    })
        .then(response => {
            if (response.ok) {
                loadPage();
                showInfoDialog('Success', `OS Name "${osNameData.ServerOSName}" updated successfully`, 'success');
            } else {
                showInfoDialog('Error', `Failed to update OS Name`, 'error');
            }
        })
        .catch(error => console.error("Error updating OS Name:", error));
}

function deleteOSName(id) {
    fetch(`/OSName/DeleteOS/${id}`, {
        method: "DELETE"
    })
        .then(response => {
            if (response.ok) {
                loadPage();
                fetchOSNameCount();
                showInfoDialog('Success', "OS Name deleted successfully", 'success');
            } else {
                showInfoDialog('Error', "Failed to delete OS Name", 'error');
            }
        })
        .catch(error => console.error("Error deleting OS Name:", error));
}

function validateForm() {
    clearValidationErrors();
    let isValid = true;
    const requiredFields = [
        { field: "#txtOSName", message: "OS name is required" },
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
