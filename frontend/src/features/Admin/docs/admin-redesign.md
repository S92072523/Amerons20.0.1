# Super Admin Panel Redesign - Complete Specification

## Table of Contents
1. [Executive Summary](#executive-summary)
2. [Personas & Mode Model](#personas--mode-model)
3. [New Information Architecture](#new-information-architecture)
4. [Quick Actions Strategy](#quick-actions-strategy)
5. [Row Actions & Table Behavior](#row-actions--table-behavior)
6. [Column Visibility Strategy](#column-visibility-strategy)
7. [Non-Technical User Flows](#non-technical-user-flows)
8. [Visual Layout Recommendations](#visual-layout-recommendations)
9. [Implementation Guide](#implementation-guide)

---

## Executive Summary

### Problems Identified
1. **Too many sections** - 12 top-level sections overwhelming for non-technical users
2. **Inconsistent naming** - Technical jargon mixed with business terminology
3. **Too many quick actions** - 3-6 per sub-section creates decision fatigue
4. **Wrong audience** - Technical tools (outbox, error logs) visible to business users
5. **Missing tools** - Some diagnostic actions needed by technical users are missing
6. **Duplicate concepts** - Marketing/Segments appears in multiple places
7. **Row actions overkill** - Delete/Deactivate shown universally

### Solution
Implement a **two-mode system**:
- **Simple Mode** (default): Clean, business-focused view with 6 main sections
- **Advanced Mode**: Full technical access for developers/architects

---

## Personas & Mode Model

### Persona A: Non-Technical User (Simple Mode)
**Roles:** Operations, Business, Marketing, Owner

**Needs:**
- Add/edit products, promotions, customers
- View orders and fulfillment status
- See business KPIs and dashboards
- Manage marketing segments and campaigns

**Should NOT see:**
- Raw database tables, IDs, foreign keys
- Audit logs, error logs, performance events
- Outbox events, system health internals
- Technical configuration like roles/permissions

### Persona B: Technical User (Advanced Mode)
**Roles:** Developer, Architect, DevOps, Data Engineer

**Needs:**
- All Simple Mode capabilities PLUS:
- Full system/security administration
- Error and performance diagnostics
- Outbox monitoring and retry
- Audit log exploration
- Raw data exploration with all columns

### Mode Implementation

```typescript
type AdminMode = 'simple' | 'advanced';
type Audience = 'simple' | 'advanced' | 'both';

interface AdminModeState {
  mode: AdminMode;
  toggleMode: () => void;
  isAdvanced: boolean;
}
```

**Storage:** Persist mode in `localStorage` so technical users don't need to toggle every session.

**UI Location:** Mode toggle in top-right corner of TopBar or in user menu dropdown.

---

## New Information Architecture

### Simple Mode: 6 Sections

| # | Section | Icon | Description |
|---|---------|------|-------------|
| 1 | **Dashboard** | HiOutlineChartBar | Overview KPIs and business health |
| 2 | **Products & Catalog** | BsBoxes | Products, categories, collections |
| 3 | **Pricing & Promotions** | HiOutlineAdjustmentsVertical | Price lists, promotions, discounts |
| 4 | **Inventory & Locations** | HiOutlineCube | Stock, warehouses, stores |
| 5 | **Customers & Orders** | HiOutlineUsers | Customer accounts, orders, returns |
| 6 | **Marketing & Analytics** | BsGlobe2 | Segments, campaigns, KPIs |

### Advanced Mode: 4 Additional Sections

| # | Section | Icon | Description |
|---|---------|------|-------------|
| 7 | **Shipping & Logistics** | HiOutlineTruck | Carriers, shipments, exports |
| 8 | **Payments & Finance** | HiOutlineBanknotes | Transactions, gift cards, adjustments |
| 9 | **System & Security** | PiShieldCheckBold | Organizations, users, roles, permissions |
| 10 | **Operations & Health** | BsClipboardData | Outbox, audit logs, diagnostics |

---

## Complete ADMIN_SECTIONS Definition

```javascript
export const ADMIN_SECTIONS = [
  // ═══════════════════════════════════════════════════════════════════
  // SECTION 1: DASHBOARD (visible to both)
  // ═══════════════════════════════════════════════════════════════════
  {
    id: 'dashboard',
    label: 'Dashboard',
    schema: 'Overview',
    icon: 'HiOutlineChartBar',
    accent: '#7357ff',
    audience: 'both',
    description: 'Business overview, KPIs, and quick insights.',
    subSections: [
      {
        id: 'dashboard-overview',
        label: 'Overview',
        description: 'Key metrics and today\'s summary.',
        audience: 'both',
      },
      {
        id: 'dashboard-kpis',
        label: 'Daily KPIs',
        description: 'Revenue, orders, visitors by day.',
        audience: 'both',
      },
      {
        id: 'dashboard-health',
        label: 'System Health',
        description: 'Operational alerts and diagnostics.',
        audience: 'advanced',
      },
    ],
  },

  // ═══════════════════════════════════════════════════════════════════
  // SECTION 2: PRODUCTS & CATALOG (visible to both)
  // ═══════════════════════════════════════════════════════════════════
  {
    id: 'products',
    label: 'Products & Catalog',
    schema: 'Catalog',
    icon: 'BsBoxes',
    accent: '#4e8cff',
    audience: 'both',
    description: 'Manage your product catalog, categories, and content.',
    subSections: [
      {
        id: 'products-all',
        label: 'All Products',
        description: 'Browse, create, and edit products.',
        audience: 'both',
      },
      {
        id: 'products-categories',
        label: 'Categories & Departments',
        description: 'Organize products into categories.',
        audience: 'both',
      },
      {
        id: 'products-collections',
        label: 'Collections',
        description: 'Curated product collections.',
        audience: 'both',
      },
      {
        id: 'products-attributes',
        label: 'Attributes & Tags',
        description: 'Product attributes and tag definitions.',
        audience: 'advanced',
      },
      {
        id: 'products-suppliers',
        label: 'Suppliers',
        description: 'Product supplier relationships.',
        audience: 'advanced',
      },
    ],
  },

  // ═══════════════════════════════════════════════════════════════════
  // SECTION 3: PRICING & PROMOTIONS (visible to both)
  // ═══════════════════════════════════════════════════════════════════
  {
    id: 'pricing',
    label: 'Pricing & Promotions',
    schema: 'Pricing',
    icon: 'HiOutlineAdjustmentsVertical',
    accent: '#ffb347',
    audience: 'both',
    description: 'Set prices, create promotions, and manage discounts.',
    subSections: [
      {
        id: 'pricing-lists',
        label: 'Price Lists',
        description: 'Manage price lists by region and currency.',
        audience: 'both',
      },
      {
        id: 'pricing-promotions',
        label: 'Promotions',
        description: 'Create and manage promotional campaigns.',
        audience: 'both',
      },
      {
        id: 'pricing-items',
        label: 'Price List Items',
        description: 'Variant-level pricing details.',
        audience: 'advanced',
      },
      {
        id: 'pricing-tax',
        label: 'Tax Categories',
        description: 'Tax rules and category assignments.',
        audience: 'advanced',
      },
    ],
  },

  // ═══════════════════════════════════════════════════════════════════
  // SECTION 4: INVENTORY & LOCATIONS (visible to both)
  // ═══════════════════════════════════════════════════════════════════
  {
    id: 'inventory',
    label: 'Inventory & Locations',
    schema: 'Inventory, Stores',
    icon: 'HiOutlineCube',
    accent: '#32d583',
    audience: 'both',
    description: 'Track stock levels across warehouses and stores.',
    subSections: [
      {
        id: 'inventory-stock',
        label: 'Stock Levels',
        description: 'Current stock by product and location.',
        audience: 'both',
      },
      {
        id: 'inventory-warehouses',
        label: 'Warehouses',
        description: 'Warehouse locations and configuration.',
        audience: 'both',
      },
      {
        id: 'inventory-stores',
        label: 'Stores',
        description: 'Store locations and hours.',
        audience: 'both',
      },
      {
        id: 'inventory-lots',
        label: 'Lots & Batches',
        description: 'Lot tracking for regulated products.',
        audience: 'advanced',
      },
      {
        id: 'inventory-reservations',
        label: 'Reservations',
        description: 'Inventory reservations for orders.',
        audience: 'advanced',
      },
    ],
  },

  // ═══════════════════════════════════════════════════════════════════
  // SECTION 5: CUSTOMERS & ORDERS (visible to both)
  // ═══════════════════════════════════════════════════════════════════
  {
    id: 'customers',
    label: 'Customers & Orders',
    schema: 'Customers, Orders',
    icon: 'HiOutlineUsers',
    accent: '#00c6b6',
    audience: 'both',
    description: 'Manage customer accounts, orders, and returns.',
    subSections: [
      {
        id: 'customers-accounts',
        label: 'Customers',
        description: 'Customer profiles and account details.',
        audience: 'both',
      },
      {
        id: 'customers-orders',
        label: 'Orders',
        description: 'View and manage orders.',
        audience: 'both',
      },
      {
        id: 'customers-returns',
        label: 'Returns & Warranties',
        description: 'Handle returns and warranty claims.',
        audience: 'both',
      },
      {
        id: 'customers-carts',
        label: 'Active Carts',
        description: 'View active and abandoned carts.',
        audience: 'advanced',
      },
      {
        id: 'customers-addresses',
        label: 'Addresses',
        description: 'Customer address management.',
        audience: 'advanced',
      },
    ],
  },

  // ═══════════════════════════════════════════════════════════════════
  // SECTION 6: MARKETING & ANALYTICS (visible to both)
  // ═══════════════════════════════════════════════════════════════════
  {
    id: 'marketing',
    label: 'Marketing & Analytics',
    schema: 'Marketing, Analytics',
    icon: 'BsGlobe2',
    accent: '#f472b6',
    audience: 'both',
    description: 'Segments, campaigns, and performance analytics.',
    subSections: [
      {
        id: 'marketing-segments',
        label: 'Segments',
        description: 'Customer segments for targeting.',
        audience: 'both',
      },
      {
        id: 'marketing-subscriptions',
        label: 'Subscriptions',
        description: 'Marketing opt-ins by channel.',
        audience: 'both',
      },
      {
        id: 'marketing-kpis',
        label: 'Performance',
        description: 'Revenue and conversion KPIs.',
        audience: 'both',
      },
      {
        id: 'marketing-experiments',
        label: 'Experiments',
        description: 'A/B tests and experiment results.',
        audience: 'advanced',
      },
      {
        id: 'marketing-events',
        label: 'Event Analytics',
        description: 'Sessions, searches, and funnels.',
        audience: 'advanced',
      },
    ],
  },

  // ═══════════════════════════════════════════════════════════════════
  // SECTION 7: SHIPPING & LOGISTICS (advanced only)
  // ═══════════════════════════════════════════════════════════════════
  {
    id: 'shipping',
    label: 'Shipping & Logistics',
    schema: 'Shipping',
    icon: 'HiOutlineTruck',
    accent: '#00a3ff',
    audience: 'advanced',
    description: 'Carriers, shipments, and export documentation.',
    subSections: [
      {
        id: 'shipping-carriers',
        label: 'Carriers',
        description: 'Shipping carrier configuration.',
        audience: 'advanced',
      },
      {
        id: 'shipping-shipments',
        label: 'Shipments',
        description: 'Track and manage shipments.',
        audience: 'advanced',
      },
      {
        id: 'shipping-rates',
        label: 'Rate Quotes',
        description: 'Shipping rate quotes and charges.',
        audience: 'advanced',
      },
      {
        id: 'shipping-documents',
        label: 'Export Documents',
        description: 'Export docs and customs charges.',
        audience: 'advanced',
      },
    ],
  },

  // ═══════════════════════════════════════════════════════════════════
  // SECTION 8: PAYMENTS & FINANCE (advanced only)
  // ═══════════════════════════════════════════════════════════════════
  {
    id: 'payments',
    label: 'Payments & Finance',
    schema: 'Payments',
    icon: 'HiOutlineBanknotes',
    accent: '#16a34a',
    audience: 'advanced',
    description: 'Transactions, gift cards, and financial operations.',
    subSections: [
      {
        id: 'payments-transactions',
        label: 'Transactions',
        description: 'Payment authorizations and captures.',
        audience: 'advanced',
      },
      {
        id: 'payments-gift-cards',
        label: 'Gift Cards',
        description: 'Gift card management and balances.',
        audience: 'advanced',
      },
      {
        id: 'payments-adjustments',
        label: 'Adjustments',
        description: 'Manual adjustments and write-offs.',
        audience: 'advanced',
      },
    ],
  },

  // ═══════════════════════════════════════════════════════════════════
  // SECTION 9: SYSTEM & SECURITY (advanced only)
  // ═══════════════════════════════════════════════════════════════════
  {
    id: 'system',
    label: 'System & Security',
    schema: 'Security',
    icon: 'PiShieldCheckBold',
    accent: '#ff8a4a',
    audience: 'advanced',
    description: 'Organizations, users, roles, and access control.',
    subSections: [
      {
        id: 'system-organizations',
        label: 'Organizations',
        description: 'Manage organizations and tenants.',
        audience: 'advanced',
      },
      {
        id: 'system-users',
        label: 'Users',
        description: 'Internal user management.',
        audience: 'advanced',
      },
      {
        id: 'system-roles',
        label: 'Roles & Permissions',
        description: 'Role-based access control.',
        audience: 'advanced',
      },
      {
        id: 'system-audit',
        label: 'Audit Logs',
        description: 'Entity change history.',
        audience: 'advanced',
      },
    ],
  },

  // ═══════════════════════════════════════════════════════════════════
  // SECTION 10: OPERATIONS & HEALTH (advanced only)
  // ═══════════════════════════════════════════════════════════════════
  {
    id: 'operations',
    label: 'Operations & Health',
    schema: 'Operations',
    icon: 'BsClipboardData',
    accent: '#0ea5e9',
    audience: 'advanced',
    description: 'System health, outbox, errors, and diagnostics.',
    subSections: [
      {
        id: 'operations-outbox',
        label: 'Outbox Events',
        description: 'Integration event queue monitoring.',
        audience: 'advanced',
      },
      {
        id: 'operations-errors',
        label: 'Error Logs',
        description: 'Application error events.',
        audience: 'advanced',
      },
      {
        id: 'operations-performance',
        label: 'Performance',
        description: 'Page load and API performance.',
        audience: 'advanced',
      },
      {
        id: 'operations-recalls',
        label: 'Product Recalls',
        description: 'Manage product recall campaigns.',
        audience: 'advanced',
      },
      {
        id: 'operations-docs',
        label: 'Runbooks & Docs',
        description: 'Operational documentation.',
        audience: 'advanced',
      },
    ],
  },
];
```

---

## Quick Actions Strategy

### Principles
1. **Maximum 3 quick actions per sub-section** - Reduces decision fatigue
2. **Action-oriented labels** - Start with verb ("Create", "View", "Manage")
3. **Clear audience tagging** - Hide technical actions in Simple Mode
4. **Remove noise** - Only include frequently-used actions

### Quick Actions by Sub-Section

```javascript
export const contextualQuickActions = {
  // ═══════════════════════════════════════════════════════════════════
  // DASHBOARD
  // ═══════════════════════════════════════════════════════════════════
  'dashboard-overview': [
    { id: 'view-daily-summary', label: 'Today\'s Summary', intent: 'list', audience: 'both' },
  ],
  'dashboard-kpis': [
    { id: 'view-kpis', label: 'View KPI Trends', intent: 'list', audience: 'both' },
    { id: 'export-kpis', label: 'Export Report', intent: 'export', audience: 'both' },
  ],
  'dashboard-health': [
    { id: 'view-alerts', label: 'Active Alerts', intent: 'diagnose', audience: 'advanced' },
    { id: 'view-errors', label: 'Recent Errors', intent: 'diagnose', audience: 'advanced' },
  ],

  // ═══════════════════════════════════════════════════════════════════
  // PRODUCTS & CATALOG
  // ═══════════════════════════════════════════════════════════════════
  'products-all': [
    { id: 'create-product', label: 'Create Product', intent: 'create', audience: 'both' },
    { id: 'bulk-import', label: 'Bulk Import', intent: 'bulk', audience: 'advanced' },
  ],
  'products-categories': [
    { id: 'create-category', label: 'Create Category', intent: 'create', audience: 'both' },
    { id: 'manage-hierarchy', label: 'Manage Hierarchy', intent: 'list', audience: 'both' },
  ],
  'products-collections': [
    { id: 'create-collection', label: 'Create Collection', intent: 'create', audience: 'both' },
  ],
  'products-attributes': [
    { id: 'create-attribute', label: 'Create Attribute', intent: 'create', audience: 'advanced' },
    { id: 'bulk-edit-values', label: 'Bulk Edit Values', intent: 'bulk', audience: 'advanced' },
  ],
  'products-suppliers': [
    { id: 'add-supplier', label: 'Add Supplier', intent: 'create', audience: 'advanced' },
  ],

  // ═══════════════════════════════════════════════════════════════════
  // PRICING & PROMOTIONS
  // ═══════════════════════════════════════════════════════════════════
  'pricing-lists': [
    { id: 'create-price-list', label: 'Create Price List', intent: 'create', audience: 'both' },
  ],
  'pricing-promotions': [
    { id: 'create-promotion', label: 'Create Promotion', intent: 'create', audience: 'both' },
    { id: 'view-active', label: 'Active Promotions', intent: 'list', audience: 'both' },
  ],
  'pricing-items': [
    { id: 'bulk-price-update', label: 'Bulk Update Prices', intent: 'bulk', audience: 'advanced' },
    { id: 'find-missing', label: 'Find Missing Prices', intent: 'diagnose', audience: 'advanced' },
  ],
  'pricing-tax': [
    { id: 'create-tax-category', label: 'Create Tax Category', intent: 'create', audience: 'advanced' },
  ],

  // ═══════════════════════════════════════════════════════════════════
  // INVENTORY & LOCATIONS
  // ═══════════════════════════════════════════════════════════════════
  'inventory-stock': [
    { id: 'view-low-stock', label: 'Low Stock Items', intent: 'diagnose', audience: 'both' },
    { id: 'adjust-stock', label: 'Adjust Stock', intent: 'other', audience: 'advanced' },
  ],
  'inventory-warehouses': [
    { id: 'create-warehouse', label: 'Create Warehouse', intent: 'create', audience: 'advanced' },
  ],
  'inventory-stores': [
    { id: 'create-store', label: 'Create Store', intent: 'create', audience: 'both' },
    { id: 'manage-hours', label: 'Manage Hours', intent: 'list', audience: 'both' },
  ],
  'inventory-lots': [
    { id: 'view-lots', label: 'View All Lots', intent: 'list', audience: 'advanced' },
    { id: 'expiring-lots', label: 'Expiring Soon', intent: 'diagnose', audience: 'advanced' },
  ],
  'inventory-reservations': [
    { id: 'view-reservations', label: 'Active Reservations', intent: 'list', audience: 'advanced' },
  ],

  // ═══════════════════════════════════════════════════════════════════
  // CUSTOMERS & ORDERS
  // ═══════════════════════════════════════════════════════════════════
  'customers-accounts': [
    { id: 'create-customer', label: 'Create Customer', intent: 'create', audience: 'both' },
    { id: 'search-customers', label: 'Search Customers', intent: 'list', audience: 'both' },
  ],
  'customers-orders': [
    { id: 'search-orders', label: 'Search Orders', intent: 'list', audience: 'both' },
    { id: 'pending-orders', label: 'Pending Orders', intent: 'list', audience: 'both' },
  ],
  'customers-returns': [
    { id: 'pending-returns', label: 'Pending Returns', intent: 'list', audience: 'both' },
    { id: 'create-return', label: 'Create Return', intent: 'create', audience: 'both' },
  ],
  'customers-carts': [
    { id: 'abandoned-carts', label: 'Abandoned Carts', intent: 'diagnose', audience: 'advanced' },
  ],
  'customers-addresses': [
    { id: 'search-addresses', label: 'Search Addresses', intent: 'list', audience: 'advanced' },
  ],

  // ═══════════════════════════════════════════════════════════════════
  // MARKETING & ANALYTICS
  // ═══════════════════════════════════════════════════════════════════
  'marketing-segments': [
    { id: 'create-segment', label: 'Create Segment', intent: 'create', audience: 'both' },
    { id: 'view-performance', label: 'Segment Performance', intent: 'diagnose', audience: 'both' },
  ],
  'marketing-subscriptions': [
    { id: 'subscription-stats', label: 'Subscription Stats', intent: 'diagnose', audience: 'both' },
  ],
  'marketing-kpis': [
    { id: 'view-funnel', label: 'Conversion Funnel', intent: 'diagnose', audience: 'both' },
    { id: 'export-report', label: 'Export Report', intent: 'export', audience: 'both' },
  ],
  'marketing-experiments': [
    { id: 'create-experiment', label: 'Create Experiment', intent: 'create', audience: 'advanced' },
    { id: 'view-results', label: 'View Results', intent: 'list', audience: 'advanced' },
  ],
  'marketing-events': [
    { id: 'session-explorer', label: 'Session Explorer', intent: 'list', audience: 'advanced' },
    { id: 'search-analytics', label: 'Search Analytics', intent: 'list', audience: 'advanced' },
  ],

  // ═══════════════════════════════════════════════════════════════════
  // SHIPPING & LOGISTICS (advanced only)
  // ═══════════════════════════════════════════════════════════════════
  'shipping-carriers': [
    { id: 'add-carrier', label: 'Add Carrier', intent: 'create', audience: 'advanced' },
  ],
  'shipping-shipments': [
    { id: 'create-shipment', label: 'Create Shipment', intent: 'create', audience: 'advanced' },
    { id: 'track-shipments', label: 'Track Shipments', intent: 'list', audience: 'advanced' },
  ],
  'shipping-rates': [
    { id: 'view-quotes', label: 'View Rate Quotes', intent: 'list', audience: 'advanced' },
  ],
  'shipping-documents': [
    { id: 'manage-documents', label: 'Export Documents', intent: 'list', audience: 'advanced' },
  ],

  // ═══════════════════════════════════════════════════════════════════
  // PAYMENTS & FINANCE (advanced only)
  // ═══════════════════════════════════════════════════════════════════
  'payments-transactions': [
    { id: 'failed-payments', label: 'Failed Payments', intent: 'diagnose', audience: 'advanced' },
    { id: 'view-all', label: 'All Transactions', intent: 'list', audience: 'advanced' },
  ],
  'payments-gift-cards': [
    { id: 'create-gift-card', label: 'Create Gift Card', intent: 'create', audience: 'advanced' },
    { id: 'adjust-balance', label: 'Adjust Balance', intent: 'other', audience: 'advanced' },
  ],
  'payments-adjustments': [
    { id: 'create-adjustment', label: 'Create Adjustment', intent: 'create', audience: 'advanced' },
  ],

  // ═══════════════════════════════════════════════════════════════════
  // SYSTEM & SECURITY (advanced only)
  // ═══════════════════════════════════════════════════════════════════
  'system-organizations': [
    { id: 'create-org', label: 'Create Organization', intent: 'create', audience: 'advanced' },
  ],
  'system-users': [
    { id: 'create-user', label: 'Create User', intent: 'create', audience: 'advanced' },
    { id: 'inactive-users', label: 'Inactive Users', intent: 'list', audience: 'advanced' },
  ],
  'system-roles': [
    { id: 'create-role', label: 'Create Role', intent: 'create', audience: 'advanced' },
    { id: 'assign-permissions', label: 'Assign Permissions', intent: 'bulk', audience: 'advanced' },
  ],
  'system-audit': [
    { id: 'search-logs', label: 'Search Logs', intent: 'list', audience: 'advanced' },
    { id: 'export-logs', label: 'Export Logs', intent: 'export', audience: 'advanced' },
  ],

  // ═══════════════════════════════════════════════════════════════════
  // OPERATIONS & HEALTH (advanced only)
  // ═══════════════════════════════════════════════════════════════════
  'operations-outbox': [
    { id: 'unprocessed', label: 'Unprocessed Events', intent: 'diagnose', audience: 'advanced' },
    { id: 'retry-failed', label: 'Retry Failed', intent: 'other', audience: 'advanced' },
  ],
  'operations-errors': [
    { id: 'critical-errors', label: 'Critical Errors', intent: 'diagnose', audience: 'advanced' },
    { id: 'error-trends', label: 'Error Trends', intent: 'diagnose', audience: 'advanced' },
  ],
  'operations-performance': [
    { id: 'slow-pages', label: 'Slow Pages', intent: 'diagnose', audience: 'advanced' },
    { id: 'api-latency', label: 'API Latency', intent: 'diagnose', audience: 'advanced' },
  ],
  'operations-recalls': [
    { id: 'create-recall', label: 'Create Recall', intent: 'create', audience: 'advanced' },
    { id: 'impacted-shipments', label: 'Impacted Shipments', intent: 'diagnose', audience: 'advanced' },
  ],
  'operations-docs': [
    { id: 'add-document', label: 'Add Document', intent: 'create', audience: 'advanced' },
  ],
};
```

---

## Row Actions & Table Behavior

### Principles
1. **Safe actions in Simple Mode** - Only View, Edit, and soft-deactivate
2. **Full control in Advanced Mode** - Add Delete, Retry, Force actions
3. **Contextual actions** - Different entities need different actions
4. **Confirmation dialogs** - Always for destructive actions

### Row Actions by Sub-Section

```javascript
export const rowActionsBySubSection = {
  // ═══════════════════════════════════════════════════════════════════
  // PRODUCTS
  // ═══════════════════════════════════════════════════════════════════
  'products-all': {
    simple: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
    ],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
      { id: 'duplicate', label: 'Duplicate', tone: 'secondary' },
      { id: 'deactivate', label: 'Deactivate', tone: 'warning' },
      { id: 'delete', label: 'Delete', tone: 'danger' },
    ],
  },
  'products-categories': {
    simple: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
    ],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
      { id: 'delete', label: 'Delete', tone: 'danger' },
    ],
  },

  // ═══════════════════════════════════════════════════════════════════
  // CUSTOMERS & ORDERS
  // ═══════════════════════════════════════════════════════════════════
  'customers-accounts': {
    simple: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
    ],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
      { id: 'adjust-loyalty', label: 'Adjust Loyalty', tone: 'secondary' },
      { id: 'deactivate', label: 'Deactivate', tone: 'warning' },
      { id: 'delete', label: 'Delete', tone: 'danger' },
    ],
  },
  'customers-orders': {
    simple: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'track', label: 'Track', tone: 'primary' },
    ],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
      { id: 'track', label: 'Track', tone: 'secondary' },
      { id: 'cancel', label: 'Cancel', tone: 'danger' },
    ],
  },

  // ═══════════════════════════════════════════════════════════════════
  // OPERATIONS (advanced only, but still define both)
  // ═══════════════════════════════════════════════════════════════════
  'operations-outbox': {
    simple: [],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'retry', label: 'Retry', tone: 'primary' },
      { id: 'skip', label: 'Skip', tone: 'warning' },
    ],
  },
  'operations-errors': {
    simple: [],
    advanced: [
      { id: 'view', label: 'View Details', tone: 'primary' },
      { id: 'acknowledge', label: 'Acknowledge', tone: 'secondary' },
    ],
  },

  // Default for all other sections
  '_default': {
    simple: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
    ],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
      { id: 'deactivate', label: 'Deactivate', tone: 'warning' },
      { id: 'delete', label: 'Delete', tone: 'danger' },
    ],
  },
};
```

---

## Column Visibility Strategy

### Principles
1. **Simple Mode hides technical columns** - No IDs, foreign keys, timestamps
2. **Advanced Mode shows all columns** - Full data explorer capability
3. **Always show IsActive toggle** - Both modes can see active status

### Column Definitions

```javascript
export const columnConfigBySubSection = {
  'products-all': {
    simple: [
      { key: 'name', label: 'Product Name' },
      { key: 'sku', label: 'SKU' },
      { key: 'category', label: 'Category' },
      { key: 'price', label: 'Price' },
      { key: 'stock', label: 'Stock' },
      { key: 'isActive', label: 'Status' },
    ],
    advanced: [
      { key: 'productId', label: 'Product ID' },
      { key: 'name', label: 'Name' },
      { key: 'slug', label: 'Slug' },
      { key: 'sku', label: 'SKU' },
      { key: 'categoryId', label: 'Category ID' },
      { key: 'category', label: 'Category' },
      { key: 'taxCategoryId', label: 'Tax Category ID' },
      { key: 'price', label: 'Price' },
      { key: 'compareAtPrice', label: 'Compare At' },
      { key: 'stock', label: 'Stock' },
      { key: 'organizationId', label: 'Org ID' },
      { key: 'createdAt', label: 'Created' },
      { key: 'updatedAt', label: 'Updated' },
      { key: 'isActive', label: 'Active' },
    ],
  },

  'customers-orders': {
    simple: [
      { key: 'orderNumber', label: 'Order #' },
      { key: 'customerName', label: 'Customer' },
      { key: 'status', label: 'Status' },
      { key: 'total', label: 'Total' },
      { key: 'date', label: 'Date' },
    ],
    advanced: [
      { key: 'orderId', label: 'Order ID' },
      { key: 'orderNumber', label: 'Order #' },
      { key: 'customerId', label: 'Customer ID' },
      { key: 'customerName', label: 'Customer' },
      { key: 'status', label: 'Status' },
      { key: 'subtotal', label: 'Subtotal' },
      { key: 'tax', label: 'Tax' },
      { key: 'shipping', label: 'Shipping' },
      { key: 'total', label: 'Total' },
      { key: 'currency', label: 'Currency' },
      { key: 'channel', label: 'Channel' },
      { key: 'createdAt', label: 'Created' },
      { key: 'updatedAt', label: 'Updated' },
      { key: 'isActive', label: 'Active' },
    ],
  },

  // Add more as needed...
};
```

---

## Non-Technical User Flows

### Flow 1: Create Product

```
┌─────────────────────────────────────────────────────────────────┐
│                      CREATE PRODUCT                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  Basic Information                                               │
│  ───────────────────                                            │
│  Product Name:      [________________________]                   │
│  SKU:               [________________________]                   │
│  Description:       [________________________]                   │
│                     [________________________]                   │
│                                                                  │
│  Organization / Brand                                            │
│  ────────────────────                                           │
│  Organization:      [Select Organization    ▼] [+ New]           │
│                                                                  │
│  Classification                                                  │
│  ──────────────                                                 │
│  Department:        [Select Department      ▼] [+ New]           │
│  Category:          [Select Category        ▼] [+ New]           │
│  Product Type:      [Select Type            ▼] [+ New]           │
│  Tax Category:      [Select Tax Category    ▼] [+ New]           │
│                                                                  │
│  Pricing                                                         │
│  ───────                                                        │
│  Base Price:        [________] Currency: [USD ▼]                 │
│  Compare At:        [________] (optional)                        │
│                                                                  │
│  Inventory                                                       │
│  ─────────                                                      │
│  Track Inventory:   [✓]                                         │
│  Initial Stock:     [________]                                   │
│                                                                  │
│              [Cancel]                    [Save Product]          │
└─────────────────────────────────────────────────────────────────┘
```

**Inline Create Modal (e.g., "+ New Organization"):**

```
┌────────────────────────────────────────┐
│          CREATE ORGANIZATION           │
├────────────────────────────────────────┤
│                                        │
│  Name:         [____________________]  │
│  Type:         [Brand           ▼  ]   │
│  Country:      [United States   ▼  ]   │
│                                        │
│       [Cancel]        [Create]         │
└────────────────────────────────────────┘
```

**Form Field Config:**

```javascript
export const productFormConfig = {
  sections: [
    {
      title: 'Basic Information',
      fields: [
        { name: 'name', label: 'Product Name', type: 'text', required: true },
        { name: 'sku', label: 'SKU', type: 'text', required: true },
        { name: 'description', label: 'Description', type: 'textarea' },
      ],
    },
    {
      title: 'Organization',
      fields: [
        {
          name: 'organizationId',
          label: 'Organization',
          type: 'lookup',
          entity: 'organization',
          endpoint: '/api/organizations',
          displayField: 'displayName',
          valueField: 'organizationId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'displayName', label: 'Name', type: 'text', required: true },
            { name: 'organizationType', label: 'Type', type: 'select', options: ['Brand', 'Vendor', 'Supplier'] },
            { name: 'countryCode', label: 'Country', type: 'countrySelect' },
          ],
        },
      ],
    },
    {
      title: 'Classification',
      fields: [
        {
          name: 'departmentId',
          label: 'Department',
          type: 'lookup',
          entity: 'department',
          endpoint: '/api/departments-catalog',
          displayField: 'name',
          valueField: 'departmentId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'name', label: 'Name', type: 'text', required: true },
            { name: 'slug', label: 'Slug', type: 'text', required: true },
          ],
        },
        {
          name: 'categoryId',
          label: 'Category',
          type: 'lookup',
          entity: 'category',
          endpoint: '/api/categories',
          displayField: 'name',
          valueField: 'categoryId',
          dependsOn: 'departmentId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'name', label: 'Name', type: 'text', required: true },
            { name: 'slug', label: 'Slug', type: 'text', required: true },
          ],
        },
        {
          name: 'taxCategoryId',
          label: 'Tax Category',
          type: 'lookup',
          entity: 'taxCategory',
          endpoint: '/api/tax-categories',
          displayField: 'name',
          valueField: 'taxCategoryId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'name', label: 'Name', type: 'text', required: true },
            { name: 'code', label: 'Code', type: 'text', required: true },
          ],
        },
      ],
    },
    {
      title: 'Pricing',
      fields: [
        { name: 'basePrice', label: 'Base Price', type: 'currency', required: true },
        { name: 'compareAtPrice', label: 'Compare At Price', type: 'currency' },
        { name: 'currencyCode', label: 'Currency', type: 'currencySelect', default: 'USD' },
      ],
    },
  ],
};
```

### Flow 2: Create Promotion

```javascript
export const promotionFormConfig = {
  sections: [
    {
      title: 'Promotion Details',
      fields: [
        { name: 'name', label: 'Promotion Name', type: 'text', required: true },
        { name: 'code', label: 'Promo Code', type: 'text' },
        { name: 'discountType', label: 'Discount Type', type: 'select', options: ['Percentage', 'Fixed Amount', 'BOGO'] },
        { name: 'discountValue', label: 'Discount Value', type: 'number', required: true },
      ],
    },
    {
      title: 'Validity',
      fields: [
        { name: 'startDate', label: 'Start Date', type: 'datetime', required: true },
        { name: 'endDate', label: 'End Date', type: 'datetime', required: true },
      ],
    },
    {
      title: 'Targeting',
      fields: [
        {
          name: 'segmentIds',
          label: 'Customer Segments',
          type: 'multiLookup',
          entity: 'segment',
          endpoint: '/api/customer-segments',
          displayField: 'name',
          valueField: 'customerSegmentId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'name', label: 'Segment Name', type: 'text', required: true },
            { name: 'code', label: 'Code', type: 'text', required: true },
          ],
        },
        {
          name: 'collectionIds',
          label: 'Collections',
          type: 'multiLookup',
          entity: 'collection',
          endpoint: '/api/collections',
          displayField: 'name',
          valueField: 'collectionId',
          allowInlineCreate: true,
        },
      ],
    },
  ],
};
```

### Flow 3: Create Customer

```javascript
export const customerFormConfig = {
  sections: [
    {
      title: 'Customer Information',
      fields: [
        { name: 'firstName', label: 'First Name', type: 'text', required: true },
        { name: 'lastName', label: 'Last Name', type: 'text', required: true },
        { name: 'email', label: 'Email', type: 'email', required: true },
        { name: 'phone', label: 'Phone', type: 'phone' },
      ],
    },
    {
      title: 'Account Settings',
      fields: [
        { name: 'loyaltyTier', label: 'Loyalty Tier', type: 'select', options: ['Bronze', 'Silver', 'Gold', 'Platinum'] },
        { name: 'isB2B', label: 'B2B Customer', type: 'checkbox' },
      ],
    },
    {
      title: 'Default Address',
      fields: [
        { name: 'address.street', label: 'Street Address', type: 'text' },
        { name: 'address.city', label: 'City', type: 'text' },
        { name: 'address.state', label: 'State/Province', type: 'text' },
        { name: 'address.postalCode', label: 'Postal Code', type: 'text' },
        { name: 'address.country', label: 'Country', type: 'countrySelect' },
      ],
    },
    {
      title: 'Segmentation',
      fields: [
        {
          name: 'segmentIds',
          label: 'Assign to Segments',
          type: 'multiLookup',
          entity: 'segment',
          endpoint: '/api/customer-segments',
          displayField: 'name',
          valueField: 'customerSegmentId',
          allowInlineCreate: true,
        },
      ],
    },
  ],
};
```

---

## Visual Layout Recommendations

### Inspired by Reference (SugarCRM-style)

Based on the reference screenshot, here are layout improvements:

1. **Cleaner Sidebar**
   - Larger touch targets (48px height)
   - Single-level navigation (no nested sections visible by default)
   - Clear icons with labels
   - Mode toggle at bottom

2. **Top Bar Improvements**
   - Breadcrumb trail: Dashboard > Products > All Products
   - Search is prominent but not overwhelming
   - Quick actions as icon buttons with tooltips (not chips)
   - Export actions (PDF, Excel, Print) grouped together

3. **Content Area**
   - Summary cards at top (count, active, alerts)
   - Primary CTA (Create) is prominent button
   - Table with cleaner spacing
   - Pagination controls

### Suggested Layout Structure

```
┌─────────────────────────────────────────────────────────────────────────────┐
│ ┌──────────┐ ┌────────────────────────────────────────────────────────────┐ │
│ │ SIDEBAR  │ │ HEADER                                                     │ │
│ │          │ │ ┌─────────────────────────────────────────────────────────┐ │ │
│ │ [Logo]   │ │ │ Dashboard > Products > All Products        [🔍] [👤] [⚙] │ │ │
│ │          │ │ └─────────────────────────────────────────────────────────┘ │ │
│ │ ────────── │ ├────────────────────────────────────────────────────────────┤ │
│ │ Dashboard │ │ CONTENT                                                    │ │
│ │ Products │ │ ┌─────────────────────────────────────────────────────────┐ │ │
│ │ Pricing  │ │ │ ALL PRODUCTS                    [Create Product]        │ │ │
│ │ Inventory│ │ │ 1,234 products • 1,102 active                           │ │ │
│ │ Customers│ │ ├─────────────────────────────────────────────────────────┤ │ │
│ │ Marketing│ │ │ [🔍 Search products...]  [Filters ▼]  [PDF][XLS][🖨]    │ │ │
│ │ ────────── │ │ ─────────────────────────────────────────────────────── │ │ │
│ │ Shipping │ │ │ Name         | SKU    | Category | Price | Status | ⋮  │ │ │
│ │ Payments │ │ │ ─────────────────────────────────────────────────────── │ │ │
│ │ System   │ │ │ Product A    | SKU001 | Home     | $299  | Active | ⋮  │ │ │
│ │ Operatns │ │ │ Product B    | SKU002 | Kitchen  | $149  | Active | ⋮  │ │ │
│ │ ────────── │ │ Product C    | SKU003 | Garden   | $89   | Draft  | ⋮  │ │ │
│ │ [🔧 Adv] │ │ │ ...                                                     │ │ │
│ └──────────┘ │ │ ─────────────────────────────────────────────────────── │ │ │
│              │ │ [◀ Prev]  Page 1 of 62  [Next ▶]                        │ │ │
│              │ └─────────────────────────────────────────────────────────┘ │ │
│              └────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────────────┘
```

---

## Implementation Guide

### Step 1: Create Mode Context

```javascript
// context/AdminModeContext.jsx
import { createContext, useContext, useState, useEffect } from 'react';

const AdminModeContext = createContext();

export const AdminModeProvider = ({ children }) => {
  const [mode, setMode] = useState(() => {
    return localStorage.getItem('adminMode') || 'simple';
  });

  useEffect(() => {
    localStorage.setItem('adminMode', mode);
  }, [mode]);

  const toggleMode = () => {
    setMode(prev => prev === 'simple' ? 'advanced' : 'simple');
  };

  return (
    <AdminModeContext.Provider value={{ mode, toggleMode, isAdvanced: mode === 'advanced' }}>
      {children}
    </AdminModeContext.Provider>
  );
};

export const useAdminMode = () => useContext(AdminModeContext);
```

### Step 2: Update useAdminSections Hook

```javascript
// hooks/useAdminSections.js
import { useMemo } from 'react';
import { ADMIN_SECTIONS } from '../config/adminConfig';
import { useAdminMode } from '../context/AdminModeContext';

export const useAdminSections = (activeSectionId) => {
  const { mode, isAdvanced } = useAdminMode();

  const filteredSections = useMemo(() => {
    return ADMIN_SECTIONS
      .filter(section => section.audience === 'both' || section.audience === mode)
      .map(section => ({
        ...section,
        subSections: section.subSections.filter(
          sub => sub.audience === 'both' || sub.audience === mode
        ),
      }));
  }, [mode]);

  const activeSection = useMemo(() => {
    return filteredSections.find(s => s.id === activeSectionId) || filteredSections[0];
  }, [filteredSections, activeSectionId]);

  return {
    sections: filteredSections,
    activeSection,
    mode,
    isAdvanced,
  };
};
```

### Step 3: Filter Quick Actions

```javascript
// In TopBar.jsx or a hook
const filteredQuickActions = useMemo(() => {
  const actions = contextualQuickActions[activeSubSection?.id] || [];
  return actions.filter(action => 
    action.audience === 'both' || action.audience === mode
  );
}, [activeSubSection, mode]);
```

### Step 4: Filter Row Actions

```javascript
// In DataTable or SectionSummary
const getRowActions = (subSectionId, mode) => {
  const config = rowActionsBySubSection[subSectionId] || rowActionsBySubSection['_default'];
  return config[mode] || config.simple;
};
```

### Step 5: Filter Columns

```javascript
// When fetching data, apply column filter
const getVisibleColumns = (subSectionId, allColumns, mode) => {
  const config = columnConfigBySubSection[subSectionId];
  if (!config) return allColumns; // Use API columns if no config
  return config[mode] || config.simple;
};
```

---

## Endpoint Mappings (Simplified)

```javascript
export const endpointsBySubSection = {
  // Dashboard
  'dashboard-overview': '/api/daily-kpi-snapshots',
  'dashboard-kpis': '/api/daily-kpi-snapshots',
  'dashboard-health': '/api/error-events',

  // Products
  'products-all': '/api/products',
  'products-categories': '/api/categories',
  'products-collections': '/api/collections',
  'products-attributes': '/api/product-attribute-definitions',
  'products-suppliers': '/api/product-suppliers',

  // Pricing
  'pricing-lists': '/api/price-lists',
  'pricing-promotions': '/api/promotions',
  'pricing-items': '/api/price-list-items',
  'pricing-tax': '/api/tax-categories',

  // Inventory
  'inventory-stock': '/api/stock-items',
  'inventory-warehouses': '/api/warehouses',
  'inventory-stores': '/api/store-locations',
  'inventory-lots': '/api/lots',
  'inventory-reservations': '/api/inventory-reservations',

  // Customers
  'customers-accounts': '/api/customer-accounts',
  'customers-orders': '/api/orders',
  'customers-returns': '/api/return-requests',
  'customers-carts': '/api/carts',
  'customers-addresses': '/api/customer-addresses',

  // Marketing
  'marketing-segments': '/api/customer-segments',
  'marketing-subscriptions': '/api/customer-subscriptions',
  'marketing-kpis': '/api/daily-kpi-snapshots',
  'marketing-experiments': '/api/experiments',
  'marketing-events': '/api/sessions',

  // Shipping (advanced)
  'shipping-carriers': '/api/shipping-carriers',
  'shipping-shipments': '/api/shipments',
  'shipping-rates': '/api/shipping-rate-quotes',
  'shipping-documents': '/api/shipment-export-documents',

  // Payments (advanced)
  'payments-transactions': '/api/payment-transactions',
  'payments-gift-cards': '/api/gift-cards',
  'payments-adjustments': '/api/payment-transactions', // Same endpoint, filtered

  // System (advanced)
  'system-organizations': '/api/organizations',
  'system-users': '/api/users',
  'system-roles': '/api/roles',
  'system-audit': '/api/audit-logs',

  // Operations (advanced)
  'operations-outbox': '/api/outbox-events',
  'operations-errors': '/api/error-events',
  'operations-performance': '/api/performance-events',
  'operations-recalls': '/api/product-recalls',
  'operations-docs': '/api/document-links',
};
```

---

## Summary

This redesign:

1. ✅ **Reduces cognitive load** - 6 sections in Simple Mode vs 12 currently
2. ✅ **Clears persona separation** - Non-technical users see clean business view
3. ✅ **Simplifies quick actions** - Max 3 per sub-section with clear labels
4. ✅ **Protects from dangerous actions** - Delete hidden in Simple Mode
5. ✅ **Hides technical complexity** - No IDs/foreign keys for business users
6. ✅ **Enables inline entity creation** - No navigation away from forms
7. ✅ **Provides full power for advanced users** - Toggle to unlock everything

The implementation requires updating:
- `adminConfig.js` - New unified configuration
- `AdminModeContext.jsx` - Mode state management
- `useAdminSections.js` - Filtered sections based on mode
- `TopBar.jsx` - Mode toggle + filtered quick actions
- `SectionSummary.jsx` - Mode-aware row actions + Add modal
- `DataTable.jsx` - Mode-aware columns
- `Sidebar.jsx` - Filtered sections
