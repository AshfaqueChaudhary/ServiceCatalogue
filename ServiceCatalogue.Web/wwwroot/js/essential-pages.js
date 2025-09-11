/**
 * Script to add essential system pages to Page Management
 * This will be executed once to populate the Pages table with all system pages
 */

async function addEssentialPages() {
    console.log('Adding essential system pages...');

    //const systemPages = [
    //    // Main Menu Pages
    //    {
    //        pageName: "Dashboard",
    //        controller: "Home",
    //        action: "Index",
    //        description: "Main dashboard with system overview",
    //        iconClass: "feather-home",
    //        isMainMenu: true,
    //        displayOrder: 1,
    //        isActive: true
    //    },
    //    {
    //        pageName: "Servers",
    //        controller: "Servers",
    //        action: "Index",
    //        description: "Server management and configuration",
    //        iconClass: "feather-server",
    //        isMainMenu: true,
    //        displayOrder: 2,
    //        isActive: true
    //    },
    //    {
    //        pageName: "Applications",
    //        controller: "Applications",
    //        action: "Index",
    //        description: "Application management",
    //        iconClass: "feather-grid",
    //        isMainMenu: true,
    //        displayOrder: 3,
    //        isActive: true
    //    },
    //    {
    //        pageName: "Databases",
    //        controller: "Database",
    //        action: "Index",
    //        description: "Database management",
    //        iconClass: "feather-database",
    //        isMainMenu: true,
    //        displayOrder: 4,
    //        isActive: true
    //    },
    //    {
    //        pageName: "Domains",
    //        controller: "Domains",
    //        action: "Index",
    //        description: "Domain management",
    //        iconClass: "feather-globe",
    //        isMainMenu: true,
    //        displayOrder: 5,
    //        isActive: true
    //    },
    //    {
    //        pageName: "Accounts",
    //        controller: "Accounts",
    //        action: "Index",
    //        description: "Account management",
    //        iconClass: "feather-users",
    //        isMainMenu: true,
    //        displayOrder: 6,
    //        isActive: true
    //    },

    //    {
    //        pageName: "DB Objects",
    //        controller: "DBObjects",
    //        action: "Index",
    //        description: "Database object management",
    //        iconClass: "feather-box",
    //        isMainMenu: true,
    //        displayOrder: 7,
    //        isActive: true
    //    },
    //    {
    //        pageName: "Configuration Settings",
    //        controller: "Configurations",
    //        action: "Index",
    //        description: "System configuration settings",
    //        iconClass: "feather-settings",
    //        isMainMenu: true,
    //        displayOrder: 8,
    //        isActive: true
    //    },
    //    {
    //        pageName: "Email Settings",
    //        controller: "EmailSettings",
    //        action: "Index",
    //        description: "Email configuration settings",
    //        iconClass: "feather-mail",
    //        isMainMenu: true,
    //        displayOrder: 9,
    //        isActive: true
    //    },
    //    {
    //        pageName: "User Management",
    //        controller: "Users",
    //        action: "Index",
    //        description: "User account management",
    //        iconClass: "feather-user",
    //        isMainMenu: true,
    //        displayOrder: 10,
    //        isActive: true
    //    },
    //    {
    //        pageName: "Page Management",
    //        controller: "Pages",
    //        action: "Index",
    //        description: "System page and permission management",
    //        iconClass: "feather-file-text",
    //        isMainMenu: true,
    //        displayOrder: 11,
    //        isActive: true
    //    },
    //    {
    //        pageName: "User Types",
    //        controller: "UserTypes",
    //        action: "Index",
    //        description: "User type and role management",
    //        iconClass: "feather-users",
    //        isMainMenu: false,
    //        displayOrder: 4,
    //        isActive: true
    //    },
    //    {
    //        pageName: "Page Management",
    //        controller: "Pages",
    //        action: "Index",
    //        description: "System page and permission management",
    //        iconClass: "feather-file-text",
    //        isMainMenu: false,
    //        displayOrder: 5,
    //        isActive: true
    //    },

    //    // Server Sub-pages
    //    {
    //        pageName: "OS Names",
    //        controller: "OSName",
    //        action: "Index",
    //        description: "Operating system name management",
    //        iconClass: "feather-monitor",
    //        isMainMenu: false,
    //        displayOrder: 10,
    //        isActive: true
    //    },
    //    {
    //        pageName: "OS Versions",
    //        controller: "OSVersions",
    //        action: "Index",
    //        description: "Operating system version management",
    //        iconClass: "feather-layers",
    //        isMainMenu: false,
    //        displayOrder: 11,
    //        isActive: true
    //    },
    //    {
    //        pageName: "Server Types",
    //        controller: "ServerTypes",
    //        action: "Index",
    //        description: "Server type management",
    //        iconClass: "feather-cpu",
    //        isMainMenu: false,
    //        displayOrder: 12,
    //        isActive: true
    //    },
    //    {
    //        pageName: "Server Environment Types",
    //        controller: "ServerEnvTypes",
    //        action: "Index",
    //        description: "Server environment type management",
    //        iconClass: "feather-cloud",
    //        isMainMenu: false,
    //        displayOrder: 13,
    //        isActive: true
    //    },
    //    {
    //        pageName: "Server Owners",
    //        controller: "ServerOwners",
    //        action: "Index",
    //        description: "Server owner management",
    //        iconClass: "feather-user-check",
    //        isMainMenu: false,
    //        displayOrder: 14,
    //        isActive: true
    //    },
    //    {
    //        pageName: "Server Zones",
    //        controller: "ServerZones",
    //        action: "Index",
    //        description: "Server zone management",
    //        iconClass: "feather-map",
    //        isMainMenu: false,
    //        displayOrder: 15,
    //        isActive: true
    //    },

    //    // Application Sub-pages
    //    {
    //        pageName: "Application Types",
    //        controller: "AppTypes",
    //        action: "Index",
    //        description: "Application type management",
    //        iconClass: "feather-package",
    //        isMainMenu: false,
    //        displayOrder: 20,
    //        isActive: true
    //    },

    //    // DB Objects Sub-pages
    //    {
    //        pageName: "DB Object Types",
    //        controller: "DBObjectTypes",
    //        action: "Index",
    //        description: "Database object type management",
    //        iconClass: "feather-archive",
    //        isMainMenu: false,
    //        displayOrder: 26,
    //        isActive: true
    //    }
    //];

    const systemPages = [
        { pageName: "Dashboard", controller: "Home", action: "Index", description: "Main dashboard with system overview", iconClass: "feather-home", parentId: null, displayOrder: 1, isMainMenu: true, isActive: true },
        { pageName: "Servers", controller: "Servers", action: "Index", description: "Server management and configuration", iconClass: "feather-server", parentId: null, displayOrder: 2, isMainMenu: true, isActive: true },
        { pageName: "Applications", controller: "Applications", action: "Index", description: "Application management", iconClass: "feather-grid", parentId: null, displayOrder: 3, isMainMenu: true, isActive: true },
        { pageName: "Databases", controller: "Database", action: "Index", description: "Database management", iconClass: "feather-database", parentId: null, displayOrder: 4, isMainMenu: true, isActive: true },
        { pageName: "Domains", controller: "Domains", action: "Index", description: "Domain management", iconClass: "feather-globe", parentId: null, displayOrder: 5, isMainMenu: true, isActive: true },
        { pageName: "Accounts", controller: "Accounts", action: "Index", description: "Account management", iconClass: "feather-lock", parentId: null, displayOrder: 6, isMainMenu: true, isActive: true },
        { pageName: "Configure Emails", controller: "Configurations", action: "Index", description: "System configuration settings", iconClass: "feather-edit", parentId: null, displayOrder: 8, isMainMenu: true, isActive: true },
        { pageName: "Email Settings", controller: "EmailSetting", action: "Index", description: "Email configuration settings", iconClass: "feather-mail", parentId: null, displayOrder: 9, isMainMenu: true, isActive: true },
        { pageName: "User Management", controller: "Users", action: "Index", description: "User account management", iconClass: "feather-user", parentId: null, displayOrder: 10, isMainMenu: true, isActive: true },
        { pageName: "User Types", controller: "UserTypes", action: "Index", description: "User type and role management", iconClass: "feather-users", parentId: 34, displayOrder: 20, isMainMenu: false, isActive: true },
        { pageName: "Page Management", controller: "Pages", action: "Index", description: "System page and permission management", iconClass: "feather-file-text", parentId: null, displayOrder: 11, isMainMenu: true, isActive: true },

        // Server Sub-pages
        { pageName: "OS Names", controller: "OSName", action: "Index", description: "Operating system name management", iconClass: "feather-monitor", parentId: 27, displayOrder: 12, isMainMenu: false, isActive: true },
        { pageName: "OS Versions", controller: "OSVersions", action: "Index", description: "Operating system version management", iconClass: "feather-layers", parentId: 27, displayOrder: 13, isMainMenu: false, isActive: true },
        { pageName: "Server Types", controller: "ServerTypes", action: "Index", description: "Server type management", iconClass: "feather-cpu", parentId: 27, displayOrder: 14, isMainMenu: false, isActive: true },
        { pageName: "Server Environment Types", controller: "ServerEnvTypes", action: "Index", description: "Server environment type management", iconClass: "feather-cloud", parentId: 27, displayOrder: 15, isMainMenu: false, isActive: true },
        { pageName: "Server Owners", controller: "ServerOwner", action: "Index", description: "Server owner management", iconClass: "feather-user-check", parentId: 27, displayOrder: 16, isMainMenu: false, isActive: true },
        { pageName: "Server Zones", controller: "ServerZone", action: "Index", description: "Server zone management", iconClass: "feather-map", parentId: 27, displayOrder: 17, isMainMenu: false, isActive: true },

        // Application Sub-pages
        { pageName: "Application Types", controller: "AppTypes", action: "Index", description: "Application type management", iconClass: "feather-package", parentId: 28, displayOrder: 18, isMainMenu: false, isActive: true },

        // DB Objects
        { pageName: "DB Objects", controller: "DBObjects", action: "Index", description: "Database object management", iconClass: "feather-align-left", parentId: null, displayOrder: 7, isMainMenu: true, isActive: true },
        { pageName: "DB Object Types", controller: "DBObjectTypes", action: "Index", description: "Database object type management", iconClass: "feather-archive", parentId: 44, displayOrder: 19, isMainMenu: false, isActive: true }
    ];

    let successCount = 0;
    let errorCount = 0;

    for (const page of systemPages) {
        try {
            const response = await fetch('/Pages/CreatePage', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(page)
            });

            if (response.ok) {
                const result = await response.json();
                console.log(`Added page: ${page.pageName}`);
                successCount++;
            } else {
                const error = await response.text();
                console.log(`Page ${page.pageName} may already exist or failed: ${error}`);
                errorCount++;
            }
        } catch (error) {
            console.error(`Error adding page ${page.pageName}:`, error);
            errorCount++;
        }
    }

    console.log(`\nPage Addition Summary:`);
    console.log(`Successfully added: ${successCount} pages`);
    console.log(`Skipped/Errors: ${errorCount} pages`);
    console.log(`Total processed: ${systemPages.length} pages`);
    
    if (successCount > 0) {
        console.log('\nRefreshing page list...');
        if (typeof loadPageData === 'function') {
            loadPageData();
        }
        
        console.log('\nEssential system pages have been added to Page Management!');
        console.log('You can now:');
        console.log('1. View all pages in Page Management');
        console.log('2. Set permissions for each page using the Permissions button');
        console.log('3. Configure which user types can access each page');
    }
}

// Auto-execute if we're on the Pages management page
//if (window.location.pathname.includes('/Pages') || window.location.pathname.includes('/pages')) {
//    // Add a button to the page to trigger this
//    $(document).ready(function() {
//        // Add an admin button to trigger page creation
//        if (typeof getStartingSerialNumber !== 'undefined') {
//            setTimeout(() => {
//                const addPagesButton = `
//                    <button type="button" class="btn btn-success btn-sm me-2" id="addSystemPagesBtn">
//                        <i class="feather-database me-1"></i> Add System Pages
//                    </button>
//                `;
//                $('.doc-badge').after(addPagesButton);

//                $('#addSystemPagesBtn').on('click', function() {
//                    if (confirm('This will add all essential system pages to Page Management. Continue?')) {
//                        $(this).prop('disabled', true).html('<i class="fa fa-spinner fa-spin me-1"></i> Adding...');
//                        addEssentialPages().finally(() => {
//                            $(this).prop('disabled', false).html('<i class="feather-database me-1"></i> Add System Pages');
//                        });
//                    }
//                });
//            }, 1000);
//        }
//    });
//}

$(document).ready(function () {
    // Only check if we're on the Pages management page
    if (window.location.pathname.includes('/Pages') || window.location.pathname.includes('/pages')) {
        fetch('/Pages/IsPagesTableEmpty')
            .then(response => response.json())
            .then(isEmpty => {
                if (isEmpty) {
                    // Add the button only if the table is empty
                    setTimeout(() => {
                        const addPagesButton = `
                            <button type="button" class="btn btn-success btn-sm me-2" id="addSystemPagesBtn">
                                <i class="feather-database me-1"></i> Add System Pages
                            </button>
                        `;
                        $('.doc-badge').after(addPagesButton);

                        $('#addSystemPagesBtn').on('click', function () {
                            if (confirm('This will add all essential system pages to Page Management. Continue?')) {
                                $(this).prop('disabled', true).html('<i class="fa fa-spinner fa-spin me-1"></i> Adding...');
                                addEssentialPages().finally(() => {
                                    $(this).prop('disabled', false).html('<i class="feather-database me-1"></i> Add System Pages');
                                    // Optionally, remove the button after adding
                                    $(this).remove();
                                });
                            }
                        });
                    }, 1000);
                }
            });
    }
});

console.log('Essential pages script loaded. Use addEssentialPages() to add system pages.');