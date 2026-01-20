// config/adminSections.js
import {
  HiOutlineChartBar,
  HiOutlineCube,
  HiOutlineUsers,
  HiOutlineAdjustmentsVertical,
  HiOutlineTruck,
  HiOutlineBanknotes,
  HiOutlineArrowTrendingUp,
} from 'react-icons/hi2';
import { PiShieldCheckBold } from 'react-icons/pi';
import { BsClipboardData, BsGlobe2, BsBoxes } from 'react-icons/bs';

export const ADMIN_SECTIONS = [
  {
    id: 'overview',
    label: 'Overview',
    schema: 'Global',
    icon: HiOutlineChartBar,
    accent: '#7357ff',
    description:
      'Pulse across every schema with anomaly watchlists and SLA monitors.',
    subSections: [
      {
        id: 'overview-global-statistics',
        label: 'Statistics',
        description: 'Statistics by each schema.',
      },
      {
        id: 'overview-global-health',
        label: 'Global health',
        description: 'Cross-schema KPIs and uptime across all tenants.',
      },
      {
        id: 'overview-catalog-health',
        label: 'Catalog health',
        description: 'Missing data, broken media, and publish errors.',
      },
      {
        id: 'overview-operational-alerts',
        label: 'Operational alerts',
        description: 'Critical queues, outbox drains, and failing jobs.',
      },
    ],
  },
  {
    id: 'system-security',
    label: 'System / Organization & Security',
    schema: 'System, Organization, Security',
    icon: PiShieldCheckBold,
    accent: '#ff8a4a',
    description: 'Tenants, policies, access controls, and compliance posture.',
    subSections: [
      {
        // 🔁 aligned with sectionData/contextualQuickActions/rowActionsByKey
        id: 'system-security.manage-organizations',
        label: 'Manage organizations',
        description:
          'Create / edit / deactivate organizations (brand, vendor, 3PL) and legal details.',
      },
      {
        id: 'system-security.manage-users',
        label: 'Manage internal users',
        description:
          'Create users, reset details, deactivate / delete accounts.',
      },
      {
        id: 'system-security.manage-access',
        label: 'Manage role-based access',
        description: 'CRUD roles & permissions; assign privileges to roles.',
      },
      {
        id: 'system-security.audit-docs',
        label: 'Audit & system docs',
        description: 'Audit logs and system documents / SOP links.',
      },
    ],
  },
  {
    id: 'catalog-content',
    label: 'Catalog & Content Management',
    schema: 'Catalog, Content',
    icon: BsBoxes,
    accent: '#4e8cff',
    description: 'Departments, categories, PDP content, and asset governance.',
    subSections: [
      {
        id: 'catalog-structure',
        label: 'Catalog structure',
        description:
          'Departments, categories, product types, and tax categories.',
      },
      {
        id: 'catalog-products-variants',
        label: 'Products, variants & suppliers',
        description: 'SKU roots, variants, suppliers, and lifecycle status.',
      },
      {
        id: 'catalog-attributes-tags',
        label: 'Attributes & tags',
        description: 'Attribute definitions, values, and product tags.',
      },
      {
        id: 'catalog-collections',
        label: 'Collections & placements',
        description: 'Collections, homepage placements, and content groupings.',
      },
    ],
  },
  {
    id: 'pricing-promotions',
    label: 'Pricing & Promotions',
    schema: 'Pricing, Promotions',
    icon: HiOutlineAdjustmentsVertical,
    accent: '#ffb347',
    description: 'Price lists, promotions, tax rules, and override workflows.',
    subSections: [
      {
        id: 'pricing-price-lists',
        label: 'Price lists',
        description: 'Country, currency, and channel-aware price lists.',
      },
      {
        id: 'pricing-products',
        label: 'Price list items',
        description: 'Variant-level pricing and compare-at prices.',
      },
      {
        id: 'pricing-promotions',
        label: 'Promotions & scopes',
        description: 'Promotion rules, codes, and target scopes.',
      },
      {
        id: 'pricing-tax-categories',
        label: 'Tax categories',
        description: 'Tax category definitions for export rules.',
      },
    ],
  },
  {
    id: 'inventory-stores',
    label: 'Inventory, Warehouses & Stores',
    schema: 'Inventory, Warehouses, Stores',
    icon: HiOutlineCube,
    accent: '#32d583',
    description:
      'Warehouses, stores, safety buffers, and omnichannel availability.',
    subSections: [
      {
        id: 'inventory-warehouses',
        label: 'Warehouses',
        description: 'Warehouse definitions and configuration.',
      },
      {
        id: 'inventory-stock',
        label: 'Stock items',
        description: 'On-hand, reserved, and safety stock by variant.',
      },
      {
        id: 'inventory-lots',
        label: 'Lot / batch tracking',
        description:
          'Lots and lot-level inventory for regulated / perishable goods.',
      },
      {
        id: 'stores-locations',
        label: 'Stores & hours',
        description: 'Store locations, addresses, and opening hours.',
      },
    ],
  },
  {
    id: 'customers-b2b',
    label: 'Customers & B2B Accounts',
    schema: 'Customers, B2B',
    icon: HiOutlineUsers,
    accent: '#00c6b6',
    description:
      'Accounts, contacts, tiers, contracts, and B2B entitlements.',
    subSections: [
      {
        id: 'customers-accounts',
        label: 'Customer accounts',
        description: 'Profiles, loyalty tiers, and business flags.',
      },
      {
        id: 'customers-addresses',
        label: 'Addresses & contacts',
        description: 'Customer address book and default addresses.',
      },
      {
        id: 'customers-subscriptions',
        label: 'Marketing subscriptions',
        description: 'Per-channel opt-ins and consent.',
      },
      {
        id: 'customers-segments',
        label: 'Customer segments',
        description: 'Segments and membership for targeting.',
      },
    ],
  },
  {
    id: 'orders-returns',
    label: 'Orders, Carts & Returns',
    schema: 'Orders, Carts, Returns',
    icon: HiOutlineArrowTrendingUp,
    accent: '#ff5d8f',
    description: 'Carts, orders, returns, warranties, and lifecycle tracking.',
    subSections: [
      {
        id: 'orders-all',
        label: 'Orders',
        description: 'Order lifecycle, status history, and totals.',
      },
      {
        id: 'orders-carts',
        label: 'Carts',
        description: 'Active and abandoned carts for support.',
      },
      {
        id: 'orders-returns',
        label: 'Returns',
        description: 'Return requests and item-level actions.',
      },
      {
        id: 'orders-warranties',
        label: 'Warranties',
        description: 'Warranty terms tied to order lines.',
      },
    ],
  },
  {
    id: 'shipping-logistics',
    label: 'Shipping & Export Logistics',
    schema: 'Shipping, Logistics',
    icon: HiOutlineTruck,
    accent: '#00a3ff',
    description: 'Carriers, lanes, export docs, and shipment telemetry.',
    subSections: [
      {
        id: 'shipping-carriers',
        label: 'Carriers & charge types',
        description: 'Carriers and shipping charge configurations.',
      },
      {
        id: 'shipping-rate-quotes',
        label: 'Rate quotes',
        description: 'Rate quotes and charge breakdowns per order.',
      },
      {
        id: 'shipping-shipments',
        label: 'Shipments',
        description: 'Shipments, tracking, and delivery windows.',
      },
      {
        id: 'shipping-export-docs',
        label: 'Export docs & charges',
        description: 'Export documents, duties, and shipment charges.',
      },
    ],
  },
  {
    id: 'payments-finance',
    label: 'Payments & Finance',
    schema: 'Payments, Finance',
    icon: HiOutlineBanknotes,
    accent: '#16a34a',
    description:
      'Transactions, settlements, reconciliation, and risk controls.',
    subSections: [
      {
        id: 'payments-transactions',
        label: 'Payment transactions',
        description: 'Authorizations, captures, refunds, and failures.',
      },
      {
        id: 'payments-gift-cards',
        label: 'Gift cards',
        description: 'Gift card lifecycle and balances.',
      },
      {
        id: 'payments-adjustments',
        label: 'Adjustments & write-offs',
        description: 'Manual changes with audit requirements.',
      },
    ],
  },
  {
    id: 'marketing-segmentation',
    label: 'Marketing, Segmentation & Promotions',
    schema: 'Marketing, Segmentation',
    icon: BsGlobe2,
    accent: '#f472b6',
    description:
      'Segments, personalization, campaign pushes, and experiments.',
    subSections: [
      {
        id: 'marketing-segments',
        label: 'Segments',
        description: 'Audience segments and membership.',
      },
      {
        id: 'marketing-subscriptions',
        label: 'Subscriptions & consent',
        description: 'Marketing opt-in state by channel.',
      },
      {
        id: 'marketing-experiments',
        label: 'Experiments',
        description: 'A/B tests and variant configurations.',
      },
    ],
  },
  {
    id: 'analytics-monitoring',
    label: 'Analytics & Monitoring',
    schema: 'Analytics, Monitoring',
    icon: HiOutlineChartBar,
    accent: '#8b5cf6',
    description: 'Dashboards, KPIs, anomaly monitors, and diagnostics.',
    subSections: [
      {
        id: 'analytics-daily-kpis',
        label: 'Daily KPIs',
        description: 'Revenue, orders, and visitor metrics by day.',
      },
      {
        id: 'analytics-events',
        label: 'Events & funnels',
        description:
          'Sessions, visits, search events, and conversion funnels.',
      },
      {
        id: 'analytics-experiments',
        label: 'Experiment results',
        description: 'Variant performance across KPIs.',
      },
      {
        id: 'analytics-errors-performance',
        label: 'Errors & performance',
        description: 'Error logs and page performance metrics.',
      },
    ],
  },
  {
    id: 'operations-health',
    label: 'Operations, Recalls & System Health',
    schema: 'Operations, Recalls',
    icon: BsClipboardData,
    accent: '#0ea5e9',
    description:
      'Recalls, outbox drains, playbooks, and system health alerts.',
    subSections: [
      {
        id: 'operations-outbox',
        label: 'Outbox events',
        description: 'Integration and event outbox monitoring.',
      },
      {
        id: 'operations-audit-logs',
        label: 'Audit logs',
        description: 'Entity change history across the platform.',
      },
      {
        id: 'operations-recalls',
        label: 'Product recalls',
        description: 'Recall campaigns linked to products and lots.',
      },
      {
        id: 'operations-docs',
        label: 'Docs & playbooks',
        description: 'Operational runbooks and reference documents.',
      },
    ],
  },
];
