$(document).ready(function () {
    //// Initial data load
    loadDashboardData();

    // Refresh button click event
    $('#refreshDashboard').on('click', function () {
        loadDashboardData();
    });

    // Initialize with data already available from the server
    //if (typeof initialDashboardData !== 'undefined') {
    //    updateDashboardCounts(initialDashboardData);
    //    initializeCharts(initialDashboardData);
    //    loadActivityData();
    //} else {
    //    // Fallback to AJAX if initial data isn't available
    //    loadDashboardData();
    //}

    // Search functionality
    $('#performSearch').on('click', function () {
        const searchCriteria = {
            ServerNames: $('#serverNameSearch').val() ? [$('#serverNameSearch').val()] : [],
            ServerIPs: $('#serverIPSearch').val() ? [$('#serverIPSearch').val()] : [],
            ApplicationNames: $('#applicationNameSearch').val() ? [$('#applicationNameSearch').val()] : [],
            DatabaseNames: $('#databaseNameSearch').val() ? [$('#databaseNameSearch').val()] : [],
            DomainNames: $('#domainNameSearch').val() ? [$('#domainNameSearch').val()] : [],
            Description: $('#descriptionSearch').val() || ''
        };

        performSearch(searchCriteria);
        $('#dashboardSearchModal').modal('hide');
    });

    // Activity refresh
    $('#refreshActivity').on('click', function () {
        loadActivityData();
    });
});

function loadDashboardData() {
    $.ajax({
        url: '/Home/GetDashboardData',
        type: 'GET',
        success: function (data) {
            updateDashboardCounts(data);
            initializeCharts(data);
            loadActivityData();
        },
        error: function (xhr, status, error) {
            console.error("Error loading dashboard data:", error);
            alert("Failed to load dashboard data. Please try again later.");
        }
    });
}

function updateDashboardCounts(data) {
    $('#serverCount').text(data.serverCount || 0);
    $('#applicationCount').text(data.applicationCount || 0);
    $('#databaseCount').text(data.databaseCount || 0);
    $('#domainCount').text(data.domainCount || 0);
    $('#accountCount').text(data.accountCount || 0);
    $('#serverTypeCount').text(data.serverTypeCount || 0);
    $('#osVersionCount').text(data.serverOsVersionCount || 0);
    $('#envCount').text(data.serverEnvCount || 0);
}

function initializeCharts(data) {
    // Resource Distribution Chart (Pie Chart)
    const resourceData = [
        data.serverCount || 0,
        data.applicationCount || 0,
        data.databaseCount || 0,
        data.domainCount || 0,
        data.accountCount || 0
    ];

    const resourceLabels = ['Servers', 'Applications', 'Databases', 'Domains', 'Accounts'];

    if (window.resourceChart) {
        window.resourceChart.destroy();
    }

    const resourceOptions = {
        series: resourceData,
        chart: {
            height: 350,
            type: 'pie',
        },
        labels: resourceLabels,
        responsive: [{
            breakpoint: 480,
            options: {
                chart: {
                    width: 300
                },
                legend: {
                    position: 'bottom'
                }
            }
        }],
        colors: ['#2196F3', '#4CAF50', '#FF9800', '#9C27B0', '#F44336']
    };

    window.resourceChart = new ApexCharts(document.querySelector("#resourceDistribution"), resourceOptions);
    window.resourceChart.render();

    // Status Overview Chart (Bar Chart)
    const statusLabels = ['Server Types', 'OS Versions', 'Environments', 'App Types'];
    const statusData = [
        data.serverTypeCount || 0,
        data.serverOsVersionCount || 0,
        data.serverEnvCount || 0,
        data.applicationTypeCount || 0
    ];

    if (window.statusChart) {
        window.statusChart.destroy();
    }

    const statusOptions = {
        series: [{
            name: 'Count',
            data: statusData
        }],
        chart: {
            height: 350,
            type: 'bar',
        },
        plotOptions: {
            bar: {
                borderRadius: 4,
                horizontal: true,
            }
        },
        dataLabels: {
            enabled: false
        },
        xaxis: {
            categories: statusLabels,
        },
        colors: ['#00BCD4']
    };

    window.statusChart = new ApexCharts(document.querySelector("#statusOverview"), statusOptions);
    window.statusChart.render();
}

function loadActivityData() {
    // This is a mock function - in real app, you'd fetch actual activity data
    // For demonstration, we'll use static data
    const mockData = [
        { entity: 'Server', name: 'App Server 1', type: 'Production', status: 'Active', updated: '2023-05-15 14:30' },
        { entity: 'Application', name: 'CRM System', type: 'Web App', status: 'Active', updated: '2023-05-14 09:15' },
        { entity: 'Database', name: 'Customer DB', type: 'SQL Server', status: 'Active', updated: '2023-05-13 11:45' },
        { entity: 'Domain', name: 'example.com', type: 'Production', status: 'Active', updated: '2023-05-12 16:20' },
        { entity: 'Account', name: 'admin@system', type: 'Admin', status: 'Active', updated: '2023-05-11 10:05' },
        { entity: 'Configurations', name: 'Config 1', type: 'Live', status: 'Active', updated: '2022-08-15 08:30' },
        { entity: 'Email Settings', name: 'Test Setting', type: 'Dev', status: 'Active', updated: '2020-02-20 09:15' }
    ];

    let tableHtml = '';
    mockData.forEach(item => {
        tableHtml += `
                    <tr>
                        <td class="text-start">${item.entity}</td>
                        <td class="text-start">${item.name}</td>
                        <td class="text-start">${item.type}</td>
                        <td class="text-start"><span class="badge bg-success">${item.status}</span></td>
                        <td class="text-start">${item.updated}</td>
                    </tr>
                `;
    });

    $('#activityTable tbody').html(tableHtml);
}

function performSearch(criteria) {
    $.ajax({
        url: '/Home/SearchDashboard',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(criteria),
        success: function (results) {
            // Display search results in activity table
            if (results && results.length > 0) {
                let tableHtml = '';
                results.forEach(item => {
                    tableHtml += `
                                <tr>
                                    <td>${item.serverName ? 'Server' : (item.appName ? 'Application' : (item.dbName ? 'Database' : 'Domain'))}</td>
                                    <td>${item.serverName || item.appName || item.dbName || item.domainName || 'N/A'}</td>
                                    <td>${item.serverTypeName || item.applicationTypeName || 'N/A'}</td>
                                    <td><span class="badge ${item.isActive ? 'bg-success' : 'bg-danger'}">${item.isActive ? 'Active' : 'Inactive'}</span></td>
                                    <td>-</td>
                                </tr>
                            `;
                });
                $('#activityTable tbody').html(tableHtml);
            } else {
                $('#activityTable tbody').html('<tr><td colspan="5" class="text-center">No results found</td></tr>');
            }
        },
        error: function (xhr, status, error) {
            console.error("Error performing search:", error);

            // عرض المودال باستخدام Bootstrap
            const errorModal = new bootstrap.Modal(document.getElementById('customAlertModal'));
            const errorMessage = document.getElementById('customAlertMessage');

            // تخصيص رسالة الخطأ إذا لزم الأمر
            errorMessage.textContent = xhr.status === 500
                ? "Internal server error occurred"
                : "Failed to complete search. Please check your connection and try again.";

            errorModal.show();
        }
    });
}