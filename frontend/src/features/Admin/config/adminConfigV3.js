// config/adminConfigV3.js
// Clean configuration mapping exactly to database schema
// Mode: 'simple' (business users) | 'advanced' (technical users)

import {
  HiOutlineChartBar,
  HiOutlineCube,
  HiOutlineUsers,
  HiOutlineAdjustmentsVertical,
  HiOutlineTruck,
  HiOutlineBanknotes,
  HiOutlineShoppingCart,
  HiOutlineCog6Tooth,
} from 'react-icons/hi2';
import { PiShieldCheckBold } from 'react-icons/pi';
import { BsBoxes, BsGraphUp, BsMegaphone } from 'react-icons/bs';

// ═══════════════════════════════════════════════════════════════════════════
// DATABASE TABLE → API ENDPOINT MAPPING
// This is the master reference for all entities (matching actual backend routes)
// ═══════════════════════════════════════════════════════════════════════════
export const API_ENDPOINTS = {
  // Core & Security
  'organizations': '/api/organizations',
  'users': '/api/users',
  'roles': '/api/roles',
  'permissions': '/api/permissions',
  'role-permissions': '/api/role-permissions',

  // Customers
  'customer-accounts': '/api/customer-accounts',
  'customer-addresses': '/api/customer-addresses',
  'customer-lists': '/api/customer-lists',
  'customer-list-items': '/api/customer-list-items',
  'customer-subscriptions': '/api/customer-subscriptions',

  // Catalog
  'departments': '/api/departments-catalog',
  'categories': '/api/categories',
  'product-types': '/api/product-types',
  'products': '/api/products',
  'product-variants': '/api/product-variants',
  'product-suppliers': '/api/product-suppliers',
  'product-attribute-definitions': '/api/product-attribute-definitions',
  'product-attribute-values': '/api/product-attribute-values',
  'product-categories': '/api/product-category-placements',
  'product-bundles': '/api/product-bundles',
  'product-bundle-items': '/api/product-bundle-items',
  'product-media': '/api/product-media',
  'product-tags': '/api/product-tags',

  // Content
  'collections': '/api/collections',
  'collection-products': '/api/collection-products',

  // Pricing
  'price-lists': '/api/price-lists',
  'price-list-items': '/api/price-list-items',
  'promotions': '/api/promotions',
  'promotion-scopes': '/api/promotion-scopes',
  'tax-categories': '/api/tax-categories',

  // Inventory
  'warehouses': '/api/warehouses',
  'stock-items': '/api/stock-items',
  'inventory-reservations': '/api/inventory-reservations',
  'lots': '/api/lots',
  'lot-stock-items': '/api/lot-stock-items',

  // Stores
  'store-locations': '/api/store-locations',
  'store-hours': '/api/store-hours',

  // Sales
  'carts': '/api/carts',
  'orders': '/api/orders',
  // Child tables for orders/carts
  'cart-items': '/api/cart-items',
  'order-items': '/api/order-items',
  'order-status-history': '/api/order-status-history',
  'order-promotions': '/api/order-promotions',

  // Shipping
  'shipping-carriers': '/api/shipping-carriers',
  'shipping-charge-types': '/api/shipping-charge-types',
  'shipping-rate-quotes': '/api/shipping-rate-quotes',
  'shipping-rate-quote-charges': '/api/shipping-rate-quote-charges',
  'delivery-windows': '/api/delivery-windows',
  'shipments': '/api/shipments',
  'shipment-items': '/api/shipment-items',
  'shipment-item-lots': '/api/shipment-item-lots',
  'shipment-export-documents': '/api/shipment-export-documents',
  'shipment-charges': '/api/shipment-charges',

  // Payments
  'gift-cards': '/api/gift-cards',
  'payment-transactions': '/api/payment-transactions',

  // Returns
  'return-requests': '/api/return-requests',
  'return-request-items': '/api/return-request-items',
  'warranties': '/api/warranties',

  // Marketing
  'subscriptions': '/api/customer-subscriptions',
  'customer-segments': '/api/customer-segments',
  'segment-members': '/api/segment-members',

  // Operations
  'outbox-events': '/api/outbox-events',
  'audit-logs': '/api/audit-logs',
  'document-links': '/api/document-links',
  'product-recalls': '/api/product-recalls',

  // Analytics
  'sessions': '/api/sessions',
  'search-events': '/api/search-events',
  'visit-events': '/api/visit-events',
  'experiments': '/api/experiments',
  'experiment-variants': '/api/experiment-variants',
  'experiment-results': '/api/experiment-results',
  'error-events': '/api/error-events',
  'performance-events': '/api/performance-events',
  'daily-kpi-snapshots': '/api/daily-kpi-snapshots',
  'recommendation-analytics': '/api/recommendation-analytics',
};

// ═══════════════════════════════════════════════════════════════════════════
// ADMIN SECTIONS - Main navigation (matches database schemas)
// ═══════════════════════════════════════════════════════════════════════════
export const ADMIN_SECTIONS = [
  // ─────────────────────────────────────────────────────────────────────────
  // CORE & SECURITY
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'system',
    label: 'System & Security',
    schema: 'Core + Security',
    icon: PiShieldCheckBold,
    accent: '#6366f1',
    audience: 'both',
    description: 'Organizations, users, roles, and permissions.',
    subSections: [
      {
        id: 'organizations',
        label: 'Organizations',
        table: 'Core.Organizations',
        endpoint: 'organizations',
        description: 'Manage organizations/tenants.',
        audience: 'both',
      },
      {
        id: 'users',
        label: 'Users',
        table: 'Core.Users',
        endpoint: 'users',
        description: 'System users and accounts.',
        audience: 'both',
      },
      {
        id: 'roles',
        label: 'Roles',
        table: 'Security.Roles',
        endpoint: 'roles',
        description: 'Role definitions.',
        audience: 'advanced',
      },
      {
        id: 'permissions',
        label: 'Permissions',
        table: 'Security.Permissions',
        endpoint: 'permissions',
        description: 'Permission definitions.',
        audience: 'advanced',
      },
      {
        id: 'role-permissions',
        label: 'Role Permissions',
        table: 'Security.RolePermissions',
        endpoint: 'role-permissions',
        description: 'Assign permissions to roles.',
        audience: 'advanced',
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // CATALOG
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'catalog',
    label: 'Catalog',
    schema: 'Catalog + Content',
    icon: BsBoxes,
    accent: '#3b82f6',
    audience: 'both',
    description: 'Products, categories, collections, and attributes.',
    subSections: [
      {
        id: 'departments',
        label: 'Departments',
        table: 'Catalog.Departments',
        endpoint: 'departments',
        description: 'Top-level product departments.',
        audience: 'both',
      },
      {
        id: 'categories',
        label: 'Categories',
        table: 'Catalog.Categories',
        endpoint: 'categories',
        description: 'Category hierarchy.',
        audience: 'both',
      },
      {
        id: 'product-types',
        label: 'Product Types',
        table: 'Catalog.ProductTypes',
        endpoint: 'product-types',
        description: 'Product type definitions.',
        audience: 'advanced',
      },
      {
        id: 'products',
        label: 'Products',
        table: 'Catalog.Products',
        endpoint: 'products',
        description: 'All products.',
        audience: 'both',
      },
      {
        id: 'product-variants',
        label: 'Variants',
        table: 'Catalog.ProductVariants',
        endpoint: 'product-variants',
        description: 'Product SKU variants.',
        audience: 'both',
      },
      {
        id: 'product-bundles',
        label: 'Bundles',
        table: 'Catalog.ProductBundles',
        endpoint: 'product-bundles',
        description: 'Product bundles.',
        audience: 'both',
      },
      {
        id: 'product-bundle-items',
        label: 'Bundle Items',
        table: 'Catalog.ProductBundleItems',
        endpoint: 'product-bundle-items',
        description: 'Variants included in bundles.',
        audience: 'advanced',
      },
      {
        id: 'product-media',
        label: 'Media',
        table: 'Catalog.ProductMedia',
        endpoint: 'product-media',
        description: 'Product images and media.',
        audience: 'both',
      },
      {
        id: 'product-tags',
        label: 'Tags',
        table: 'Catalog.ProductTags',
        endpoint: 'product-tags',
        description: 'Product tags (NEW, LIMITED, etc.).',
        audience: 'advanced',
      },
      {
        id: 'product-attributes',
        label: 'Attributes',
        table: 'Catalog.ProductAttributeDefinitions',
        endpoint: 'product-attribute-definitions',
        description: 'Attribute definitions.',
        audience: 'advanced',
      },
      {
        id: 'product-attribute-values',
        label: 'Attribute Values',
        table: 'Catalog.ProductAttributeValues',
        endpoint: 'product-attribute-values',
        description: 'Product attribute values.',
        audience: 'advanced',
      },
      {
        id: 'product-suppliers',
        label: 'Suppliers',
        table: 'Catalog.ProductSuppliers',
        endpoint: 'product-suppliers',
        description: 'Supplier relationships.',
        audience: 'advanced',
      },
      {
        id: 'product-categories',
        label: 'Category Placements',
        table: 'Catalog.ProductCategories',
        endpoint: 'product-categories',
        description: 'Product-category mappings.',
        audience: 'advanced',
      },
      {
        id: 'collections',
        label: 'Collections',
        table: 'Content.Collections',
        endpoint: 'collections',
        description: 'Curated collections.',
        audience: 'both',
      },
      {
        id: 'collection-products',
        label: 'Collection Products',
        table: 'Content.CollectionProducts',
        endpoint: 'collection-products',
        description: 'Products in collections.',
        audience: 'advanced',
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // PRICING
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'pricing',
    label: 'Pricing',
    schema: 'Pricing',
    icon: HiOutlineBanknotes,
    accent: '#10b981',
    audience: 'both',
    description: 'Price lists, promotions, and tax categories.',
    subSections: [
      {
        id: 'price-lists',
        label: 'Price Lists',
        table: 'Pricing.PriceLists',
        endpoint: 'price-lists',
        description: 'Price list definitions.',
        audience: 'both',
      },
      {
        id: 'price-list-items',
        label: 'Price List Items',
        table: 'Pricing.PriceListItems',
        endpoint: 'price-list-items',
        description: 'Individual prices.',
        audience: 'advanced',
      },
      {
        id: 'promotions',
        label: 'Promotions',
        table: 'Pricing.Promotions',
        endpoint: 'promotions',
        description: 'Discount promotions.',
        audience: 'both',
      },
      {
        id: 'promotion-scopes',
        label: 'Promotion Scopes',
        table: 'Pricing.PromotionScopes',
        endpoint: 'promotion-scopes',
        description: 'Promotion targeting.',
        audience: 'advanced',
      },
      {
        id: 'tax-categories',
        label: 'Tax Categories',
        table: 'Pricing.TaxCategories',
        endpoint: 'tax-categories',
        description: 'Tax category definitions.',
        audience: 'advanced',
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // INVENTORY & STORES
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'inventory',
    label: 'Inventory & Stores',
    schema: 'Inventory + Stores',
    icon: HiOutlineCube,
    accent: '#f59e0b',
    audience: 'both',
    description: 'Warehouses, stock levels, and store locations.',
    subSections: [
      {
        id: 'warehouses',
        label: 'Warehouses',
        table: 'Inventory.Warehouses',
        endpoint: 'warehouses',
        description: 'Warehouse locations.',
        audience: 'both',
      },
      {
        id: 'stock-items',
        label: 'Stock Items',
        table: 'Inventory.StockItems',
        endpoint: 'stock-items',
        description: 'Current stock levels.',
        audience: 'both',
      },
      {
        id: 'inventory-reservations',
        label: 'Reservations',
        table: 'Inventory.InventoryReservations',
        endpoint: 'inventory-reservations',
        description: 'Stock reservations.',
        audience: 'advanced',
      },
      {
        id: 'lots',
        label: 'Lots',
        table: 'Inventory.Lots',
        endpoint: 'lots',
        description: 'Batch/lot tracking.',
        audience: 'advanced',
      },
      {
        id: 'lot-stock-items',
        label: 'Lot Stock',
        table: 'Inventory.LotStockItems',
        endpoint: 'lot-stock-items',
        description: 'Stock by lot.',
        audience: 'advanced',
      },
      {
        id: 'store-locations',
        label: 'Store Locations',
        table: 'Stores.StoreLocations',
        endpoint: 'store-locations',
        description: 'Physical stores.',
        audience: 'both',
      },
      {
        id: 'store-hours',
        label: 'Store Hours',
        table: 'Stores.StoreHours',
        endpoint: 'store-hours',
        description: 'Operating hours.',
        audience: 'both',
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // CUSTOMERS
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'customers',
    label: 'Customers',
    schema: 'Customers',
    icon: HiOutlineUsers,
    accent: '#8b5cf6',
    audience: 'both',
    description: 'Customer accounts and addresses.',
    subSections: [
      {
        id: 'customer-accounts',
        label: 'Accounts',
        table: 'Customers.CustomerAccounts',
        endpoint: 'customer-accounts',
        description: 'Customer profiles.',
        audience: 'both',
      },
      {
        id: 'customer-addresses',
        label: 'Addresses',
        table: 'Customers.CustomerAddresses',
        endpoint: 'customer-addresses',
        description: 'Customer addresses.',
        audience: 'both',
      },
      {
        id: 'customer-lists',
        label: 'Customer Lists',
        table: 'Customers.CustomerLists',
        endpoint: 'customer-lists',
        description: 'Wishlists and registries.',
        audience: 'advanced',
      },
      {
        id: 'customer-list-items',
        label: 'List Items',
        table: 'Customers.CustomerListItems',
        endpoint: 'customer-list-items',
        description: 'Products saved to customer lists.',
        audience: 'advanced',
      },
      {
        id: 'customer-subscriptions',
        label: 'Subscriptions',
        table: 'Marketing.Subscriptions',
        endpoint: 'customer-subscriptions',
        description: 'Marketing opt-ins.',
        audience: 'advanced',
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // SALES & ORDERS
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'orders',
    label: 'Orders',
    schema: 'Sales',
    icon: HiOutlineShoppingCart,
    accent: '#ef4444',
    audience: 'both',
    description: 'Carts, orders, returns, and warranties.',
    subSections: [
      {
        id: 'carts',
        label: 'Carts',
        table: 'Sales.Carts',
        endpoint: 'carts',
        description: 'Active shopping carts.',
        audience: 'both',
      },
      {
        id: 'cart-items',
        label: 'Cart Items',
        table: 'Sales.CartItems',
        endpoint: 'cart-items',
        description: 'Line items inside carts.',
        audience: 'advanced',
      },
      {
        id: 'orders',
        label: 'Orders',
        table: 'Sales.Orders',
        endpoint: 'orders',
        description: 'All orders.',
        audience: 'both',
      },
      {
        id: 'order-items',
        label: 'Order Items',
        table: 'Sales.OrderItems',
        endpoint: 'order-items',
        description: 'Line items for orders (OrderItems).',
        audience: 'advanced',
      },
      {
        id: 'order-status-history',
        label: 'Order Status History',
        table: 'Sales.OrderStatusHistory',
        endpoint: 'order-status-history',
        description: 'Order status history records.',
        audience: 'advanced',
      },
      {
        id: 'order-promotions',
        label: 'Order Promotions',
        table: 'Sales.OrderPromotions',
        endpoint: 'order-promotions',
        description: 'Promotions applied to orders.',
        audience: 'advanced',
      },
      {
        id: 'return-requests',
        label: 'Returns',
        table: 'Returns.ReturnRequests',
        endpoint: 'return-requests',
        description: 'Return requests.',
        audience: 'both',
      },
      {
        id: 'return-request-items',
        label: 'Return Items',
        table: 'Returns.ReturnRequestItems',
        endpoint: 'return-request-items',
        description: 'Items in return requests.',
        audience: 'advanced',
      },
      {
        id: 'warranties',
        label: 'Warranties',
        table: 'Returns.Warranties',
        endpoint: 'warranties',
        description: 'Product warranties.',
        audience: 'advanced',
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // SHIPPING
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'shipping',
    label: 'Shipping',
    schema: 'Shipping',
    icon: HiOutlineTruck,
    accent: '#06b6d4',
    audience: 'both',
    description: 'Carriers, shipments, and shipping configuration.',
    subSections: [
      {
        id: 'shipping-carriers',
        label: 'Carriers',
        table: 'Shipping.ShippingCarriers',
        endpoint: 'shipping-carriers',
        description: 'Shipping carrier setup.',
        audience: 'both',
      },
      {
        id: 'shipments',
        label: 'Shipments',
        table: 'Shipping.Shipments',
        endpoint: 'shipments',
        description: 'All shipments.',
        audience: 'both',
      },
      {
        id: 'shipment-items',
        label: 'Shipment Items',
        table: 'Shipping.ShipmentItems',
        endpoint: 'shipment-items',
        description: 'Items included in shipments.',
        audience: 'both',
      },
      {
        id: 'shipping-rate-quotes',
        label: 'Rate Quotes',
        table: 'Shipping.ShippingRateQuotes',
        endpoint: 'shipping-rate-quotes',
        description: 'Shipping quotes.',
        audience: 'advanced',
      },
      {
        id: 'shipping-rate-quote-charges',
        label: 'Rate Quote Charges',
        table: 'Shipping.ShippingRateQuoteCharges',
        endpoint: 'shipping-rate-quote-charges',
        description: 'Charges for shipping rate quotes.',
        audience: 'advanced',
      },
      {
        id: 'delivery-windows',
        label: 'Delivery Windows',
        table: 'Shipping.DeliveryWindows',
        endpoint: 'delivery-windows',
        description: 'Delivery time windows for orders.',
        audience: 'advanced',
      },
      {
        id: 'shipping-charge-types',
        label: 'Charge Types',
        table: 'Shipping.ShippingChargeTypes',
        endpoint: 'shipping-charge-types',
        description: 'Charge type definitions.',
        audience: 'advanced',
      },
      {
        id: 'shipment-charges',
        label: 'Shipment Charges',
        table: 'Shipping.ShipmentCharges',
        endpoint: 'shipment-charges',
        description: 'Charges on shipments.',
        audience: 'advanced',
      },
      {
        id: 'shipment-item-lots',
        label: 'Shipment Lots',
        table: 'Shipping.ShipmentItemLots',
        endpoint: 'shipment-item-lots',
        description: 'Lot tracking for shipments.',
        audience: 'advanced',
      },
      {
        id: 'shipment-export-documents',
        label: 'Export Documents',
        table: 'Shipping.ShipmentExportDocuments',
        endpoint: 'shipment-export-documents',
        description: 'Export documentation.',
        audience: 'advanced',
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // PAYMENTS
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'payments',
    label: 'Payments',
    schema: 'Payments',
    icon: HiOutlineBanknotes,
    accent: '#22c55e',
    audience: 'both',
    description: 'Payment transactions and gift cards.',
    subSections: [
      {
        id: 'payment-transactions',
        label: 'Transactions',
        table: 'Payments.PaymentTransactions',
        endpoint: 'payment-transactions',
        description: 'Payment records.',
        audience: 'both',
      },
      {
        id: 'gift-cards',
        label: 'Gift Cards',
        table: 'Payments.GiftCards',
        endpoint: 'gift-cards',
        description: 'Gift card management.',
        audience: 'both',
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // MARKETING
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'marketing',
    label: 'Marketing',
    schema: 'Marketing',
    icon: BsMegaphone,
    accent: '#ec4899',
    audience: 'both',
    description: 'Customer segments and subscriptions.',
    subSections: [
      {
        id: 'customer-segments',
        label: 'Segments',
        table: 'Marketing.CustomerSegments',
        endpoint: 'customer-segments',
        description: 'Customer segments.',
        audience: 'both',
      },
      {
        id: 'segment-members',
        label: 'Segment Members',
        table: 'Marketing.SegmentMembers',
        endpoint: 'segment-members',
        description: 'Segment membership.',
        audience: 'advanced',
      },
      {
        id: 'subscriptions',
        label: 'Subscriptions',
        table: 'Marketing.Subscriptions',
        endpoint: 'subscriptions',
        description: 'Marketing opt-ins.',
        audience: 'advanced',
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // OPERATIONS
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'operations',
    label: 'Operations',
    schema: 'Operations',
    icon: HiOutlineCog6Tooth,
    accent: '#64748b',
    audience: 'advanced',
    description: 'Audit logs, outbox, recalls, and documents.',
    subSections: [
      {
        id: 'audit-logs',
        label: 'Audit Logs',
        table: 'Operations.AuditLogs',
        endpoint: 'audit-logs',
        description: 'System audit trail.',
        audience: 'advanced',
      },
      {
        id: 'outbox-events',
        label: 'Outbox Events',
        table: 'Operations.OutboxEvents',
        endpoint: 'outbox-events',
        description: 'Event outbox queue.',
        audience: 'advanced',
      },
      {
        id: 'product-recalls',
        label: 'Product Recalls',
        table: 'Operations.ProductRecalls',
        endpoint: 'product-recalls',
        description: 'Recall campaigns.',
        audience: 'advanced',
      },
      {
        id: 'document-links',
        label: 'Documents',
        table: 'Operations.DocumentLinks',
        endpoint: 'document-links',
        description: 'Document references.',
        audience: 'advanced',
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // ANALYTICS
  // ─────────────────────────────────────────────────────────────────────────
  {
    id: 'analytics',
    label: 'Analytics',
    schema: 'Analytics',
    icon: BsGraphUp,
    accent: '#f97316',
    audience: 'both',
    description: 'KPIs, sessions, experiments, and performance.',
    subSections: [
      {
        id: 'daily-kpi-snapshots',
        label: 'Daily KPIs',
        table: 'Analytics.DailyKpiSnapshots',
        endpoint: 'daily-kpi-snapshots',
        description: 'Daily business metrics.',
        audience: 'both',
      },
      {
        id: 'sessions',
        label: 'Sessions',
        table: 'Analytics.Sessions',
        endpoint: 'sessions',
        description: 'User sessions.',
        audience: 'advanced',
      },
      {
        id: 'search-events',
        label: 'Search Events',
        table: 'Analytics.SearchEvents',
        endpoint: 'search-events',
        description: 'Search analytics.',
        audience: 'advanced',
      },
      {
        id: 'visit-events',
        label: 'Visit Events',
        table: 'Analytics.VisitEvents',
        endpoint: 'visit-events',
        description: 'Page views and events.',
        audience: 'advanced',
      },
      {
        id: 'experiments',
        label: 'Experiments',
        table: 'Analytics.Experiments',
        endpoint: 'experiments',
        description: 'A/B test definitions.',
        audience: 'advanced',
      },
      {
        id: 'experiment-variants',
        label: 'Experiment Variants',
        table: 'Analytics.ExperimentVariants',
        endpoint: 'experiment-variants',
        description: 'Test variants.',
        audience: 'advanced',
      },
      {
        id: 'experiment-results',
        label: 'Experiment Results',
        table: 'Analytics.ExperimentExposures',
        endpoint: 'experiment-results',
        description: 'Test results.',
        audience: 'advanced',
      },
      {
        id: 'recommendation-analytics',
        label: 'Recommendations',
        table: 'Analytics.RecommendationImpressions',
        endpoint: 'recommendation-analytics',
        description: 'Recommendation impressions and clicks.',
        audience: 'advanced',
      },
      {
        id: 'error-events',
        label: 'Error Events',
        table: 'Analytics.ErrorEvents',
        endpoint: 'error-events',
        description: 'Error tracking.',
        audience: 'advanced',
      },
      {
        id: 'performance-events',
        label: 'Performance Events',
        table: 'Analytics.PerformanceEvents',
        endpoint: 'performance-events',
        description: 'Page performance.',
        audience: 'advanced',
      },
    ],
  },
];

// Export alias for compatibility
export { ADMIN_SECTIONS as ADMIN_SECTIONS_V2 };

// ═══════════════════════════════════════════════════════════════════════════
// HELPER FUNCTIONS
// ═══════════════════════════════════════════════════════════════════════════

/**
 * Get API endpoint for a sub-section
 * @param {string} subSectionId
 * @returns {string | null}
 */
export const getEndpoint = (subSectionId) => {
  for (const section of ADMIN_SECTIONS) {
    const sub = section.subSections.find(s => s.id === subSectionId);
    if (sub?.endpoint) {
      return API_ENDPOINTS[sub.endpoint] || `/api/${sub.endpoint}`;
    }
  }
  return null;
};

/**
 * Get sub-section by ID
 * @param {string} subSectionId
 * @returns {Object | null}
 */
export const getSubSection = (subSectionId) => {
  for (const section of ADMIN_SECTIONS) {
    const sub = section.subSections.find(s => s.id === subSectionId);
    if (sub) return sub;
  }
  return null;
};

/**
 * Get table name for display
 * @param {string} subSectionId
 * @returns {string}
 */
export const getTableName = (subSectionId) => {
  const sub = getSubSection(subSectionId);
  return sub?.label || '';
};

// Alias
export const getTableTitle = getTableName;

/**
 * Filter sections by mode
 * @param {'simple' | 'advanced'} mode
 * @returns {Array}
 */
export const filterSectionsByMode = (mode) => {
  return ADMIN_SECTIONS
    .filter(section => section.audience === mode || section.audience === 'both')
    .map(section => ({
      ...section,
      subSections: section.subSections.filter(
        sub => sub.audience === mode || sub.audience === 'both'
      ),
    }))
    .filter(section => section.subSections.length > 0);
};

/**
 * Get quick actions for a sub-section
 * Removed "View All" and "Add New" - these are redundant with Primary CTA and default view
 * @param {string} _subSectionId
 * @param {'simple' | 'advanced'} _mode
 * @returns {Array}
 */
export const getQuickActions = (_subSectionId, _mode) => {
  // No quick actions needed - the table already shows all items
  // and the Primary CTA handles "Add New"
  return [];
};

/**
 * Get row actions for a sub-section
 * @param {string} subSectionId
 * @param {'simple' | 'advanced'} _mode
 * @returns {Array}
 */
export const getRowActions = (subSectionId, mode) => {
  // Read-only entities - no Edit/Delete actions (system/audit tables only)
  const readOnlyEntities = [
    'audit-logs', 'outbox-events', 'error-events', 'performance-events',
    'visit-events', 'search-events', 'sessions', 'experiment-results',
    'daily-kpi-snapshots', 'segment-members', 'recommendation-analytics',
    'product-attribute-values', 'tax-category-products', 'recall-impacted-shipments'
  ];

  // Read-only entities - no actions
  if (readOnlyEntities.includes(subSectionId)) {
    return [];
  }

  // In 'simple' mode we only show Edit (no destructive actions).
  // In 'advanced' mode show both Edit + Delete.
  if (mode === 'simple') {
    return [{ id: 'edit', label: 'Edit', tone: 'primary' }];
  }

  return [
    { id: 'edit', label: 'Edit', tone: 'primary' },
    { id: 'delete', label: 'Delete', tone: 'danger' },
  ];
};

/**
 * Get primary CTA for a sub-section (the main Add button above the table)
 * @param {string} subSectionId
 * @returns {Object | null}
 */
export const getPrimaryCta = (subSectionId) => {
  // Read-only entities - no Add button (system/audit tables only)
  const noCreateEntities = [
    'audit-logs', 'outbox-events', 'error-events', 'performance-events',
    'visit-events', 'search-events', 'sessions', 'experiment-results',
    'daily-kpi-snapshots', 'segment-members', 'recommendation-analytics',
    'product-categories', 'product-attribute-values', 'tax-category-products',
    'recall-impacted-shipments'
  ];

  if (noCreateEntities.includes(subSectionId)) {
    return null;
  }

  const sub = getSubSection(subSectionId);
  if (!sub) return null;

  return {
    id: `add-${subSectionId}`,
    label: `+ Add ${sub.label}`,
    action: 'openModal',
    entityType: subSectionId,
  };
};

export default ADMIN_SECTIONS;
