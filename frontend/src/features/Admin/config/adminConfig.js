// config/adminConfig.js
// Unified configuration for Super Admin panel with audience-based filtering
// Mode: 'simple' (non-technical) | 'advanced' (technical)

import {
  HiOutlineChartBar,
  HiOutlineCube,
  HiOutlineUsers,
  HiOutlineAdjustmentsVertical,
  HiOutlineTruck,
  HiOutlineBanknotes,
} from 'react-icons/hi2';
import { PiShieldCheckBold } from 'react-icons/pi';
import { BsClipboardData, BsGlobe2, BsBoxes } from 'react-icons/bs';

// ═══════════════════════════════════════════════════════════════════════════
// ADMIN SECTIONS - Main navigation with audience filtering
// ═══════════════════════════════════════════════════════════════════════════
const ADMIN_SECTIONS = [
  // ─────────────────────────────────────────────────────────────────────────
  // SECTION 1: DASHBOARD (visible to both)
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'dashboard',
    label: 'Dashboard',
    schema: 'Overview',
    icon: HiOutlineChartBar,
    accent: '#7357ff',
    audience: 'both',
    description: 'Business overview, KPIs, and quick insights.',
    subSections: [
      {
        id: 'dashboard-overview',
        label: 'Overview',
        description: "Key metrics and today's summary.",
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

  // ─────────────────────────────────────────────────────────────────────────
  // SECTION 2: PRODUCTS & CATALOG (visible to both)
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'products',
    label: 'Products & Catalog',
    schema: 'Catalog',
    icon: BsBoxes,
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
        label: 'Categories',
        description: 'Departments and category hierarchy.',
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
        id: 'products-media',
        label: 'Media',
        description: 'Product images and media assets.',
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

  // ─────────────────────────────────────────────────────────────────────────
  // SECTION 3: PRICING & PROMOTIONS (visible to both)
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'pricing',
    label: 'Pricing & Promotions',
    schema: 'Pricing',
    icon: HiOutlineAdjustmentsVertical,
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

  // ─────────────────────────────────────────────────────────────────────────
  // SECTION 4: INVENTORY & LOCATIONS (visible to both)
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'inventory',
    label: 'Inventory & Locations',
    schema: 'Inventory',
    icon: HiOutlineCube,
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

  // ─────────────────────────────────────────────────────────────────────────
  // SECTION 5: CUSTOMERS & ORDERS (visible to both)
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'customers',
    label: 'Customers & Orders',
    schema: 'Customers',
    icon: HiOutlineUsers,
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

  // ─────────────────────────────────────────────────────────────────────────
  // SECTION 6: MARKETING & ANALYTICS (visible to both)
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'marketing',
    label: 'Marketing & Analytics',
    schema: 'Marketing',
    icon: BsGlobe2,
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

  // ─────────────────────────────────────────────────────────────────────────
  // SECTION 7: SHIPPING & LOGISTICS (advanced only)
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'shipping',
    label: 'Shipping & Logistics',
    schema: 'Shipping',
    icon: HiOutlineTruck,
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

  // ─────────────────────────────────────────────────────────────────────────
  // SECTION 8: PAYMENTS & FINANCE (advanced only)
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'payments',
    label: 'Payments & Finance',
    schema: 'Payments',
    icon: HiOutlineBanknotes,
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

  // ─────────────────────────────────────────────────────────────────────────
  // SECTION 9: SYSTEM & SECURITY (advanced only)
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'system',
    label: 'System & Security',
    schema: 'Security',
    icon: PiShieldCheckBold,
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

  // ─────────────────────────────────────────────────────────────────────────
  // SECTION 10: OPERATIONS & HEALTH (advanced only)
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'operations',
    label: 'Operations & Health',
    schema: 'Operations',
    icon: BsClipboardData,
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

// Export with both names for compatibility
export { ADMIN_SECTIONS };
export { ADMIN_SECTIONS as ADMIN_SECTIONS_V2 };

// ═══════════════════════════════════════════════════════════════════════════
// ENDPOINT MAPPINGS - API endpoints by sub-section
// ═══════════════════════════════════════════════════════════════════════════
export const endpointsBySubSection = {
  // Dashboard
  'dashboard-overview': '/api/daily-kpi-snapshots',
  'dashboard-kpis': '/api/daily-kpi-snapshots',
  'dashboard-health': '/api/error-events',

  // Products
  'products-all': '/api/products',
  'products-categories': '/api/departments-catalog',
  'products-collections': '/api/collections',
  'products-attributes': '/api/product-attribute-definitions',
  'products-media': '/api/product-media',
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
  'payments-adjustments': '/api/payment-transactions',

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

// ═══════════════════════════════════════════════════════════════════════════
// QUICK ACTIONS - Contextual actions per sub-section with audience filtering
// ═══════════════════════════════════════════════════════════════════════════
export const contextualQuickActions = {
  // ─────────────────────────────────────────────────────────────────────────
  // DASHBOARD
  // ─────────────────────────────────────────────────────────────────────────
  'dashboard-overview': [
    { id: 'view-daily-summary', label: "Today's Summary", intent: 'list', audience: 'both' },
  ],
  'dashboard-kpis': [
    { id: 'view-kpis', label: 'View KPI Trends', intent: 'list', audience: 'both' },
    { id: 'export-kpis', label: 'Export Report', intent: 'export', audience: 'both' },
  ],
  'dashboard-health': [
    { id: 'view-alerts', label: 'Active Alerts', intent: 'diagnose', audience: 'advanced' },
    { id: 'view-errors', label: 'Recent Errors', intent: 'diagnose', audience: 'advanced' },
  ],

  // ─────────────────────────────────────────────────────────────────────────
  // PRODUCTS & CATALOG
  // ─────────────────────────────────────────────────────────────────────────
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
  'products-media': [
    { id: 'upload-media', label: 'Upload Media', intent: 'create', audience: 'advanced' },
  ],
  'products-suppliers': [
    { id: 'add-supplier', label: 'Add Supplier', intent: 'create', audience: 'advanced' },
  ],

  // ─────────────────────────────────────────────────────────────────────────
  // PRICING & PROMOTIONS
  // ─────────────────────────────────────────────────────────────────────────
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

  // ─────────────────────────────────────────────────────────────────────────
  // INVENTORY & LOCATIONS
  // ─────────────────────────────────────────────────────────────────────────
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

  // ─────────────────────────────────────────────────────────────────────────
  // CUSTOMERS & ORDERS
  // ─────────────────────────────────────────────────────────────────────────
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

  // ─────────────────────────────────────────────────────────────────────────
  // MARKETING & ANALYTICS
  // ─────────────────────────────────────────────────────────────────────────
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

  // ─────────────────────────────────────────────────────────────────────────
  // SHIPPING & LOGISTICS (advanced only)
  // ─────────────────────────────────────────────────────────────────────────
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

  // ─────────────────────────────────────────────────────────────────────────
  // PAYMENTS & FINANCE (advanced only)
  // ─────────────────────────────────────────────────────────────────────────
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

  // ─────────────────────────────────────────────────────────────────────────
  // SYSTEM & SECURITY (advanced only)
  // ─────────────────────────────────────────────────────────────────────────
  'system-organizations': [
    { id: 'create-org', label: 'Create Organization', intent: 'create', audience: 'advanced' },
  ],
  'system-users': [
    { id: 'create-user', label: 'Create User', intent: 'create', audience: 'advanced' },
    { id: 'inactive-users', label: 'Inactive Users', intent: 'list', audience: 'advanced' },
  ],
  'system-roles': [
    { id: 'create-role', label: 'Create Role', intent: 'create', audience: 'advanced' },
    { id: 'manage-permissions', label: 'Manage Permissions', intent: 'list', audience: 'advanced' },
  ],
  'system-audit': [
    { id: 'search-logs', label: 'Search Logs', intent: 'list', audience: 'advanced' },
    { id: 'export-logs', label: 'Export Logs', intent: 'export', audience: 'advanced' },
  ],

  // ─────────────────────────────────────────────────────────────────────────
  // OPERATIONS & HEALTH (advanced only)
  // ─────────────────────────────────────────────────────────────────────────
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

// ═══════════════════════════════════════════════════════════════════════════
// ROW ACTIONS - Actions available on table rows with mode-based filtering
// ═══════════════════════════════════════════════════════════════════════════
export const rowActionsBySubSection = {
  // ─────────────────────────────────────────────────────────────────────────
  // PRODUCTS
  // ─────────────────────────────────────────────────────────────────────────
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
  'products-collections': {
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

  // ─────────────────────────────────────────────────────────────────────────
  // PRICING
  // ─────────────────────────────────────────────────────────────────────────
  'pricing-lists': {
    simple: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
    ],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
      { id: 'set-default', label: 'Set Default', tone: 'secondary' },
      { id: 'deactivate', label: 'Deactivate', tone: 'warning' },
      { id: 'delete', label: 'Delete', tone: 'danger' },
    ],
  },
  'pricing-promotions': {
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

  // ─────────────────────────────────────────────────────────────────────────
  // INVENTORY
  // ─────────────────────────────────────────────────────────────────────────
  'inventory-stock': {
    simple: [
      { id: 'view', label: 'View', tone: 'secondary' },
    ],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'adjust', label: 'Adjust', tone: 'primary' },
    ],
  },
  'inventory-warehouses': {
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
  'inventory-stores': {
    simple: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
    ],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
      { id: 'manage-hours', label: 'Hours', tone: 'secondary' },
      { id: 'deactivate', label: 'Deactivate', tone: 'warning' },
      { id: 'delete', label: 'Delete', tone: 'danger' },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // CUSTOMERS & ORDERS
  // ─────────────────────────────────────────────────────────────────────────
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
  'customers-returns': {
    simple: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'approve', label: 'Approve', tone: 'primary' },
    ],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'approve', label: 'Approve', tone: 'primary' },
      { id: 'reject', label: 'Reject', tone: 'danger' },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // MARKETING
  // ─────────────────────────────────────────────────────────────────────────
  'marketing-segments': {
    simple: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
    ],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
      { id: 'view-members', label: 'Members', tone: 'secondary' },
      { id: 'delete', label: 'Delete', tone: 'danger' },
    ],
  },
  'marketing-experiments': {
    simple: [],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
      { id: 'view-results', label: 'Results', tone: 'secondary' },
      { id: 'end', label: 'End', tone: 'warning' },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // SHIPPING (advanced only)
  // ─────────────────────────────────────────────────────────────────────────
  'shipping-shipments': {
    simple: [],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'track', label: 'Track', tone: 'primary' },
      { id: 'cancel', label: 'Cancel', tone: 'danger' },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // PAYMENTS (advanced only)
  // ─────────────────────────────────────────────────────────────────────────
  'payments-transactions': {
    simple: [],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'refund', label: 'Refund', tone: 'warning' },
    ],
  },
  'payments-gift-cards': {
    simple: [],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'adjust', label: 'Adjust Balance', tone: 'primary' },
      { id: 'deactivate', label: 'Deactivate', tone: 'warning' },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // SYSTEM (advanced only)
  // ─────────────────────────────────────────────────────────────────────────
  'system-organizations': {
    simple: [],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
      { id: 'deactivate', label: 'Deactivate', tone: 'warning' },
      { id: 'delete', label: 'Delete', tone: 'danger' },
    ],
  },
  'system-users': {
    simple: [],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
      { id: 'reset-password', label: 'Reset Pwd', tone: 'secondary' },
      { id: 'deactivate', label: 'Deactivate', tone: 'warning' },
      { id: 'delete', label: 'Delete', tone: 'danger' },
    ],
  },
  'system-roles': {
    simple: [],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
      { id: 'manage-permissions', label: 'Permissions', tone: 'secondary' },
      { id: 'delete', label: 'Delete', tone: 'danger' },
    ],
  },
  'system-audit': {
    simple: [],
    advanced: [
      { id: 'view', label: 'View Details', tone: 'primary' },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // OPERATIONS (advanced only)
  // ─────────────────────────────────────────────────────────────────────────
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
  'operations-recalls': {
    simple: [],
    advanced: [
      { id: 'view', label: 'View', tone: 'secondary' },
      { id: 'edit', label: 'Edit', tone: 'primary' },
      { id: 'view-impacted', label: 'Impacted Items', tone: 'secondary' },
      { id: 'close', label: 'Close', tone: 'warning' },
    ],
  },

  // Default for all other sections
  _default: {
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

// ═══════════════════════════════════════════════════════════════════════════
// PRIMARY CTA - Main action button per sub-section
// ═══════════════════════════════════════════════════════════════════════════
export const primaryCtaBySubSection = {
  // Products
  'products-all': { id: 'create-product', label: 'Create Product', intent: 'create' },
  'products-categories': { id: 'create-category', label: 'Create Category', intent: 'create' },
  'products-collections': { id: 'create-collection', label: 'Create Collection', intent: 'create' },
  'products-attributes': { id: 'create-attribute', label: 'Create Attribute', intent: 'create' },
  'products-suppliers': { id: 'add-supplier', label: 'Add Supplier', intent: 'create' },

  // Pricing
  'pricing-lists': { id: 'create-price-list', label: 'Create Price List', intent: 'create' },
  'pricing-promotions': { id: 'create-promotion', label: 'Create Promotion', intent: 'create' },
  'pricing-tax': { id: 'create-tax-category', label: 'Create Tax Category', intent: 'create' },

  // Inventory
  'inventory-warehouses': { id: 'create-warehouse', label: 'Create Warehouse', intent: 'create' },
  'inventory-stores': { id: 'create-store', label: 'Create Store', intent: 'create' },

  // Customers
  'customers-accounts': { id: 'create-customer', label: 'Create Customer', intent: 'create' },
  'customers-returns': { id: 'create-return', label: 'Create Return', intent: 'create' },

  // Marketing
  'marketing-segments': { id: 'create-segment', label: 'Create Segment', intent: 'create' },
  'marketing-experiments': { id: 'create-experiment', label: 'Create Experiment', intent: 'create' },

  // Shipping
  'shipping-carriers': { id: 'add-carrier', label: 'Add Carrier', intent: 'create' },
  'shipping-shipments': { id: 'create-shipment', label: 'Create Shipment', intent: 'create' },

  // Payments
  'payments-gift-cards': { id: 'create-gift-card', label: 'Create Gift Card', intent: 'create' },

  // System
  'system-organizations': { id: 'create-org', label: 'Create Organization', intent: 'create' },
  'system-users': { id: 'create-user', label: 'Create User', intent: 'create' },
  'system-roles': { id: 'create-role', label: 'Create Role', intent: 'create' },

  // Operations
  'operations-recalls': { id: 'create-recall', label: 'Create Recall', intent: 'create' },
  'operations-docs': { id: 'add-document', label: 'Add Document', intent: 'create' },
};

// ═══════════════════════════════════════════════════════════════════════════
// TABLE TITLES - Friendly display names per sub-section
// ═══════════════════════════════════════════════════════════════════════════
export const tableNamesBySubSection = {
  // Dashboard
  'dashboard-overview': 'Overview',
  'dashboard-kpis': 'Daily KPIs',
  'dashboard-health': 'System Health',

  // Products
  'products-all': 'Products',
  'products-categories': 'Categories & Departments',
  'products-collections': 'Collections',
  'products-attributes': 'Attributes & Tags',
  'products-media': 'Product Media',
  'products-suppliers': 'Suppliers',

  // Pricing
  'pricing-lists': 'Price Lists',
  'pricing-promotions': 'Promotions',
  'pricing-items': 'Price List Items',
  'pricing-tax': 'Tax Categories',

  // Inventory
  'inventory-stock': 'Stock Levels',
  'inventory-warehouses': 'Warehouses',
  'inventory-stores': 'Stores',
  'inventory-lots': 'Lots & Batches',
  'inventory-reservations': 'Reservations',

  // Customers
  'customers-accounts': 'Customers',
  'customers-orders': 'Orders',
  'customers-returns': 'Returns & Warranties',
  'customers-carts': 'Carts',
  'customers-addresses': 'Addresses',

  // Marketing
  'marketing-segments': 'Segments',
  'marketing-subscriptions': 'Subscriptions',
  'marketing-kpis': 'Performance KPIs',
  'marketing-experiments': 'Experiments',
  'marketing-events': 'Event Analytics',

  // Shipping
  'shipping-carriers': 'Carriers',
  'shipping-shipments': 'Shipments',
  'shipping-rates': 'Rate Quotes',
  'shipping-documents': 'Export Documents',

  // Payments
  'payments-transactions': 'Transactions',
  'payments-gift-cards': 'Gift Cards',
  'payments-adjustments': 'Adjustments',

  // System
  'system-organizations': 'Organizations',
  'system-users': 'Users',
  'system-roles': 'Roles & Permissions',
  'system-audit': 'Audit Logs',

  // Operations
  'operations-outbox': 'Outbox Events',
  'operations-errors': 'Error Logs',
  'operations-performance': 'Performance Metrics',
  'operations-recalls': 'Product Recalls',
  'operations-docs': 'Runbooks & Docs',
};

// ═══════════════════════════════════════════════════════════════════════════
// COLUMN VISIBILITY - Columns to show/hide based on mode
// ═══════════════════════════════════════════════════════════════════════════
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
      { key: 'productId', label: 'ID' },
      { key: 'name', label: 'Name' },
      { key: 'slug', label: 'Slug' },
      { key: 'sku', label: 'SKU' },
      { key: 'categoryId', label: 'Category ID' },
      { key: 'category', label: 'Category' },
      { key: 'taxCategoryId', label: 'Tax Cat ID' },
      { key: 'organizationId', label: 'Org ID' },
      { key: 'price', label: 'Price' },
      { key: 'compareAtPrice', label: 'Compare At' },
      { key: 'stock', label: 'Stock' },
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
  { key: 'totalAmount', label: 'Total' },
      { key: 'createdAt', label: 'Date' },
    ],
    advanced: [
      { key: 'orderId', label: 'Order ID' },
      { key: 'orderNumber', label: 'Order #' },
      { key: 'customerId', label: 'Customer ID' },
      { key: 'customerName', label: 'Customer' },
  { key: 'status', label: 'Status' },
  { key: 'subtotalAmount', label: 'Subtotal' },
  { key: 'taxAmount', label: 'Tax' },
  { key: 'shippingAmount', label: 'Shipping' },
  { key: 'totalAmount', label: 'Total' },
  { key: 'currencyCode', label: 'Currency' },
      { key: 'channel', label: 'Channel' },
      { key: 'createdAt', label: 'Created' },
      { key: 'updatedAt', label: 'Updated' },
      { key: 'isActive', label: 'Active' },
    ],
  },

  'customers-accounts': {
    simple: [
      { key: 'firstName', label: 'First Name' },
      { key: 'lastName', label: 'Last Name' },
      { key: 'email', label: 'Email' },
      { key: 'loyaltyTier', label: 'Tier' },
      { key: 'isActive', label: 'Status' },
    ],
    advanced: [
      { key: 'customerId', label: 'Customer ID' },
      { key: 'firstName', label: 'First Name' },
      { key: 'lastName', label: 'Last Name' },
      { key: 'email', label: 'Email' },
      { key: 'phone', label: 'Phone' },
      { key: 'loyaltyTier', label: 'Tier' },
      { key: 'loyaltyPoints', label: 'Points' },
      { key: 'isB2B', label: 'B2B' },
      { key: 'organizationId', label: 'Org ID' },
      { key: 'defaultAddressId', label: 'Addr ID' },
      { key: 'createdAt', label: 'Created' },
      { key: 'isActive', label: 'Active' },
    ],
  },

  'system-organizations': {
    simple: [],
    advanced: [
      { key: 'organizationId', label: 'Org ID' },
      { key: 'displayName', label: 'Name' },
      { key: 'organizationType', label: 'Type' },
      { key: 'legalName', label: 'Legal Name' },
      { key: 'taxId', label: 'Tax ID' },
      { key: 'countryCode', label: 'Country' },
      { key: 'createdAt', label: 'Created' },
      { key: 'isActive', label: 'Active' },
    ],
  },

  'system-users': {
    simple: [],
    advanced: [
      { key: 'userId', label: 'User ID' },
      { key: 'email', label: 'Email' },
      { key: 'displayName', label: 'Name' },
      { key: 'organizationId', label: 'Org ID' },
      { key: 'lastLoginAt', label: 'Last Login' },
      { key: 'createdAt', label: 'Created' },
      { key: 'isActive', label: 'Active' },
    ],
  },

  'operations-outbox': {
    simple: [],
    advanced: [
      { key: 'outboxEventId', label: 'Event ID' },
      { key: 'eventType', label: 'Event Type' },
      { key: 'aggregateType', label: 'Aggregate' },
      { key: 'aggregateId', label: 'Aggregate ID' },
      { key: 'createdAt', label: 'Created' },
      { key: 'processedAt', label: 'Processed' },
      { key: 'retryCount', label: 'Retries' },
      { key: 'isActive', label: 'Active' },
    ],
  },

  'operations-errors': {
    simple: [],
    advanced: [
      { key: 'errorEventId', label: 'Error ID' },
      { key: 'severity', label: 'Severity' },
      { key: 'message', label: 'Message' },
      { key: 'source', label: 'Source' },
      { key: 'url', label: 'URL' },
      { key: 'occurredAt', label: 'Occurred' },
      { key: 'userId', label: 'User ID' },
      { key: 'sessionId', label: 'Session ID' },
    ],
  },
};

// ═══════════════════════════════════════════════════════════════════════════
// HELPER FUNCTIONS
// ═══════════════════════════════════════════════════════════════════════════

/**
 * Filter sections based on mode
 * @param {'simple' | 'advanced'} mode
 * @returns {Array} Filtered sections with filtered subSections
 */
export const getFilteredSections = (mode) => {
  return ADMIN_SECTIONS.filter(
    (section) => section.audience === 'both' || section.audience === mode
  ).map((section) => ({
    ...section,
    subSections: section.subSections.filter(
      (sub) => sub.audience === 'both' || sub.audience === mode
    ),
  }));
};

/**
 * Get filtered quick actions for a sub-section
 * @param {string} subSectionId
 * @param {'simple' | 'advanced'} mode
 * @returns {Array}
 */
export const getQuickActions = (subSectionId, mode) => {
  const actions = contextualQuickActions[subSectionId] || [];
  return actions.filter(
    (action) => action.audience === 'both' || action.audience === mode
  );
};

/**
 * Get row actions for a sub-section
 * @param {string} subSectionId
 * @param {'simple' | 'advanced'} mode
 * @returns {Array}
 */
export const getRowActions = (subSectionId, mode) => {
  const config = rowActionsBySubSection[subSectionId] || rowActionsBySubSection._default;
  return config[mode] || config.simple || [];
};

/**
 * Get column configuration for a sub-section
 * @param {string} subSectionId
 * @param {'simple' | 'advanced'} mode
 * @returns {Array | null} Column config or null to use API columns
 */
export const getColumnConfig = (subSectionId, mode) => {
  const config = columnConfigBySubSection[subSectionId];
  if (!config) return null;
  return config[mode] || config.simple || null;
};

/**
 * Get endpoint for a sub-section
 * @param {string} subSectionId
 * @returns {string | null}
 */
export const getEndpoint = (subSectionId) => {
  return endpointsBySubSection[subSectionId] || null;
};

/**
 * Get primary CTA for a sub-section
 * @param {string} subSectionId
 * @returns {Object | null}
 */
export const getPrimaryCta = (subSectionId) => {
  return primaryCtaBySubSection[subSectionId] || null;
};

/**
 * Get table title for a sub-section
 * @param {string} subSectionId
 * @returns {string}
 */
export const getTableTitle = (subSectionId) => {
  return tableNamesBySubSection[subSectionId] || '';
};

// Alias for backward compatibility
export const getTableName = getTableTitle;
