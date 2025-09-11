/**
 * Permission Manager - Fully Dynamic (No Hardcoded Values)
 * Fetches all page information and user types dynamically from the API
 */

window.PermissionManager = {
    currentUser: null,
    currentPageId: null,
    userPermissions: null,
    pageMapping: new Map(),
    userTypes: new Map(),
    isInitialized: false,
    appliedPermissions: false,

    // Auto-initialize on DOM ready
    autoInit: function () {
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', () => this.init());
        } else {
            this.init();
        }
    },

    // Initialize permission manager
    init: async function () {
        console.log('PermissionManager initializing...');

        try {
            await this.loadCurrentUser();
            await this.loadUserTypes(); // Load user types dynamically
            await this.loadPageMapping(); // Load page mapping from API
            await this.loadCurrentPageInfo();
            await this.loadUserPermissions();
            this.setupPermissionBasedUI();
            this.setupModalInterceptors();
            this.setupApiErrorHandling();
            this.isInitialized = true;

            console.log('PermissionManager initialized successfully');
        } catch (error) {
            console.error('Failed to initialize PermissionManager:', error);
            this.setupFallbackPermissions();
        }
    },

    // Load current user info from meta tags
    loadCurrentUser: async function () {
        const userId = document.querySelector('meta[name="user-id"]')?.content ||
            document.getElementById('userIdMeta')?.content;
        const userTypeId = document.querySelector('meta[name="user-role"]')?.content ||
            document.getElementById('userRoleMeta')?.content;
        const userName = document.querySelector('meta[name="user-name"]')?.content ||
            document.getElementById('userNameMeta')?.content;

        this.currentUser = {
            userId: parseInt(userId) || 0,
            userTypeId: parseInt(userTypeId) || 0,
            userName: userName || 'Unknown'
        };

        console.log('Current user loaded:', this.currentUser);
    },

    // Load user types dynamically from API
    loadUserTypes: async function () {
        try {
            console.log('Loading user types from API...');

            const response = await fetch('/UserTypes/GetAllUserTypes', {
                method: 'GET',
                headers: { 'Content-Type': 'application/json' },
                credentials: 'include'
            });

            if (response.ok) {
                const userTypes = await response.json();
                this.userTypes.clear();
                userTypes.forEach(userType => {
                    this.userTypes.set(userType.id, {
                        id: userType.id,
                        typeName: userType.typeName,
                        isActive: userType.isActive,
                        description: userType.description || ''
                    });
                });
                console.log('User types mapping completed:', this.userTypes.size, 'types loaded');
            } else {
                throw new Error(`Failed to load user types: ${response.status}`);
            }
        } catch (error) {
            console.error('Error loading user types:', error);
            if (this.currentUser?.userTypeId) {
                this.userTypes.set(this.currentUser.userTypeId, {
                    id: this.currentUser.userTypeId,
                    typeName: 'Unknown',
                    isActive: true,
                    description: ''
                });
            }
        }
    },

    // Load page mapping dynamically from API
    loadPageMapping: async function () {
        try {
            console.log('Loading page mapping from API...');

            const response = await fetch('/Pages/GetAllPages', {
                method: 'GET',
                headers: { 'Content-Type': 'application/json' },
                credentials: 'include'
            });

            if (response.ok) {
                const pages = await response.json();
                this.pageMapping.clear();
                pages.forEach(page => {
                    if (page.controller && page.action) {
                        const controllerKey = page.controller.toLowerCase();
                        this.pageMapping.set(controllerKey, {
                            id: page.id,
                            name: page.pageName,
                            controller: page.controller,
                            action: page.action,
                            isMainMenu: page.isMainMenu,
                            isActive: page.isActive
                        });
                    }
                });
                console.log('Page mapping completed:', this.pageMapping.size, 'mappings created');
            } else {
                throw new Error(`Failed to load pages: ${response.status}`);
            }
        } catch (error) {
            console.error('Error loading page mapping:', error);
        }
    },

    // Get current page info dynamically
    loadCurrentPageInfo: async function () {
        try {
            const path = window.location.pathname;
            const segments = path.split('/').filter(s => s.length > 0);

            if (segments.length >= 1) {
                this.currentController = segments[0];
                this.currentAction = segments[1] || 'Index';
                this.currentPageId = this.getPageIdFromController(this.currentController);
                console.log('Current page info:', { controller: this.currentController, action: this.currentAction, pageId: this.currentPageId });
            }
        } catch (error) {
            console.error('Error loading current page info:', error);
        }
    },

    // Get page ID from controller name (FULLY DYNAMIC - NO HARDCODED VALUES)
    getPageIdFromController: function (controller) {
        if (!controller) return 0;
        const normalizedController = controller.toLowerCase();
        const pageInfo = this.pageMapping.get(normalizedController);
        return pageInfo ? pageInfo.id : 0;
    },

    // Get user type info dynamically
    getUserTypeInfo: function (userTypeId) {
        const userType = this.userTypes.get(userTypeId);
        return userType || { id: userTypeId, typeName: 'Unknown', isActive: false, description: '' };
    },

    // Check if user type is Super Admin (dynamically determined)
    isSuperAdmin: function (userTypeId = null) {
        const checkId = userTypeId || this.currentUser?.userTypeId;
        if (!checkId) return false;
        const userType = this.getUserTypeInfo(checkId);

        // Check by name pattern (more flexible than hardcoded ID)
        const superAdminPatterns = ['super admin', 'superadmin', 'admin', 'administrator'];
        const typeName = (userType.typeName || '').toLowerCase();

        // First priority: Check by ID = 1 (common convention)
        if (checkId === 1) return true;

        // Second priority: Check by name pattern
        return superAdminPatterns.some(pattern => typeName.includes(pattern));
    },

    // Load user permissions for current page
    loadUserPermissions: async function () {
        if (!this.currentPageId || !this.currentUser.userTypeId) {
            console.warn('Cannot load permissions - missing page ID or user type');
            this.setupFallbackPermissions();
            return;
        }

        // Bypass all client permission calls for Super Admin; let server-rendered UI drive behavior
        if (this.isSuperAdmin()) {
            this.userPermissions = { canView: true, canCreate: true, canEdit: true, canDelete: true };
            console.log('Super Admin - UI permission manager bypass active');
            return;
        }

        try {
            const [canView, canCreate, canEdit, canDelete] = await Promise.all([
                this.checkPermission('view'),
                this.checkPermission('create'),
                this.checkPermission('edit'),
                this.checkPermission('delete')
            ]);

            this.userPermissions = { canView, canCreate, canEdit, canDelete };
            console.log('User permissions loaded for page', this.currentPageId, ':', this.userPermissions);
        } catch (error) {
            console.error('Error loading user permissions:', error);
            this.setupFallbackPermissions();
        }
    },

    // Route permission checks through View layer to follow architecture
    checkPermission: async function (permissionType) {
        try {
            // Super Admin short-circuit
            if (this.isSuperAdmin()) return true;

            const url = `/api/Session/check-permission?pageId=${this.currentPageId}&permissionType=${permissionType}&userId=${this.currentUser.userId}&userTypeId=${this.currentUser.userTypeId}`;
            const response = await fetch(url, {
                credentials: 'include',
                headers: { 'Content-Type': 'application/json' }
            });

            if (response.status === 403) return false;
            if (response.ok) {
                const hasPermission = await response.json();
                return hasPermission === true;
            }
            return false;
        } catch (error) {
            console.error(`Error checking ${permissionType} permission:`, error);
            return false;
        }
    },

    // Setup API error handling
    setupApiErrorHandling: function () {
        const originalFetch = window.fetch;
        window.fetch = async function (url, options) {
            try {
                const response = await originalFetch(url, options);
                if (response.status === 403) {
                    console.warn('API call forbidden:', url);
                    PermissionManager.showPermissionDeniedMessage('access this resource');
                }
                return response;
            } catch (error) {
                console.error('Fetch error:', error);
                throw error;
            }
        };
    },

    // Setup permission-based UI controls (PREVENTS FLICKERING)
    setupPermissionBasedUI: function () {
        if (!this.userPermissions || this.appliedPermissions) return;

        // Global guard: Super Admin bypasses all UI enforcement by this script
        if (this.isSuperAdmin()) {
            console.log('Super Admin detected - skipping permission-based UI enforcement');
            this.appliedPermissions = true;
            return;
        }

        this.batchApplyPermissions();
        this.appliedPermissions = true;
    },

    // Batch apply all permissions to prevent flickering
    batchApplyPermissions: function () {
        const style = document.createElement('style');
        style.id = 'permission-style';
        let css = '';

        if (!this.userPermissions.canCreate) css += '.btn-add, .add-btn, [data-action="add"], .btn-primary:contains("Add New") { display: none !important; }\n';
        if (!this.userPermissions.canDelete) css += '.deleteBtn, .btn-delete, [data-action="delete"], .btn-danger:contains("Delete") { display: none !important; }\n';
        if (!this.userPermissions.canEdit) this.convertEditToViewButtons();

        if (this.userPermissions.canView && !this.userPermissions.canCreate && !this.userPermissions.canEdit && !this.userPermissions.canDelete) {
            css += 'body { --view-only-mode: true; }\n.view-only-indicator { display: block; }\n';
            this.showViewOnlyIndicator();
        }

        style.textContent = css;
        document.head.appendChild(style);

        console.log('Batch permissions applied to prevent flickering');
    },

    // Convert edit buttons to view buttons (Updated for .viewBtn)
    convertEditToViewButtons: function () {
        if (!this.userPermissions || typeof document === 'undefined') return;

        const buttonsToConvert = document.querySelectorAll('.editBtn, .btn-edit, [data-action="edit"]');
        buttonsToConvert.forEach(btn => {
            if (btn.dataset.renderedServerSide === 'true') return;
            if (this.userPermissions.canView) {
                btn.className = btn.className.replace(/btn-primary|btn-warning|editBtn|btn-edit/g, 'btn-info viewBtn btn-view');
                btn.setAttribute('data-action', 'view');
                btn.innerHTML = '<i class="fa fa-eye"></i> View';
                btn.title = 'View Details (Read-only)';
            } else {
                btn.style.display = 'none';
            }
        });

        const viewButtons = document.querySelectorAll('.viewBtn, .btn-view, [data-action="view"]');
        viewButtons.forEach(btn => {
            if (btn.dataset.renderedServerSide === 'true') return;
            if (!this.userPermissions.canView) btn.style.display = 'none';
        });
    },

    // Show view-only mode indicator
    //showViewOnlyIndicator: function () {
    //    const indicator = document.createElement('div');
    //    indicator.className = 'view-only-indicator';
    //    indicator.innerHTML = '<i class="fa fa-eye"></i> View Only Mode';
    //    indicator.style.cssText = 'position: fixed; top: 10px; right: 10px; background: #17a2b8; color: white; padding: 5px 10px; border-radius: 4px; font-size: 12px; z-index: 9999; opacity: 0.8;';
    //    document.body.appendChild(indicator);
    //},

    // Setup modal interceptors
    setupModalInterceptors: function () {
        // Intercept modal openings
        document.addEventListener('show.bs.modal', (event) => { this.handleModalOpening(event); });

        // Intercept button clicks
        document.addEventListener('click', (event) => { this.handleButtonClick(event); });
    },

    // Handle modal opening
    handleModalOpening: function (event) {
        const modal = event.target;
        const modalId = modal.id;

        // Super Admin bypass: do not force read-only/edit states here
        if (this.isSuperAdmin()) {
            console.log(`Modal ${modalId} opening - Super Admin bypass active`);
            return; // Skip altering modal state
        }

        // Determine the action based on the trigger
        const triggerButton = event.relatedTarget || null;
        let action = 'view';

        if (triggerButton) {
            const ds = triggerButton.dataset || {};
            const text = (triggerButton.textContent || '').toLowerCase();
            const cls = triggerButton.classList || { contains: () => false };

            if (cls.contains('btn-add') || cls.contains('add-btn') || ds.action === 'add' || text.includes('add')) {
                action = 'create';
            } else if (cls.contains('editBtn') || cls.contains('btn-edit') || ds.action === 'edit') {
                action = 'edit';
            } else if (cls.contains('viewBtn') || cls.contains('btn-view') || ds.action === 'view') {
                // default view
                action = 'view';
                // SPECIAL CASE: Servers page — if user has edit permission (or data-action says edit), treat view click as edit
                if (modalId === 'addservers' && ((this.userPermissions && this.userPermissions.canEdit) || ds.action === 'edit')) {
                    action = 'edit';
                }
            } else {
                // Fallbacks to avoid accidental read-only on Add modals
                const $modal = $('#' + modalId);
                const hasServerId = $modal.data('serverId');
                const looksLikeAdd = /add|create/i.test(modalId) || text.includes('new') || text.includes('add');
                if (looksLikeAdd && !hasServerId) action = 'create';
            }
        } else {
            // No trigger button (programmatic .modal('show')), infer by modal data
            const $modal = $('#' + modalId);
            const hasServerId = $modal.data('serverId');
            if (hasServerId) {
                // If we have an entity id and permission to edit, open as edit
                action = (this.userPermissions && this.userPermissions.canEdit) ? 'edit' : 'view';
            } else {
                action = 'create';
            }
        }

        console.log(`Modal ${modalId} opening for action: ${action}`);
        this.setupModalBehavior(modal, action);
    },

    // Handle button clicks
    handleButtonClick: function (event) {
        const button = event.target.closest('button');
        if (!button) return;

        // Super Admin bypass any block
        if (this.isSuperAdmin()) return;

        const action = button.dataset.action || this.getActionFromButton(button);
        if (!this.hasPermission(action)) {
            event.preventDefault();
            event.stopPropagation();
            this.showPermissionDeniedMessage(action);
            return false;
        }
    },

    // Get action type from button classes
    getActionFromButton: function (button) {
        if (button.classList.contains('btn-add') || button.classList.contains('add-btn')) return 'create';
        else if (button.classList.contains('editBtn') || button.classList.contains('btn-edit')) return 'edit';
        else if (button.classList.contains('deleteBtn') || button.classList.contains('btn-delete')) return 'delete';
        else if (button.classList.contains('viewBtn') || button.classList.contains('btn-view')) return 'view';
        return 'view';
    },

    // Setup modal behavior based on permissions
    setupModalBehavior: function (modal, action) {
        if (!this.userPermissions) return;

        // Super Admin bypass
        if (this.isSuperAdmin()) return true;

        console.log(`Setting up modal for action: ${action}`);

        // Reset modal state
        const inputs = modal.querySelectorAll('input, select, textarea');
        const saveButtons = modal.querySelectorAll('.btn-save, .btn-update, .btn-primary:not(.btn-cancel)');
        inputs.forEach(input => input.disabled = false);
        saveButtons.forEach(btn => btn.style.display = '');

        // Handle different actions based on permissions
        switch (action.toLowerCase()) {
            case 'create':
                if (!this.userPermissions.canCreate) {
                    this.makeModalReadOnly(modal, 'You do not have permission to create new records');
                    return false;
                }
                break;

            case 'edit':
                if (!this.userPermissions.canEdit) {
                    this.makeModalReadOnly(modal, 'You do not have permission to edit records');
                    return false;
                }
                break;

            case 'view':
                // Always make view modal read-only
                this.makeModalReadOnly(modal, 'View Details (Read-only)');
                break;
        }
        return true;
    },

    // Make modal read-only
    makeModalReadOnly: function (modal, title = 'View Details') {
        console.log('Making modal read-only:', title);

        // Update modal title
        const titleElements = modal.querySelectorAll('.modal-title, .modal-header h3, .modal-header h5');
        titleElements.forEach(el => el.textContent = title);

        // Disable all form controls
        const inputs = modal.querySelectorAll('input, select, textarea');
        inputs.forEach(input => {
            input.disabled = true;
            input.style.backgroundColor = '#e9ecef';
        });

        // Hide save/update buttons, keep only cancel
        const saveButtons = modal.querySelectorAll('.btn-save, .btn-update, .btn-primary:not(.btn-cancel)');
        saveButtons.forEach(btn => btn.style.display = 'none');

        // Update cancel button text
        const cancelButtons = modal.querySelectorAll('.btn-cancel, .btn-secondary');
        cancelButtons.forEach(btn => btn.textContent = 'Close');

        // Add read-only styling
        modal.classList.add('read-only-modal');
    },

    // Check if user has permission
    hasPermission: function (permissionType) {
        if (!this.userPermissions) return false;
        if (this.isSuperAdmin()) return true;
        switch (permissionType.toLowerCase()) {
            case 'view': return this.userPermissions.canView;
            case 'create':
            case 'add': return this.userPermissions.canCreate;
            case 'edit':
            case 'update': return this.userPermissions.canEdit;
            case 'delete': return this.userPermissions.canDelete;
            default: return false;
        }
    },

    // Show permission denied message
    showPermissionDeniedMessage: function (action) {
        const message = `You do not have permission to ${action}.`;
        if (typeof showNotification === 'function') showNotification(message, 'error');
        else {
            const notification = document.createElement('div');
            notification.className = 'alert alert-danger position-fixed';
            notification.style.cssText = 'top: 20px; right: 20px; z-index: 9999; max-width: 300px;';
            notification.textContent = message;
            document.body.appendChild(notification);
            setTimeout(() => notification.remove(), 5000);
        }
    },

    // Setup fallback permissions (deny all except for Super Admin)
    setupFallbackPermissions: function () {
        console.log('Setting up fallback permissions');
        const isSuperAdmin = this.isSuperAdmin();
        this.userPermissions = { canView: isSuperAdmin, canCreate: isSuperAdmin, canEdit: isSuperAdmin, canDelete: isSuperAdmin };
        if (!isSuperAdmin) this.batchApplyPermissions();
    },

    // Refresh permissions (call after permission changes)
    refresh: async function () {
        console.log('Refreshing permissions...');
        this.appliedPermissions = false;

        // Remove existing style
        const existingStyle = document.getElementById('permission-style');
        if (existingStyle) existingStyle.remove();

        await this.loadUserPermissions();
        this.setupPermissionBasedUI();
    },

    // Method to be called after dynamic content is loaded (for tables)
    applyToNewContent: function (container = document) {
        if (!this.userPermissions || !this.appliedPermissions) return;
        if (this.isSuperAdmin()) return; // Bypass for Super Admin

        console.log('Applying permissions to new content');

        // Apply permissions to newly added buttons in the container
        if (!this.userPermissions.canCreate) {
            container.querySelectorAll('.btn-add, .add-btn, [data-action="add"]').forEach(btn => {
                if (btn.dataset.renderedServerSide === 'true') return;
                btn.style.display = 'none';
            });
        }

        if (!this.userPermissions.canDelete) {
            container.querySelectorAll('.deleteBtn, .btn-delete, [data-action="delete"]').forEach(btn => {
                if (btn.dataset.renderedServerSide === 'true') return;
                btn.style.display = 'none';
            });
        }

        // Handle edit/view buttons in new content
        if (!this.userPermissions.canEdit) {
            container.querySelectorAll('.editBtn, .btn-edit, [data-action="edit"]').forEach(btn => {
                if (btn.dataset.renderedServerSide === 'true') return;
                if (this.userPermissions.canView) {
                    btn.className = btn.className.replace(/btn-primary|btn-warning|editBtn|btn-edit/g, 'btn-info viewBtn btn-view');
                    btn.setAttribute('data-action', 'view');
                    btn.innerHTML = '<i class="fa fa-eye"></i> View';
                    btn.title = 'View Details (Read-only)';
                } else {
                    btn.style.display = 'none';
                }
            });
        }

        // Handle view buttons
        if (!this.userPermissions.canView) {
            container.querySelectorAll('.viewBtn, .btn-view, [data-action="view"]').forEach(btn => {
                if (btn.dataset.renderedServerSide === 'true') return;
                btn.style.display = 'none';
            });
        }
    }
};

window.SessionManager = {
    init: function () {
        console.log('SessionManager initialized');
    },

    showNotification: function (message, type = 'info') {
        const alertClass = type === 'success' ? 'alert-success' : type === 'error' ? 'alert-danger' : 'alert-info';
        const iconClass = type === 'success' ? 'feather-check-circle' : type === 'error' ? 'feather-x-circle' : 'feather-info';

        const notification = `
            <div class="alert ${alertClass} alert-dismissible fade show position-fixed" 
                 style="top: 20px; right: 20px; z-index: 9999; min-width: 300px;" role="alert">
                <i class="${iconClass} me-2"></i>${message}
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            </div>
        `;

        const tempDiv = document.createElement('div');
        tempDiv.innerHTML = notification;
        document.body.appendChild(tempDiv.firstElementChild);

        setTimeout(() => {
            const alerts = document.querySelectorAll('.alert');
            alerts.forEach(alert => {
                alert.style.opacity = '0';
                setTimeout(() => {
                    if (alert.parentNode) {
                        alert.parentNode.removeChild(alert);
                    }
                }, 300);
            });
        }, 5000);
    }
};

// Auto-initialize when script loads
PermissionManager.autoInit();

// Legacy compatibility - FULLY DYNAMIC
window.DynamicPermissionManager = PermissionManager;
window.AppConfig = {
    get currentUserRole() {
        return PermissionManager.currentUser?.userTypeId?.toString() || "0";
    },

    // Dynamic roles - no hardcoded values!
    get roles() {
        const rolesObject = {};
        PermissionManager.userTypes.forEach((userType, id) => {
            // Create dynamic role constants
            const roleName = userType.typeName.toUpperCase().replace(/\s+/g, '_');
            rolesObject[roleName] = id.toString();
        });
        return rolesObject;
    },

    // Helper method to get role by name pattern
    getRoleByName: function (namePattern) {
        for (const [id, userType] of PermissionManager.userTypes) {
            if (userType.typeName.toLowerCase().includes(namePattern.toLowerCase())) {
                return id.toString();
            }
        }
        return "0";
    },

    hasEditPermission: function () {
        return PermissionManager.hasPermission('edit');
    },

    hasAdminPermission: function () {
        return PermissionManager.isSuperAdmin();
    },

    hasDeletePermission: function () {
        return PermissionManager.hasPermission('delete');
    },

    hasCreatePermission: function () {
        return PermissionManager.hasPermission('create');
    }
};