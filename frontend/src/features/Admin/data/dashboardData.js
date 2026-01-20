// ==========================
// METRICS
// ==========================
export const overviewMetrics = [
];


// ==========================
// SECTION DATA (TABLE ROWS + COMMENTARY)
// (still keyed by section ids for now)
// ==========================
export const sectionData = {

  'pricing-promotions': {
    commentary:  '',
  },

  'inventory-stores': {
    commentary:
      '',
  },

  'customers-b2b': {
    commentary:
      '',
  },

  'orders-returns': {
    commentary:
      '',
  },

  'shipping-logistics': {
    commentary:
      '',
  },

  'payments-finance': {
    commentary:
      '',
  },

  'marketing-segmentation': {
    commentary:
      '',
  },

  'analytics-monitoring': {
    commentary:
      '',
  },

  'operations-health': {
    commentary:
      '',
  },
};

// ==========================
// CONTEXTUAL QUICK ACTIONS
// (TopBar → chips under the search box)
// IMPORTANT: keyed by SUB-SECTION IDS
// ==========================
export const contextualQuickActions = {
  // ==========================
  // OVERVIEW
  // ==========================
  'overview-global-health': [
    {
      id: 'view-daily-kpis',
      label: 'View daily KPIs',
      intent: 'list',
      tables: [
        'Analytics.DailyKpiSnapshots',
        'Analytics.Sessions',
        'Sales.Orders',
        'Payments.PaymentTransactions',
      ],
    },
    {
      id: 'view-conversion-funnel',
      label: 'Conversion funnel (sessions → orders)',
      intent: 'diagnose',
      tables: [
        'Analytics.Sessions',
        'Analytics.VisitEvents',
        'Sales.Carts',
        'Sales.Orders',
      ],
    },
    {
      id: 'monitor-performance-uptime',
      label: 'Performance & uptime',
      intent: 'diagnose',
      tables: ['Analytics.PerformanceEvents', 'Analytics.ErrorEvents'],
    },
  ],

  'overview-catalog-health': [
    {
      id: 'products-missing-media-or-attributes',
      label: 'Products missing media / attributes',
      intent: 'diagnose',
      tables: [
        'Catalog.Products',
        'Catalog.ProductMedia',
        'Catalog.ProductAttributeValues',
      ],
    },
    {
      id: 'orphaned-categories-and-collections',
      label: 'Orphaned categories / empty collections',
      intent: 'diagnose',
      tables: [
        'Catalog.Categories',
        'Content.Collections',
        'Content.CollectionProducts',
        'Catalog.ProductCategories',
      ],
    },
    {
      id: 'low-stock-top-sellers',
      label: 'Low-stock top sellers',
      intent: 'diagnose',
      tables: [
        'Inventory.StockItems',
        'Catalog.ProductVariants',
        'Analytics.RecommendationImpressions',
        'Analytics.VisitEvents',
      ],
    },
  ],

  'overview-operational-alerts': [
    {
      id: 'unprocessed-outbox-events',
      label: 'Unprocessed integration / outbox events',
      intent: 'diagnose',
      tables: ['Operations.OutboxEvents'],
    },
    {
      id: 'open-recalls-with-shipments',
      label: 'Open recalls with shipped lots',
      intent: 'diagnose',
      tables: [
        'Operations.ProductRecalls',
        'Inventory.Lots',
        'Shipping.ShipmentItemLots',
        'Shipping.Shipments',
      ],
    },
    {
      id: 'critical-errors-last-24h',
      label: 'Critical errors (last 24h)',
      intent: 'diagnose',
      tables: ['Analytics.ErrorEvents'],
    },
    {
      id: 'delayed-shipments',
      label: 'Shipments overdue vs delivery window',
      intent: 'diagnose',
      tables: ['Shipping.Shipments', 'Shipping.DeliveryWindows'],
    },
  ],

  /* =========================
     SYSTEM / SECURITY
     ========================= */

  'system-security.manage-organizations': [
    {
      id: 'view-organizations',
      label: 'View / edit organizations',
      intent: 'list',
      tables: ['Core.Organizations'],
    },
    {
      id: 'deactivate-organization',
      label: 'Deactivate / delete organization',
      intent: 'other',
      tables: ['Core.Organizations'],
    },
  ],

  'system-security.manage-users': [

    {
      id: 'manage-users',
      label: 'View / edit / deactivate users',
      intent: 'list',
      tables: ['Core.Users'],
    },
  ],

  'system-security.manage-access': [
    {
      id: 'create-role',
      label: 'Create role',
      intent: 'create',
      tables: ['Security.Roles'],
    },
    {
      id: 'manage-roles',
      label: 'Manage roles (per organization)',
      intent: 'list',
      tables: ['Security.Roles', 'Core.Organizations'],
    },
    {
      id: 'manage-permissions',
      label: 'Manage permissions',
      intent: 'list',
      tables: ['Security.Permissions'],
    },
    {
      id: 'assign-permissions-to-roles',
      label: 'Assign permissions to roles',
      intent: 'bulk',
      tables: ['Security.Roles', 'Security.Permissions', 'Security.RolePermissions'],
    },
  ],

  'system-security.audit-docs': [
    {
      id: 'view-audit-logs',
      label: 'Audit log explorer',
      intent: 'list',
      tables: ['Operations.AuditLogs', 'Core.Users'],
    },
    {
      id: 'view-system-docs',
      label: 'System documents / SOPs',
      intent: 'list',
      tables: ['Operations.DocumentLinks'],
    },
    {
      id: 'export-audit-logs',
      label: 'Export audit logs',
      intent: 'export',
      tables: ['Operations.AuditLogs'],
    },
  ],

  /* =========================
     CATALOG & CONTENT
     ========================= */

  'catalog-structure': [
    {
      id: 'manage-departments',
      label: 'Manage departments',
      intent: 'list',
      tables: ['Catalog.Departments'],
    },
    {
      id: 'manage-categories',
      label: 'Manage categories & hierarchy',
      intent: 'list',
      tables: ['Catalog.Categories', 'Catalog.Departments'],
    },
    {
      id: 'manage-product-types',
      label: 'Manage product types',
      intent: 'list',
      tables: ['Catalog.ProductTypes'],
    },
    {
      id: 'manage-tax-categories',
      label: 'Manage tax categories',
      intent: 'list',
      tables: ['Pricing.TaxCategories'],
    },
  ],

  'catalog-products-variants': [
    {
      id: 'create-product',
      label: 'Create product',
      intent: 'create',
      tables: ['Catalog.Products'],
    },
    {
      id: 'manage-products',
      label: 'Search / edit products',
      intent: 'list',
      tables: ['Catalog.Products'],
    },
    {
      id: 'manage-variants',
      label: 'Manage variants / SKUs',
      intent: 'list',
      tables: ['Catalog.ProductVariants', 'Catalog.Products'],
    },
    {
      id: 'manage-product-bundles',
      label: 'Manage product bundles',
      intent: 'list',
      tables: [
        'Catalog.ProductBundles',
        'Catalog.ProductBundleItems',
        'Catalog.ProductVariants',
      ],
    },
    {
      id: 'manage-product-media',
      label: 'Manage product media',
      intent: 'list',
      tables: ['Catalog.ProductMedia', 'Catalog.Products', 'Catalog.ProductVariants'],
    },
    {
    id: 'manage-product-suppliers',
    label: 'Manage product suppliers',
    intent: 'list',
    tables: [
      'Catalog.ProductSuppliers',
      'Catalog.ProductVariants',
      'Core.Organizations',
    ],
  },

  ],

  'catalog-attributes-tags': [
    {
      id: 'manage-attribute-definitions',
      label: 'Manage attribute definitions',
      intent: 'list',
      tables: ['Catalog.ProductAttributeDefinitions'],
    },
    {
      id: 'manage-attribute-values',
      label: 'Bulk edit attribute values',
      intent: 'bulk',
      tables: [
        'Catalog.ProductAttributeValues',
        'Catalog.Products',
        'Catalog.ProductVariants',
      ],
    },
    {
      id: 'manage-product-tags',
      label: 'Manage product tags',
      intent: 'list',
      tables: ['Catalog.ProductTags', 'Catalog.Products'],
    },
  ],

  'catalog-collections': [
    {
      id: 'manage-collections',
      label: 'Manage collections',
      intent: 'list',
      tables: ['Content.Collections'],
    },
    {
      id: 'manage-collection-products',
      label: 'Add / remove products in collections',
      intent: 'bulk',
      tables: ['Content.CollectionProducts', 'Content.Collections', 'Catalog.Products'],
    },
    {
      id: 'manage-category-placements',
      label: 'Homepage & category placements',
      intent: 'bulk',
      tables: [
        'Catalog.ProductCategories',
        'Catalog.Categories',
        'Catalog.Departments',
        'Catalog.Products',
      ],
    },
  ],

  /* =========================
     PRICING & PROMOTIONS
     ========================= */

  'pricing-price-lists': [
    {
      id: 'create-price-list',
      label: 'Create price list',
      intent: 'create',
      tables: ['Pricing.PriceLists'],
    },
    {
      id: 'manage-price-lists',
      label: 'Manage price lists',
      intent: 'list',
      tables: ['Pricing.PriceLists'],
    },
    {
      id: 'set-default-price-list',
      label: 'Set default price list',
      intent: 'other',
      tables: ['Pricing.PriceLists'],
    },
  ],

  'pricing-products': [
    {
      id: 'manage-price-list-items',
      label: 'Manage variant prices',
      intent: 'bulk',
      tables: [
        'Pricing.PriceListItems',
        'Pricing.PriceLists',
        'Catalog.ProductVariants',
      ],
    },
    {
      id: 'find-missing-prices',
      label: 'Find variants without prices',
      intent: 'diagnose',
      tables: [
        'Pricing.PriceListItems',
        'Pricing.PriceLists',
        'Catalog.ProductVariants',
      ],
    },
  ],

  'pricing-promotions': [
    {
      id: 'create-promotion',
      label: 'Create promotion',
      intent: 'create',
      tables: ['Pricing.Promotions'],
    },
    {
      id: 'manage-promotions',
      label: 'Manage promotions',
      intent: 'list',
      tables: ['Pricing.Promotions'],
    },
    {
      id: 'configure-promotion-scopes',
      label: 'Configure promotion scopes',
      intent: 'bulk',
      tables: [
        'Pricing.PromotionScopes',
        'Pricing.Promotions',
        'Catalog.Products',
        'Catalog.Categories',
        'Content.Collections',
        'Marketing.CustomerSegments',
      ],
    },
  ],

  'pricing-tax-categories': [
    {
      id: 'manage-tax-categories',
      label: 'Manage tax categories',
      intent: 'list',
      tables: ['Pricing.TaxCategories'],
    },
    {
      id: 'products-by-tax-category',
      label: 'View products by tax category',
      intent: 'list',
      tables: ['Pricing.TaxCategories', 'Catalog.Products'],
    },
  ],

  /* =========================
     INVENTORY, WAREHOUSES & STORES
     ========================= */

  'inventory-warehouses': [
    {
      id: 'create-warehouse',
      label: 'Create warehouse / export hub',
      intent: 'create',
      tables: ['Inventory.Warehouses'],
    },
    {
      id: 'manage-warehouses',
      label: 'Manage warehouses',
      intent: 'list',
      tables: ['Inventory.Warehouses'],
    },
  ],

  'inventory-stock': [
    {
      id: 'view-stock-by-warehouse',
      label: 'Stock by warehouse & SKU',
      intent: 'list',
      tables: [
        'Inventory.StockItems',
        'Inventory.Warehouses',
        'Catalog.ProductVariants',
      ],
    },
    {
      id: 'adjust-stock',
      label: 'Manual stock adjustment',
      intent: 'other',
      tables: ['Inventory.StockItems'],
    },
    {
      id: 'view-inventory-reservations',
      label: 'View inventory reservations',
      intent: 'list',
      tables: [
        'Inventory.InventoryReservations',
        'Inventory.StockItems',
        'Sales.Orders',
      ],
    },
  ],

  'inventory-lots': [
    {
      id: 'manage-lots',
      label: 'Manage lots / batches',
      intent: 'list',
      tables: ['Inventory.Lots', 'Catalog.ProductVariants'],
    },
    {
      id: 'view-lot-stock',
      label: 'Lot stock by warehouse',
      intent: 'list',
      tables: [
        'Inventory.LotStockItems',
        'Inventory.Lots',
        'Inventory.Warehouses',
      ],
    },
  ],

  'stores-locations': [
    {
      id: 'manage-stores',
      label: 'Manage store locations',
      intent: 'list',
      tables: [
        'Stores.StoreLocations',
        'Inventory.Warehouses',
        'Customers.CustomerAddresses',
      ],
    },
    {
      id: 'manage-store-hours',
      label: 'Manage store hours',
      intent: 'bulk',
      tables: ['Stores.StoreHours', 'Stores.StoreLocations'],
    },
  ],

  /* =========================
     CUSTOMERS & B2B
     ========================= */

  'customers-accounts': [
    {
      id: 'view-customers',
      label: 'Customer list',
      intent: 'list',
      tables: ['Customers.CustomerAccounts'],
    },
    {
      id: 'create-edit-customer',
      label: 'Create / edit customer',
      intent: 'create',
      tables: ['Customers.CustomerAccounts'],
    },
    {
      id: 'manage-wishlists-registries',
      label: 'Manage wishlists & registries',
      intent: 'list',
      tables: [
        'Customers.CustomerLists',
        'Customers.CustomerListItems',
        'Customers.CustomerAccounts',
        'Catalog.ProductVariants',
      ],
    },
    {
      id: 'adjust-loyalty-tier-points',
      label: 'Adjust loyalty tier / points',
      intent: 'other',
      tables: ['Customers.CustomerAccounts', 'Operations.AuditLogs'],
    },
  ],

  'customers-addresses': [
    {
      id: 'manage-customer-addresses',
      label: 'Manage addresses',
      intent: 'list',
      tables: ['Customers.CustomerAddresses', 'Customers.CustomerAccounts'],
    },
  ],

  'customers-subscriptions': [
    {
      id: 'manage-customer-subscriptions',
      label: 'Manage marketing subscriptions',
      intent: 'list',
      tables: ['Marketing.Subscriptions', 'Customers.CustomerAccounts'],
    },
  ],

  'customers-segments': [
    {
      id: 'manage-customer-segments',
      label: 'Manage segments',
      intent: 'list',
      tables: ['Marketing.CustomerSegments'],
    },
    {
      id: 'manage-segment-members',
      label: 'Manage segment membership',
      intent: 'bulk',
      tables: [
        'Marketing.SegmentMembers',
        'Marketing.CustomerSegments',
        'Customers.CustomerAccounts',
      ],
    },
  ],

  /* =========================
     ORDERS, CARTS & RETURNS
     ========================= */

  'orders-all': [
    {
      id: 'search-orders',
      label: 'Search orders',
      intent: 'list',
      tables: ['Sales.Orders'],
    },
    {
      id: 'view-order-details',
      label: 'Order details & status history',
      intent: 'list',
      tables: [
        'Sales.Orders',
        'Sales.OrderItems',
        'Sales.OrderStatusHistory',
        'Sales.OrderPromotions',
        'Payments.PaymentTransactions',
        'Shipping.Shipments',
      ],
    },
    {
      id: 'change-order-status',
      label: 'Change order status',
      intent: 'other',
      tables: ['Sales.Orders', 'Sales.OrderStatusHistory'],
    },
  ],

  'orders-carts': [
    {
      id: 'view-active-carts',
      label: 'Active carts',
      intent: 'list',
      tables: ['Sales.Carts', 'Sales.CartItems'],
    },
    {
      id: 'view-abandoned-carts',
      label: 'Abandoned carts',
      intent: 'diagnose',
      tables: ['Sales.Carts', 'Sales.CartItems', 'Analytics.Sessions'],
    },
  ],

  'orders-returns': [
    {
      id: 'view-return-requests',
      label: 'Return requests',
      intent: 'list',
      tables: ['Returns.ReturnRequests', 'Returns.ReturnRequestItems'],
    },
    {
      id: 'approve-reject-returns',
      label: 'Approve / reject returns',
      intent: 'other',
      tables: ['Returns.ReturnRequests', 'Returns.ReturnRequestItems'],
    },
  ],

  'orders-warranties': [
    {
      id: 'view-warranties',
      label: 'Warranties by order line',
      intent: 'list',
      tables: ['Returns.Warranties', 'Sales.Orders', 'Sales.OrderItems'],
    },
  ],

  /* =========================
     SHIPPING & EXPORT LOGISTICS
     ========================= */

  'shipping-carriers': [
    {
      id: 'manage-shipping-carriers',
      label: 'Manage carriers',
      intent: 'list',
      tables: ['Shipping.ShippingCarriers'],
    },
    {
      id: 'manage-shipping-charge-types',
      label: 'Manage shipping charge types',
      intent: 'list',
      tables: ['Shipping.ShippingChargeTypes'],
    },
  ],

  'shipping-rate-quotes': [
    {
      id: 'view-shipping-rate-quotes',
      label: 'View rate quotes per order',
      intent: 'list',
      tables: [
        'Shipping.ShippingRateQuotes',
        'Shipping.ShippingRateQuoteCharges',
        'Sales.Orders',
      ],
    },
  ],

  'shipping-shipments': [
    {
      id: 'create-edit-shipment',
      label: 'Create / edit shipment',
      intent: 'create',
      tables: ['Shipping.Shipments', 'Shipping.ShipmentItems'],
    },
    {
      id: 'track-shipments',
      label: 'Track shipment status',
      intent: 'list',
      tables: ['Shipping.Shipments', 'Shipping.DeliveryWindows'],
    },
    {
      id: 'view-shipment-lots',
      label: 'Lots used per shipment',
      intent: 'list',
      tables: [
        'Shipping.ShipmentItemLots',
        'Shipping.Shipments',
        'Inventory.Lots',
      ],
    },
  ],

  'shipping-export-docs': [
    {
      id: 'manage-shipment-documents',
      label: 'Export documents per shipment',
      intent: 'list',
      tables: ['Shipping.ShipmentExportDocuments', 'Shipping.Shipments'],
    },
    {
      id: 'manage-shipment-charges',
      label: 'Shipment charges & duties',
      intent: 'list',
      tables: [
        'Shipping.ShipmentCharges',
        'Shipping.Shipments',
        'Shipping.ShippingChargeTypes',
      ],
    },
    {
      id: 'shipment-doc-links',
      label: 'Additional shipment doc links',
      intent: 'list',
      tables: ['Operations.DocumentLinks', 'Shipping.Shipments'],
    },
  ],

  /* =========================
     PAYMENTS & FINANCE
     ========================= */

  'payments-transactions': [
    {
      id: 'view-payment-transactions',
      label: 'Payment transactions',
      intent: 'list',
      tables: ['Payments.PaymentTransactions', 'Sales.Orders'],
    },
    {
      id: 'view-failed-payments',
      label: 'Failed / pending payments',
      intent: 'diagnose',
      tables: ['Payments.PaymentTransactions'],
    },
  ],

  'payments-gift-cards': [
    {
      id: 'manage-gift-cards',
      label: 'Manage gift cards',
      intent: 'list',
      tables: ['Payments.GiftCards'],
    },
    {
      id: 'adjust-gift-card-balance',
      label: 'Top up / adjust gift card',
      intent: 'other',
      tables: ['Payments.GiftCards', 'Operations.AuditLogs'],
    },
  ],

  'payments-adjustments': [
    {
      id: 'manual-payment-adjustments',
      label: 'Manual adjustments / write-offs',
      intent: 'other',
      tables: ['Payments.PaymentTransactions', 'Payments.GiftCards'],
    },
  ],

  /* =========================
     MARKETING, SEGMENTATION & EXPERIMENTS
     ========================= */

  'marketing-segments': [
    {
      id: 'segment-performance',
      label: 'Segment performance',
      intent: 'diagnose',
      tables: [
        'Marketing.CustomerSegments',
        'Marketing.SegmentMembers',
        'Sales.Orders',
        'Analytics.DailyKpiSnapshots',
      ],
    },
  ],

  'marketing-subscriptions': [
    {
      id: 'subscription-stats',
      label: 'Subscription stats by channel',
      intent: 'diagnose',
      tables: ['Marketing.Subscriptions', 'Customers.CustomerAccounts'],
    },
  ],

  'marketing-experiments': [
    {
      id: 'manage-experiments',
      label: 'Manage experiments',
      intent: 'list',
      tables: ['Analytics.Experiments'],
    },
    {
      id: 'manage-experiment-variants',
      label: 'Manage experiment variants',
      intent: 'list',
      tables: ['Analytics.ExperimentVariants', 'Analytics.Experiments'],
    },
    {
      id: 'monitor-experiment-results',
      label: 'Experiment results & KPIs',
      intent: 'diagnose',
      tables: [
        'Analytics.ExperimentExposures',
        'Analytics.Experiments',
        'Analytics.DailyKpiSnapshots',
        'Analytics.RecommendationImpressions',
        'Analytics.RecommendationClicks',
        'Sales.Orders',
        'Analytics.Sessions',
      ],
    },
  ],

  /* =========================
     ANALYTICS & MONITORING
     ========================= */

  'analytics-daily-kpis': [
    {
      id: 'daily-kpi-snapshots',
      label: 'Daily KPI snapshots',
      intent: 'list',
      tables: ['Analytics.DailyKpiSnapshots'],
    },
  ],

  'analytics-events': [
    {
      id: 'sessions-explorer',
      label: 'Session explorer',
      intent: 'list',
      tables: ['Analytics.Sessions'],
    },
    {
      id: 'search-analytics',
      label: 'Search analytics',
      intent: 'list',
      tables: ['Analytics.SearchEvents'],
    },
    {
      id: 'event-stream',
      label: 'Visit events / funnels',
      intent: 'list',
      tables: ['Analytics.VisitEvents'],
    },
    {
      id: 'recommendation-analytics',
      label: 'Recommendation impressions & clicks',
      intent: 'list',
      tables: [
        'Analytics.RecommendationImpressions',
        'Analytics.RecommendationClicks',
      ],
    },
  ],

  'analytics-experiments': [
    {
      id: 'experiments-overview',
      label: 'Experiment overview',
      intent: 'list',
      tables: [
        'Analytics.Experiments',
        'Analytics.ExperimentVariants',
        'Analytics.ExperimentExposures',
      ],
    },
  ],

  'analytics-errors-performance': [
    {
      id: 'error-log-explorer',
      label: 'Error logs',
      intent: 'list',
      tables: ['Analytics.ErrorEvents'],
    },
    {
      id: 'performance-explorer',
      label: 'Performance metrics',
      intent: 'list',
      tables: ['Analytics.PerformanceEvents'],
    },
  ],

  /* =========================
     OPERATIONS, RECALLS & HEALTH
     ========================= */

  'operations-outbox': [
    {
      id: 'unprocessed-outbox',
      label: 'Unprocessed outbox events',
      intent: 'list',
      tables: ['Operations.OutboxEvents'],
    },
    {
      id: 'retry-failed-outbox',
      label: 'Retry / mark outbox events',
      intent: 'other',
      tables: ['Operations.OutboxEvents'],
    },
  ],

  'operations-audit-logs': [
    {
      id: 'audit-log-explorer',
      label: 'Audit logs (all entities)',
      intent: 'list',
      tables: ['Operations.AuditLogs', 'Core.Users'],
    },
  ],

  'operations-recalls': [
    {
      id: 'manage-product-recalls',
      label: 'Manage product recalls',
      intent: 'list',
      tables: ['Operations.ProductRecalls'],
    },
    {
      id: 'recall-impacted-shipments',
      label: 'Find shipments affected by recalls',
      intent: 'diagnose',
      tables: [
        'Operations.ProductRecalls',
        'Inventory.Lots',
        'Shipping.ShipmentItemLots',
        'Shipping.Shipments',
      ],
    },
  ],

  'operations-docs': [
    {
      id: 'ops-runbooks-and-docs',
      label: 'Operational runbooks & docs',
      intent: 'list',
      tables: ['Operations.DocumentLinks'],
    },
  ],

};

// ==========================
// ROW-LEVEL ACTIONS
// (for buttons at the end of each row)
// IMPORTANT: keyed by SUB-SECTION IDS
// ==========================
export const rowActionsByKey = {
  // System / Org & Security
  'system-security.manage-organizations': [
    { id: 'org-edit', label: 'Edit', tone: 'primary' },
    { id: 'org-deactivate', label: 'Deactivate' },
    { id: 'org-delete', label: 'Delete', tone: 'danger' },
  ],
  'system-security.manage-users': [
    { id: 'user-edit', label: 'Edit', tone: 'primary' },
    { id: 'user-deactivate', label: 'Deactivate' },
    { id: 'user-delete', label: 'Delete', tone: 'danger' },
  ],
  'system-security-roles': [
    { id: 'access-edit', label: 'Edit', tone: 'primary' },
  ],
  'system-security-audit-docs': [
    { id: 'open', label: 'Open', tone: 'primary' },
  ],

  // Catalog
  'catalog-structure': [
    { id: 'user-edit', label: 'Edit', tone: 'primary' },
    { id: 'user-delete', label: 'Delete', tone: 'danger' },
    { id: 'user-deactivate', label: 'Deactivate' },
  ],
  'catalog-products-variants': [
    { id: 'user-edit', label: 'Edit', tone: 'primary' },
    { id: 'user-delete', label: 'Delete', tone: 'danger' },
    { id: 'user-deactivate', label: 'Deactivate' },
  ],
  'catalog-attributes-tags': [
    { id: 'user-edit', label: 'Edit', tone: 'primary' },
    { id: 'user-delete', label: 'Delete', tone: 'danger' },
    { id: 'user-deactivate', label: 'Deactivate' },
  ],
  'catalog-collections': [
    { id: 'user-edit', label: 'Edit', tone: 'primary' },
    { id: 'user-delete', label: 'Delete', tone: 'danger' },
    { id: 'user-deactivate', label: 'Deactivate' },
  ],

  // Inventory & Stores
  'inventory-warehouses': [
    { id: 'user-edit', label: 'Edit', tone: 'primary' },
    { id: 'user-delete', label: 'Delete', tone: 'danger' },
    { id: 'user-deactivate', label: 'Deactivate' },
  ],
  'inventory-stock': [
    { id: 'user-edit', label: 'Edit', tone: 'primary' },
    { id: 'user-delete', label: 'Delete', tone: 'danger' },
    { id: 'user-deactivate', label: 'Deactivate' },
  ],
  'inventory-lots': [
    { id: 'user-edit', label: 'Edit', tone: 'primary' },
    { id: 'user-delete', label: 'Delete', tone: 'danger' },
    { id: 'user-deactivate', label: 'Deactivate' },
  ],
  'stores-locations': [
    { id: 'user-edit', label: 'Edit', tone: 'primary' },
    { id: 'user-delete', label: 'Delete', tone: 'danger' },
    { id: 'user-deactivate', label: 'Deactivate' },
  ],

  // Customers
  'customers-accounts': [
    { id: 'user-edit', label: 'Edit', tone: 'primary' },
    { id: 'user-delete', label: 'Delete', tone: 'danger' },
    { id: 'user-deactivate', label: 'Deactivate' },
  ],
  'customers-addresses': [
    { id: 'user-edit', label: 'Edit', tone: 'primary' },
    { id: 'user-delete', label: 'Delete', tone: 'danger' },
    { id: 'user-deactivate', label: 'Deactivate' },
  ],
  'customers-subscriptions': [
    { id: 'user-edit', label: 'Edit', tone: 'primary' },
    { id: 'user-delete', label: 'Delete', tone: 'danger' },
    { id: 'user-deactivate', label: 'Deactivate' },
  ],
  'customers-segments': [
    { id: 'user-edit', label: 'Edit', tone: 'primary' },
    { id: 'user-delete', label: 'Delete', tone: 'danger' },
    { id: 'user-deactivate', label: 'Deactivate' },
  ],

  // Orders & Returns
  'orders-all': [
    { id: 'order-view', label: 'View', tone: 'primary' },
    { id: 'order-edit', label: 'Edit' },
    { id: 'order-cancel', label: 'Cancel', tone: 'danger' },
  ],
  'orders-carts': [
    { id: 'order-view', label: 'View', tone: 'primary' },
    { id: 'order-edit', label: 'Edit' },
    { id: 'order-cancel', label: 'Cancel', tone: 'danger' },
  ],
  'orders-returns': [
    { id: 'order-view', label: 'View', tone: 'primary' },
    { id: 'order-edit', label: 'Edit' },
    { id: 'order-cancel', label: 'Cancel', tone: 'danger' },
  ],
  'orders-warranties': [
    { id: 'order-view', label: 'View', tone: 'primary' },
    { id: 'order-edit', label: 'Edit' },
    { id: 'order-cancel', label: 'Cancel', tone: 'danger' },
  ],

  // Shipping
  'shipping-carriers': [
    { id: 'shipment-view', label: 'View', tone: 'primary' },
    { id: 'shipment-edit', label: 'Edit' },
  ],
  'shipping-rate-quotes': [
    { id: 'shipment-view', label: 'View', tone: 'primary' },
    { id: 'shipment-edit', label: 'Edit' },
  ],
  'shipping-shipments': [
    { id: 'shipment-view', label: 'View', tone: 'primary' },
    { id: 'shipment-edit', label: 'Edit' },
  ],
  'shipping-export-docs': [
    { id: 'shipment-view', label: 'View', tone: 'primary' },
    { id: 'shipment-edit', label: 'Edit' },
  ],

  // Payments
  'payments-transactions': [
    { id: 'payment-view', label: 'View', tone: 'primary' },
  ],
  'payments-gift-cards': [
    { id: 'payment-view', label: 'View', tone: 'primary' },
  ],
  'payments-adjustments': [
    { id: 'payment-view', label: 'View', tone: 'primary' },
  ],

  // Marketing
  'marketing-segments': [
    { id: 'segment-edit', label: 'Edit', tone: 'primary' },
  ],
  'marketing-subscriptions': [
    { id: 'segment-edit', label: 'Edit', tone: 'primary' },
  ],
  'marketing-experiments': [
    { id: 'segment-edit', label: 'Edit', tone: 'primary' },
  ],

  // Analytics
  'analytics-daily-kpis': [
    { id: 'session-view', label: 'View', tone: 'primary' },
  ],
  'analytics-events': [
    { id: 'session-view', label: 'View', tone: 'primary' },
  ],
  'analytics-experiments': [
    { id: 'session-view', label: 'View', tone: 'primary' },
  ],
  'analytics-errors-performance': [
    { id: 'session-view', label: 'View', tone: 'primary' },
  ],

  // Operations / health
  'operations-outbox': [
    { id: 'recall-view', label: 'View', tone: 'primary' },
  ],
  'operations-audit-logs': [
    { id: 'recall-view', label: 'View', tone: 'primary' },
  ],
  'operations-recalls': [
    { id: 'recall-view', label: 'View', tone: 'primary' },
  ],
  'operations-docs': [
    { id: 'recall-view', label: 'View', tone: 'primary' },
  ],
};

// ==========================
// TABLE TITLES BY SUB-SECTION (override default label when showing dynamic tables)
// ==========================
export const tableNamesBySubSection = {
  'catalog-structure': 'Manage Departments',
  'catalog-products-variants': 'Manage Products',
  'catalog-attributes-tags': 'Manage Attributes & Tags',
  'catalog-collections': 'Manage Collections',
  'system-security.manage-access': 'Manage Roles',
  'pricing-price-lists': 'Manage Price Lists',
  'pricing-products': 'Manage Price List Items',
  'pricing-promotions': 'Manage Promotions',
  'pricing-tax-categories': 'Manage Tax Categories',
  'inventory-warehouses': 'Manage Warehouses',
  'stores-locations': 'Manage Store Locations',
  'inventory-stock': 'Manage Stock Items',
  'inventory-lots': 'Manage Lots',
  'customers-accounts': 'Manage Customer Accounts',
  'customers-addresses': 'Manage Customer Addresses',
  'orders-all': 'Manage Orders',
  'orders-carts': 'Manage Carts',
  'orders-returns': 'Manage Return Requests',
  'orders-warranties': 'Manage Warranties',
  'shipping-carriers': 'Manage Shipping Carriers',
  'shipping-rate-quotes': 'Manage Shipping Rate Quotes',
  'shipping-shipments': 'Manage Shipments',
  'payments-transactions': 'Manage Payment Transactions',
  'payments-gift-cards': 'Manage Gift Cards',
  'marketing-segments': 'Manage Customer Segments',
};

// ==========================
// PRIMARY CTA PER SUB-SECTION
// (for the right-aligned button in SectionSummary header)
// ==========================
export const primaryCtaBySubSection = {
  'system-security.manage-organizations': {
    id: 'create-organization',
    label: 'Create organization',
    intent: 'create',
    tables: ['Core.Organizations'],
  },
  'system-security.manage-users': {
    id: 'create-user',
    label: 'Create user',
    intent: 'create',
      tables: ['Core.Users'],
  },
    'system-security.manage-access': {
    id: 'create-role',
    label: 'Create Role',
    intent: 'create',
      tables: ['Security.Roles'],
  },

    

};
