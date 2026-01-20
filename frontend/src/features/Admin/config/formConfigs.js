// config/formConfigs.js
// Form configurations for each entity type
// Maps to database schema and API endpoints

import { API_ENDPOINTS } from './adminConfigV3';

/**
 * Field types supported:
 * - text: Single line text input
 * - textarea: Multi-line text input
 * - number: Numeric input
 * - decimal: Decimal number input
 * - email: Email input with validation
 * - date: Date picker
 * - datetime: DateTime picker
 * - select: Dropdown with static options
 * - lookup: Dropdown that fetches from API
 * - toggle: Boolean switch
 * - hidden: Hidden field (for IDs etc)
 */

// ═══════════════════════════════════════════════════════════════════════════
// FORM CONFIGURATIONS BY ENTITY TYPE
// ═══════════════════════════════════════════════════════════════════════════

export const FORM_CONFIGS = {
  // ─────────────────────────────────────────────────────────────────────────
  // CORE & SECURITY
  // ─────────────────────────────────────────────────────────────────────────
  'organizations': {
    title: 'Organization',
    endpoint: API_ENDPOINTS['organizations'],
    // schema: Core.Organizations (DisplayName unique, LegalName/DisplayName varchar(256), OrganizationType varchar(30), CountryCode char(2))
    uniqueFields: ['displayName'],
    sections: [
      {
        title: 'Basic Information',
        fields: [
          { name: 'organizationType', label: 'Organization Type', type: 'select', required: true,
            options: ['RETAIL_BRAND', 'MARKETPLACE', '3PL', 'SUPPLIER', 'DISTRIBUTOR'],
            allowCustom: true, placeholder: 'Select or create a type', maxLength: 50 },
          { name: 'legalName', label: 'Legal Name', type: 'text', required: true, placeholder: 'Full legal business name', maxLength: 200 },
          { name: 'displayName', label: 'Display Name', type: 'text', required: true, placeholder: 'Brand name', maxLength: 100 },
          { name: 'countryCode', label: 'Country Code', type: 'text', required: true, placeholder: 'e.g. LK, US, UK', maxLength: 2 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'users': {
    title: 'User',
    endpoint: API_ENDPOINTS['users'],
    // schema: Core.Users (Email unique, Email varchar(320), GivenName/FamilyName varchar(128))
    uniqueFields: ['email'],
    sections: [
      {
        title: 'User Details',
        fields: [
          { name: 'organizationId', label: 'Organization', type: 'lookup', required: true,
            endpoint: '/api/organizations', valueField: 'organizationId', displayField: 'displayName',
            // enables "Create new organization" modal flow - references FORM_CONFIGS key
            createEntity: 'organizations' },
          { name: 'email', label: 'Email', type: 'email', required: true, placeholder: 'user@example.com', maxLength: 320 },
          { name: 'passwordHash', label: 'Password', type: 'password', required: true, placeholder: 'Enter password' },
          { name: 'firstName', label: 'First Name', type: 'text', required: true, maxLength: 128 },
          { name: 'lastName', label: 'Last Name', type: 'text', required: true, maxLength: 128 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'roles': {
    title: 'Role',
    endpoint: API_ENDPOINTS['roles'],
    // schema: Security.Roles (Name varchar(100), unique per OrganizationScopeId)
    uniqueFields: ['name'],
    sections: [
      {
        title: 'Role Details',
        fields: [
          { name: 'organizationScopeId', label: 'Organization', type: 'lookup',
            endpoint: '/api/organizations', valueField: 'organizationId', displayField: 'displayName',
            // allow creating organizations from the lookup
            createEntity: 'organizations',
            placeholder: 'Leave empty for global role' },
          { name: 'name', label: 'Role Name', type: 'text', required: true, placeholder: 'e.g. Admin, Manager' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'permissions': {
    title: 'Permission',
    endpoint: API_ENDPOINTS['permissions'],
    // schema: Security.Permissions (Code varchar(120) unique)
    uniqueFields: ['code'],
    sections: [
      {
        title: 'Permission Details',
        fields: [
          { name: 'code', label: 'Code', type: 'text', required: true, placeholder: 'e.g. ORDER_MANAGE', maxLength: 120 },
          { name: 'description', label: 'Description', type: 'textarea', placeholder: 'What this permission allows' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'role-permissions': {
    title: 'Role Permission',
    endpoint: API_ENDPOINTS['role-permissions'],
    sections: [
      {
        title: 'Assign Permission to Role',
        fields: [
          { name: 'roleId', label: 'Role', type: 'lookup', required: true,
            endpoint: '/api/roles', valueField: 'roleId', displayField: 'name',
            createEntity: 'roles', placeholder: 'Select role' },
          { name: 'permissionId', label: 'Permission', type: 'lookup', required: true,
            endpoint: '/api/permissions', valueField: 'permissionId', displayField: 'code',
            createEntity: 'permissions', placeholder: 'Select permission' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // CUSTOMERS
  // ─────────────────────────────────────────────────────────────────────────
  'customer-accounts': {
    title: 'Customer Account',
    endpoint: API_ENDPOINTS['customer-accounts'],
    sections: [
      {
        title: 'Personal Information',
        fields: [
          { name: 'email', label: 'Email', type: 'email', required: true, maxLength: 320 },
          { name: 'firstName', label: 'First Name', type: 'text', required: true, maxLength: 128 },
          { name: 'lastName', label: 'Last Name', type: 'text', required: true, maxLength: 128 },
          { name: 'phoneNumber', label: 'Phone Number', type: 'text' },
        ],
      },
      {
        title: 'Account Settings',
        fields: [
          { name: 'preferredLanguage', label: 'Preferred Language', type: 'select',
            options: ['en', 'si', 'ta'], defaultValue: 'en' },
          { name: 'preferredCurrency', label: 'Preferred Currency', type: 'select',
            options: ['LKR', 'USD', 'EUR', 'GBP'], defaultValue: 'LKR' },
          { name: 'loyaltyTier', label: 'Loyalty Tier', type: 'select',
            options: ['NONE', 'BRONZE', 'SILVER', 'GOLD', 'PLATINUM'], defaultValue: 'NONE' },
          { name: 'marketingOptIn', label: 'Marketing Opt-in', type: 'checkbox', checkboxLabel: 'Receive marketing emails' },
          { name: 'isBusiness', label: 'Business Account', type: 'checkbox', checkboxLabel: 'Is this a business account?' },
          { name: 'businessName', label: 'Business Name', type: 'text', maxLength: 256, dependsOn: 'isBusiness' },
          { name: 'taxRegistrationNumber', label: 'Tax Registration Number', type: 'text', maxLength: 64 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'customer-addresses': {
    title: 'Customer Address',
    endpoint: API_ENDPOINTS['customer-addresses'],
    sections: [
      {
        title: 'Address Details',
        fields: [
          { name: 'customerId', label: 'Customer', type: 'lookup', required: true,
            endpoint: '/api/customer-accounts', valueField: 'customerId', displayField: 'email',
            createEntity: 'customer-accounts' },
          { name: 'addressType', label: 'Address Type', type: 'select', required: true,
            options: ['BILLING', 'SHIPPING', 'BOTH'] },
          { name: 'addressLine1', label: 'Address Line 1', type: 'text', required: true, maxLength: 200 },
          { name: 'addressLine2', label: 'Address Line 2', type: 'text', maxLength: 200 },
          { name: 'city', label: 'City', type: 'text', required: true, maxLength: 100 },
          { name: 'region', label: 'Region', type: 'text', maxLength: 100, placeholder: 'State / Province' },
          { name: 'postalCode', label: 'Postal Code', type: 'text', maxLength: 20 },
          { name: 'countryCode', label: 'Country Code', type: 'text', required: true, maxLength: 2 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  'customer-lists': {
    title: 'Customer List',
    endpoint: API_ENDPOINTS['customer-lists'],
    sections: [
      {
        title: 'List Details',
        fields: [
          { name: 'customerId', label: 'Customer', type: 'lookup', required: true,
            endpoint: '/api/customer-accounts', valueField: 'customerId', displayField: 'email',
            createEntity: 'customer-accounts' },
          { name: 'listType', label: 'List Type', type: 'select', required: true,
            options: ['WISHLIST', 'REGISTRY'], defaultValue: 'WISHLIST' },
          { name: 'name', label: 'List Name', type: 'text', required: true, maxLength: 150,
            placeholder: 'e.g. Wedding Registry' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'customer-list-items': {
    title: 'List Item',
    endpoint: API_ENDPOINTS['customer-list-items'],
    sections: [
      {
        title: 'Item Details',
        fields: [
          { name: 'listId', label: 'Customer List', type: 'lookup', required: true,
            endpoint: '/api/customer-lists', valueField: 'listId', displayField: 'name',
            placeholder: 'Select a wishlist or registry' },
          { name: 'productVariantId', label: 'Product Variant', type: 'lookup', required: true,
            endpoint: '/api/product-variants', valueField: 'productVariantId', displayField: 'sku',
            placeholder: 'Select a product variant' },
          { name: 'quantity', label: 'Quantity', type: 'number', defaultValue: 1, min: 1 },
          { name: 'note', label: 'Note', type: 'textarea', maxLength: 400 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  // CATALOG
  // ─────────────────────────────────────────────────────────────────────────
  'departments': {
    title: 'Department',
    endpoint: API_ENDPOINTS['departments'],
    // schema: Catalog.Departments (Slug varchar(200) unique)
    uniqueFields: ['slug'],
    sections: [
      {
        title: 'Department Details',
        fields: [
          { name: 'name', label: 'Name', type: 'text', required: true, placeholder: 'e.g. Home, Fashion', maxLength: 200 },
          { name: 'slug', label: 'URL Slug', type: 'text', required: true, placeholder: 'e.g. home-furniture', maxLength: 200 },
          { name: 'displayOrder', label: 'Display Order', type: 'number', defaultValue: 0 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'categories': {
    title: 'Category',
    endpoint: API_ENDPOINTS['categories'],
    // schema: Catalog.Categories (Slug varchar(200) unique)
    uniqueFields: ['slug'],
    sections: [
      {
        title: 'Category Details',
        fields: [
          { name: 'departmentId', label: 'Department', type: 'lookup', required: true,
            endpoint: '/api/departments-catalog', valueField: 'departmentId', displayField: 'name',
            createEntity: 'departments',
            selectTransforms: [{ target: 'departmentName', sourceField: 'name' }] },
          { name: 'title', label: 'Title', type: 'lookup', required: false, placeholder: 'Menu title (e.g. Bedroom, Bedding)',
            // list existing titles from categories and allow creating a new free-text title
            endpoint: '/api/categories', valueField: 'title', displayField: 'title',
            dependsOn: 'departmentId', dependsOnLabel: 'department', filterByField: 'departmentId',
            // allow entering a custom title string when no existing title fits
            allowCustom: true },
          { name: 'parentCategoryId', label: 'Parent Category', type: 'lookup',
            endpoint: '/api/categories', valueField: 'categoryId', displayField: 'name',
            createEntity: 'categories',
            dependsOn: 'departmentId',
            dependsOnLabel: 'department',
            filterByField: 'departmentId' },
          { name: 'name', label: 'Name', type: 'text', required: true, maxLength: 200 },
          { name: 'slug', label: 'URL Slug', type: 'text', required: true, maxLength: 200 },
          { name: 'displayOrder', label: 'Display Order', type: 'number', defaultValue: 0 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'product-types': {
    title: 'Product Type',
    endpoint: API_ENDPOINTS['product-types'],
    // schema: Catalog.ProductTypes (Code varchar(50) unique)
    uniqueFields: ['code'],
    sections: [
      {
        title: 'Product Type Details',
        fields: [
          { name: 'code', label: 'Code', type: 'text', required: true, placeholder: 'e.g. SOFA, TABLE', maxLength: 50 },
          { name: 'name', label: 'Name', type: 'text', required: true, maxLength: 200 },
          { name: 'description', label: 'Description', type: 'textarea', maxLength: 400 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'products': {
    title: 'Product',
    endpoint: API_ENDPOINTS['products'],
    // schema: Catalog.Products (Slug unique varchar(200), Name varchar(300))
    uniqueFields: ['slug'],
    sections: [
      {
        title: 'Basic Information',
        fields: [
          { name: 'name', label: 'Product Name', type: 'text', required: true, maxLength: 300 },
          { name: 'slug', label: 'URL Slug', type: 'text', required: true, maxLength: 200 },
          { name: 'description', label: 'Description', type: 'textarea' },
          { name: 'brand', label: 'Brand', type: 'text', maxLength: 150 },
          { name: 'collectionName', label: 'Collection Name', type: 'text', maxLength: 150, placeholder: 'Optional collection' },
          { name: 'warrantyDescription', label: 'Warranty Description', type: 'textarea', placeholder: 'Product-level warranty text' },
        ],
      },
      {
        title: 'Classification',
        fields: [
          { name: 'productTypeId', label: 'Product Type', type: 'lookup', required: true,
            endpoint: '/api/product-types', valueField: 'productTypeId', displayField: 'name',
            createEntity: 'product-types' },
          { name: 'taxCategoryId', label: 'Tax Category', type: 'lookup', required: true,
            endpoint: '/api/tax-categories', valueField: 'taxCategoryId', displayField: 'code',
            createEntity: 'tax-categories' },
          { name: 'categoryId', label: 'Category', type: 'lookup', required: true,
            endpoint: '/api/categories', valueField: 'categoryId', displayField: 'name',
            createEntity: 'categories', placeholder: 'Select the category this product belongs to',
            hint: 'Grid placement settings below will reuse this category.' },
          { name: 'freightClass', label: 'Freight Class', type: 'select',
            options: ['PARCEL', 'LTL', 'WHITE_GLOVE'], placeholder: 'Select or enter freight handling class', allowCustom: true, maxLength: 30 },
          { name: 'hsCode', label: 'HS Code', type: 'text', maxLength: 20, hint: 'Harmonized System code (alphanumeric, max 20 chars)' },
        ],
      },
      {
        title: 'Settings',
        fields: [
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
          // Product settings aligned with DB schema defaults and allowed values
          { name: 'status', label: 'Status', type: 'select', required: true,
            options: ['ACTIVE', 'DRAFT', 'DISCONTINUED'], defaultValue: 'ACTIVE' },
          { name: 'skuRoot', label: 'Sku Root', type: 'text', required: true, placeholder: 'e.g. PROD', maxLength: 50 },
          { name: 'unitOfMeasure', label: 'Unit Of Measure', type: 'select', required: true,
            options: ['EA', 'PCS', 'KG', 'M', 'CM', 'L'], defaultValue: 'EA' },
          { name: 'countryOfOriginCode', label: 'Country Of Origin', type: 'text', required: true, maxLength: 2, placeholder: 'e.g. LK, US', defaultValue: 'LK', hint: 'ISO 2-letter country code (e.g. LK, US)'} ,
          { name: 'isHazardousMaterial', label: 'Hazardous Material', type: 'toggle', defaultValue: false },
          { name: 'isPerishable', label: 'Perishable', type: 'toggle', defaultValue: false },
          { name: 'isTemperatureControlled', label: 'Temperature Controlled', type: 'toggle', defaultValue: false },
          { name: 'isFragile', label: 'Fragile', type: 'toggle', defaultValue: false },
        ],
      },
      {
        title: 'Category Placement',
        fields: [
          { name: 'rowNumber', label: 'Row Number', type: 'number', hint: 'Optional grid row where product should appear' },
          { name: 'columnNumber', label: 'Column Number', type: 'number', hint: 'Optional grid column where product should appear' },
          { name: 'displayOrder', label: 'Display Order', type: 'number', hint: 'Optional sort order within the category' },
          { name: 'isPrimary', label: 'Primary Placement', type: 'toggle', defaultValue: true, hint: 'Mark as primary placement for this product in the category' },
        ],
      },
    ],
  },

  'product-variants': {
    title: 'Product Variant',
    endpoint: API_ENDPOINTS['product-variants'],
    // schema: Catalog.ProductVariants (Sku varchar(64) unique)
    uniqueFields: ['sku'],
    sections: [
      {
        title: 'Variant Details',
        fields: [
          { name: 'productId', label: 'Product', type: 'lookup', required: true,
            endpoint: '/api/products', valueField: 'productId', displayField: 'name',
            createEntity: 'products' },
          { name: 'sku', label: 'SKU', type: 'text', required: true, maxLength: 64 },
          { name: 'name', label: 'Variant Name', type: 'text', required: true, maxLength: 100 },
          { name: 'barcode', label: 'Barcode', type: 'text', maxLength: 64 },
          // Additional catalog fields aligned with DB schema
          { name: 'colorName', label: 'Color Name', type: 'text', required: true, maxLength: 100 },
          { name: 'colorHex', label: 'Color Hex', type: 'color', maxLength: 7, placeholder: '#RRGGBB', hint: 'Pick a color or enter hex like #RRGGBB' },
          { name: 'finishOptions', label: 'Finish Options', type: 'text', maxLength: 200, hint: 'Comma-separated finishes e.g. Matte, Glossy' },
          { name: 'optionJson', label: 'Options (JSON)', type: 'textarea', placeholder: '{ "size": "M", "material": "oak" }' },
        ],
      },
      {
        title: 'Pricing',
        fields: [
          { name: 'unitPrice', label: 'UnitPrice', type: 'decimal', required: true },
          { name: 'compareAtPrice', label: 'CompareAtPrice', type: 'decimal' },
          { name: 'priceListId', label: 'Price List', type: 'lookup',
            endpoint: '/api/price-lists', valueField: 'priceListId', displayField: 'name',
            createEntity: 'price-lists', hint: 'Select which Price List to add the variant price to (optional)'} ,
        ],
      },
      {
        title: 'Dimensions',
        fields: [
          // DB-aligned dimensions (inches/pounds)
          { name: 'widthIn', label: 'Width (in)', type: 'decimal' },
          { name: 'depthIn', label: 'Depth (in)', type: 'decimal' },
          { name: 'heightIn', label: 'Height (in)', type: 'decimal' },
          { name: 'weightLb', label: 'Weight (lb)', type: 'decimal' },
        ],
      },
      {
        title: 'Settings',
        fields: [
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
          { name: 'status', label: 'Status', type: 'select', required: true, options: ['ACTIVE', 'DRAFT', 'DISCONTINUED'], defaultValue: 'ACTIVE' },
          { name: 'madeToOrder', label: 'Made To Order', type: 'toggle', defaultValue: false },
          { name: 'leadTimeDays', label: 'Lead Time (days)', type: 'number' },
        ],
      },
    ],
  },

  'product-suppliers': {
    title: 'Product Supplier',
    endpoint: API_ENDPOINTS['product-suppliers'],
    sections: [
      {
        title: 'Supplier Link',
        fields: [
          { name: 'productVariantId', label: 'Product Variant', type: 'lookup', required: true,
            endpoint: '/api/product-variants', valueField: 'productVariantId', displayField: 'sku',
            createEntity: 'product-variants' },
          { name: 'organizationId', label: 'Supplier Organization', type: 'lookup', required: true,
            endpoint: '/api/organizations', valueField: 'organizationId', displayField: 'displayName',
            createEntity: 'organizations' },
          { name: 'supplierSku', label: 'Supplier SKU', type: 'text', maxLength: 64 },
          { name: 'costPrice', label: 'Cost Price', type: 'decimal', hint: 'Optional cost per unit' },
          { name: 'minimumOrderQuantity', label: 'Minimum Order Qty', type: 'number', min: 1, defaultValue: 1 },
          { name: 'leadTimeDays', label: 'Lead Time (days)', type: 'number', min: 0 },
          { name: 'isPreferred', label: 'Preferred Supplier', type: 'toggle', defaultValue: false },
          { name: 'status', label: 'Status', type: 'select', required: true,
            options: ['ACTIVE', 'INACTIVE', 'ONBOARDING'], defaultValue: 'ACTIVE' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'product-bundles': {
    title: 'Product Bundle',
    endpoint: API_ENDPOINTS['product-bundles'],
    sections: [
      {
        title: 'Bundle Details',
        fields: [
          { name: 'productId', label: 'Bundle Product', type: 'lookup', required: true,
            endpoint: '/api/products', valueField: 'productId', displayField: 'name',
            createEntity: 'products' },
          { name: 'name', label: 'Bundle Name', type: 'text', required: true, maxLength: 200, placeholder: 'e.g. Sofa + Ottoman Combo' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'product-bundle-items': {
    title: 'Bundle Item',
    endpoint: API_ENDPOINTS['product-bundle-items'],
    sections: [
      {
        title: 'Item Details',
        fields: [
          { name: 'productBundleId', label: 'Bundle', type: 'lookup', required: true,
            endpoint: '/api/product-bundles', valueField: 'productBundleId', displayField: 'name',
            createEntity: 'product-bundles',
            selectTransforms: [{ target: 'bundleProductId', sourceField: 'productId' }] },
          { name: 'productVariantId', label: 'Variant', type: 'lookup', required: true,
            endpoint: '/api/product-variants', valueField: 'productVariantId', displayField: 'sku',
            createEntity: 'product-variants',
            dependsOn: 'bundleProductId',
            dependsOnLabel: 'bundle',
            filterByField: 'productId' },
          { name: 'quantity', label: 'Quantity', type: 'number', required: true, min: 1, defaultValue: 1 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'product-media': {
    title: 'Product Media',
    endpoint: API_ENDPOINTS['product-media'],
    sections: [
      {
        title: 'Media Details',
        fields: [
          { name: 'productId', label: 'Product', type: 'lookup', required: true,
            endpoint: '/api/products', valueField: 'productId', displayField: 'name',
            createEntity: 'products' },
          { name: 'productVariantId', label: 'Product Variant', type: 'lookup',
            endpoint: '/api/product-variants', valueField: 'productVariantId', displayField: 'sku',
            createEntity: 'product-variants', dependsOn: 'productId' },
          { name: 'mediaType', label: 'Media Type', type: 'select', required: true,
            options: ['IMAGE', 'VIDEO', '360_SPIN', 'DOCUMENT'] },
          { name: 'url', label: 'Image', type: 'image', required: true, 
            folder: 'products', maxSize: 10, uploadLabel: 'Upload Product Image',
            uploadPlaceholder: 'Click to upload or drag and drop' },
          { name: 'altText', label: 'Alt Text', type: 'text', maxLength: 300 },
          { name: 'sortOrder', label: 'Sort Order', type: 'number', defaultValue: 0 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'product-tags': {
    title: 'Product Tag',
    endpoint: API_ENDPOINTS['product-tags'],
    sections: [
      {
        title: 'Tag Details',
        fields: [
          { name: 'productId', label: 'Product', type: 'lookup', required: true,
            endpoint: '/api/products', valueField: 'productId', displayField: 'name',
            createEntity: 'products' },
          { name: 'tagCode', label: 'Tag Code', type: 'select', required: true,
            options: ['NEW', 'SALE', 'LIMITED', 'ONLINE_ONLY', 'BESTSELLER', 'CLEARANCE'], maxLength: 50,
            allowCustom: true, placeholder: 'Select or enter tag code' },
          { name: 'validFrom', label: 'Valid From', type: 'datetime' },
          { name: 'validTo', label: 'Valid To', type: 'datetime' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'product-attribute-definitions': {
    title: 'Attribute Definition',
    endpoint: API_ENDPOINTS['product-attribute-definitions'],
    sections: [
      {
        title: 'Attribute Details',
        fields: [
          { name: 'attributeCode', label: 'Attribute Code', type: 'text', required: true, placeholder: 'e.g. COLOR, SIZE' },
          { name: 'attributeName', label: 'Attribute Name', type: 'text', required: true },
          { name: 'dataType', label: 'Data Type', type: 'select', required: true,
            options: ['TEXT', 'NUMBER', 'BOOLEAN', 'DATE', 'LIST'] },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // CONTENT
  // ─────────────────────────────────────────────────────────────────────────
  'collections': {
    title: 'Collection',
    endpoint: API_ENDPOINTS['collections'],
    sections: [
      {
        title: 'Collection Details',
        fields: [
          { name: 'name', label: 'Name', type: 'text', required: true, maxLength: 200 },
          { name: 'slug', label: 'URL Slug', type: 'text', required: true, maxLength: 150 },
          { name: 'description', label: 'Description', type: 'textarea' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'collection-products': {
    title: 'Collection Product',
    endpoint: API_ENDPOINTS['collection-products'],
    sections: [
      {
        title: 'Collection Assignment',
        fields: [
          { name: 'collectionId', label: 'Collection', type: 'lookup', required: true,
            endpoint: '/api/collections', valueField: 'collectionId', displayField: 'name',
            createEntity: 'collections' },
          { name: 'productId', label: 'Product', type: 'lookup', required: true,
            endpoint: '/api/products', valueField: 'productId', displayField: 'name',
            createEntity: 'products' },
          { name: 'sortOrder', label: 'Sort Order', type: 'number', defaultValue: 0, hint: 'Controls product order inside the collection' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // PRICING
  // ─────────────────────────────────────────────────────────────────────────
  'price-lists': {
    title: 'Price List',
    endpoint: API_ENDPOINTS['price-lists'],
    sections: [
      {
        title: 'Price List Details',
        fields: [
          { name: 'name', label: 'Name', type: 'text', required: true, maxLength: 200 },
          { name: 'currencyCode', label: 'Currency', type: 'select', required: true,
            options: ['LKR', 'USD', 'EUR', 'GBP'], defaultValue: 'LKR' },
          { name: 'validFrom', label: 'Valid From', type: 'datetime' },
          { name: 'validTo', label: 'Valid To', type: 'datetime' },
          { name: 'priority', label: 'Priority', type: 'number', defaultValue: 0 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'price-list-items': {
    title: 'Price List Item',
    endpoint: API_ENDPOINTS['price-list-items'],
    sections: [
      {
        title: 'Price Item Details',
        fields: [
          { name: 'priceListId', label: 'Price List', type: 'lookup', required: true,
            endpoint: '/api/price-lists', valueField: 'priceListId', displayField: 'name',
            createEntity: 'price-lists' },
          { name: 'productVariantId', label: 'Product Variant', type: 'lookup', required: true,
            endpoint: '/api/product-variants', valueField: 'productVariantId', displayField: 'sku',
            createEntity: 'product-variants' },
          { name: 'price', label: 'Price', type: 'decimal', required: true },
        ],
      },
    ],
  },

  'promotions': {
    title: 'Promotion',
    endpoint: API_ENDPOINTS['promotions'],
    sections: [
      {
        title: 'Promotion Details',
        fields: [
          { name: 'code', label: 'Code', type: 'text', required: true, placeholder: 'e.g. SPRING25', maxLength: 50 },
          { name: 'name', label: 'Name', type: 'text', required: true, maxLength: 200 },
          { name: 'promotionType', label: 'Promotion Type', type: 'select', required: true,
            options: ['PERCENT', 'AMOUNT', 'SHIPPING'], defaultValue: 'PERCENT',
            allowCustom: true, placeholder: 'Select or enter a promotion type' },
          { name: 'value', label: 'Value', type: 'decimal', required: true, hint: 'Percent or amount depending on Promotion Type' },
          { name: 'startsAt', label: 'Starts At', type: 'datetime', required: true },
          { name: 'endsAt', label: 'Ends At', type: 'datetime' },
          { name: 'stackable', label: 'Stackable', type: 'toggle', defaultValue: false, hint: 'Allow this promotion to combine with others' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'promotion-scopes': {
    title: 'Promotion Scope',
    endpoint: API_ENDPOINTS['promotion-scopes'],
    sections: [
      {
        title: 'Scope Details',
        fields: [
          { name: 'promotionId', label: 'Promotion', type: 'lookup', required: true,
            endpoint: '/api/promotions', valueField: 'promotionId', displayField: 'code',
            createEntity: 'promotions', placeholder: 'Select promotion' },
          { name: 'scopeType', label: 'Scope Type', type: 'select', required: true,
            options: ['PRODUCT', 'CATEGORY', 'COLLECTION', 'CUSTOMER_SEGMENT'], allowCustom: true,
            placeholder: 'Select or enter scope type' },
          { name: 'scopeReferenceId', label: 'Scope Reference Id', type: 'text', placeholder: 'Optional GUID or reference id' },
          { name: 'scopeReferenceName', label: 'Scope Reference Name', type: 'text', placeholder: 'Friendly label for the reference' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'tax-categories': {
    title: 'Tax Category',
    endpoint: API_ENDPOINTS['tax-categories'],
    // schema: Pricing.TaxCategories (Code varchar(50) unique)
    uniqueFields: ['code'],
    sections: [
      {
        title: 'Tax Category Details',
        fields: [
          { name: 'code', label: 'Code', type: 'text', required: true, placeholder: 'e.g. STANDARD, ZERO_RATED', maxLength: 50 },
          { name: 'description', label: 'Description', type: 'textarea' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // INVENTORY
  // ─────────────────────────────────────────────────────────────────────────
  'warehouses': {
    title: 'Warehouse',
    endpoint: API_ENDPOINTS['warehouses'],
    sections: [
      {
        title: 'Warehouse Details',
        fields: [
          { name: 'code', label: 'Code', type: 'text', required: true, maxLength: 50 },
          { name: 'name', label: 'Name', type: 'text', required: true, maxLength: 200 },
          { name: 'countryCode', label: 'Country Code', type: 'text', required: true, maxLength: 2 },
          { name: 'timeZone', label: 'Time Zone', type: 'text', placeholder: 'e.g. Asia/Colombo' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'stock-items': {
    title: 'Stock Item',
    endpoint: API_ENDPOINTS['stock-items'],
    sections: [
      {
        title: 'Stock Details',
        fields: [
          { name: 'warehouseId', label: 'Warehouse', type: 'lookup', required: true,
            endpoint: '/api/warehouses', valueField: 'warehouseId', displayField: 'name',
            createEntity: 'warehouses' },
          { name: 'productVariantId', label: 'Product Variant', type: 'lookup', required: true,
            endpoint: '/api/product-variants', valueField: 'productVariantId', displayField: 'sku',
            createEntity: 'product-variants' },
          { name: 'quantityOnHand', label: 'Quantity On Hand', type: 'number', required: true },
          { name: 'quantityReserved', label: 'Quantity Reserved', type: 'number', defaultValue: 0 },
          { name: 'reorderPoint', label: 'Reorder Point', type: 'number' },
        ],
      },
    ],
  },

  'inventory-reservations': {
    title: 'Inventory Reservation',
    endpoint: API_ENDPOINTS['inventory-reservations'],
    sections: [
      {
        title: 'Reservation Details',
        fields: [
          { name: 'warehouseId', label: 'Warehouse', type: 'lookup', required: true,
            endpoint: '/api/warehouses', valueField: 'warehouseId', displayField: 'name',
            createEntity: 'warehouses' },
          { name: 'productVariantId', label: 'Product Variant', type: 'lookup', required: true,
            endpoint: '/api/product-variants', valueField: 'productVariantId', displayField: 'sku',
            createEntity: 'product-variants' },
          { name: 'orderId', label: 'Order', type: 'lookup', required: true,
            endpoint: '/api/orders', valueField: 'orderId', displayField: 'orderNumber',
            createEntity: 'orders' },
          { name: 'quantity', label: 'Quantity', type: 'number', required: true },
          { name: 'expiresAt', label: 'Expires At', type: 'datetime' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'lots': {
    title: 'Lot/Batch',
    endpoint: API_ENDPOINTS['lots'],
    sections: [
      {
        title: 'Lot Details',
        fields: [
          { name: 'productVariantId', label: 'Product Variant', type: 'lookup', required: true,
            endpoint: '/api/product-variants', valueField: 'productVariantId', displayField: 'sku',
            createEntity: 'product-variants' },
          { name: 'lotNumber', label: 'Lot Number', type: 'text', required: true },
          { name: 'manufacturedDate', label: 'Manufactured Date', type: 'date' },
          { name: 'expirationDate', label: 'Expiration Date', type: 'date' },
          { name: 'notes', label: 'Notes', type: 'textarea', rows: 3 },
        ],
      },
    ],
  },

  'lot-stock-items': {
    title: 'Lot Stock Item',
    endpoint: API_ENDPOINTS['lot-stock-items'],
    sections: [
      {
        title: 'Lot Stock Details',
        fields: [
          { name: 'warehouseId', label: 'Warehouse', type: 'lookup', required: true,
            endpoint: '/api/warehouses', valueField: 'warehouseId', displayField: 'name',
            createEntity: 'warehouses' },
          { name: 'lotId', label: 'Lot', type: 'lookup', required: true,
            endpoint: '/api/lots', valueField: 'lotId', displayField: 'lotNumber',
            createEntity: 'lots' },
          { name: 'onHandQuantity', label: 'On Hand Quantity', type: 'number', required: true, min: 0, defaultValue: 0 },
          { name: 'reservedQuantity', label: 'Reserved Quantity', type: 'number', min: 0, defaultValue: 0 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // STORES
  // ─────────────────────────────────────────────────────────────────────────
  'store-locations': {
    title: 'Store Location',
    endpoint: API_ENDPOINTS['store-locations'],
    sections: [
      {
        title: 'Store Details',
        fields: [
          { name: 'code', label: 'Store Code', type: 'text', required: true, maxLength: 20 },
          { name: 'name', label: 'Store Name', type: 'text', required: true, maxLength: 150 },
          { name: 'warehouseId', label: 'Warehouse', type: 'lookup', required: true,
            endpoint: '/api/warehouses', valueField: 'warehouseId', displayField: 'name',
            createEntity: 'warehouses' },
          { name: 'addressLine1', label: 'Address Line 1', type: 'text', required: true, maxLength: 200 },
          { name: 'addressLine2', label: 'Address Line 2', type: 'text', maxLength: 200 },
          { name: 'city', label: 'City', type: 'text', required: true, maxLength: 100 },
          { name: 'region', label: 'State/Province', type: 'text', maxLength: 100 },
          { name: 'postalCode', label: 'Postal Code', type: 'text', maxLength: 20 },
          { name: 'countryCode', label: 'Country Code', type: 'text', required: true, maxLength: 2, placeholder: 'e.g. US' },
          { name: 'phoneE164', label: 'Phone Number', type: 'text', placeholder: '+15551234567', maxLength: 32 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'store-hours': {
    title: 'Store Hours',
    endpoint: API_ENDPOINTS['store-hours'],
    sections: [
      {
        title: 'Hours Details',
        fields: [
          { name: 'storeLocationId', label: 'Store', type: 'lookup', required: true,
            endpoint: '/api/store-locations', valueField: 'storeLocationId', displayField: 'name',
            createEntity: 'store-locations' },
          { name: 'dayOfWeek', label: 'Day of Week', type: 'select', required: true,
            options: ['MONDAY', 'TUESDAY', 'WEDNESDAY', 'THURSDAY', 'FRIDAY', 'SATURDAY', 'SUNDAY'] },
          { name: 'openTime', label: 'Open Time', type: 'time', required: true },
          { name: 'closeTime', label: 'Close Time', type: 'time', required: true },
        ],
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // SALES
  // ─────────────────────────────────────────────────────────────────────────
  'carts': {
    title: 'Cart',
    endpoint: API_ENDPOINTS['carts'],
    sections: [
      {
        title: 'Cart Details',
        fields: [
          { name: 'customerId', label: 'Customer', type: 'lookup',
            endpoint: '/api/customer-accounts', valueField: 'customerId', displayField: 'email',
            createEntity: 'customer-accounts' },
          { name: 'currencyCode', label: 'Currency', type: 'select', required: true,
            options: ['LKR', 'USD', 'EUR', 'GBP'], defaultValue: 'LKR' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'orders': {
    title: 'Order',
    endpoint: API_ENDPOINTS['orders'],
    sections: [
      {
        title: 'Order Details',
        fields: [
          { name: 'customerId', label: 'Customer', type: 'lookup', required: true,
            endpoint: '/api/customer-accounts', valueField: 'customerId', displayField: 'email',
            createEntity: 'customer-accounts' },
          { name: 'orderNumber', label: 'Order Number', type: 'text', required: true },
          { name: 'currencyCode', label: 'Currency', type: 'select', required: true,
            options: ['LKR', 'USD', 'EUR', 'GBP'], defaultValue: 'LKR' },
          { name: 'status', label: 'Status', type: 'select', required: true,
            options: ['PENDING', 'CONFIRMED', 'PROCESSING', 'SHIPPED', 'DELIVERED', 'CANCELLED'] },
          { name: 'channel', label: 'Channel', type: 'select', required: true,
            options: ['WEB', 'MOBILE', 'STORE'], defaultValue: 'WEB', allowCustom: true, maxLength: 20,
            hint: 'Order channel (matches Sales.Orders.Channel) - you can add a custom channel' },
          { name: 'fulfillmentType', label: 'Fulfillment Type', type: 'select', required: true,
            options: ['SHIP', 'BOPIS', 'SFS'], defaultValue: 'SHIP', maxLength: 20,
            hint: "Fulfillment type - 'SHIP','BOPIS' (buy-online-pickup-in-store),'SFS'" },
        ],
      },
      {
        title: 'Addresses',
        fields: [
          { name: 'billingAddressId', label: 'Billing Address', type: 'lookup', required: true,
            endpoint: '/api/customer-addresses', valueField: 'addressId', displayFields: ['line1','line2','city','postalCode'],
            createEntity: 'customer-addresses', dependsOn: 'customerId', dependsOnLabel: 'Customer',
            // filter returned addresses by the address.CustomerId matching selected customerId
            filterByField: 'customerId' },
          { name: 'shippingAddressId', label: 'Shipping Address', type: 'lookup', required: true,
            endpoint: '/api/customer-addresses', valueField: 'addressId', displayFields: ['line1','line2','city','postalCode'],
            createEntity: 'customer-addresses', dependsOn: 'customerId', dependsOnLabel: 'Customer',
            filterByField: 'customerId' },
        ],
      },
      {
        title: 'Totals',
        fields: [
          { name: 'subtotalAmount', label: 'Subtotal', type: 'decimal', required: true },
          { name: 'taxAmount', label: 'Tax Amount', type: 'decimal', defaultValue: 0 },
          { name: 'shippingAmount', label: 'Shipping Amount', type: 'decimal', defaultValue: 0 },
          { name: 'discountAmount', label: 'Discount Amount', type: 'decimal', defaultValue: 0 },
          { name: 'totalAmount', label: 'Grand Total', type: 'decimal', required: true },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
      {
        title: 'Metadata',
        fields: [
          { name: 'placedAt', label: 'Placed At', type: 'datetime', disabled: true },
          { name: 'updatedAt', label: 'Updated At', type: 'datetime', disabled: true },
        ],
      },
    ],
  },

  'order-items': {
    title: 'Order Item',
    endpoint: API_ENDPOINTS['order-items'],
    sections: [
      {
        title: 'Item Details',
        fields: [
          { name: 'orderId', label: 'Order', type: 'lookup', required: true,
            endpoint: '/api/orders', valueField: 'orderId', displayField: 'orderNumber', createEntity: 'orders' },
          { name: 'lineNumber', label: 'Line Number', type: 'number', required: true },
          { name: 'productVariantId', label: 'Product Variant', type: 'lookup', required: true,
            endpoint: '/api/product-variants', valueField: 'productVariantId', displayField: 'sku', createEntity: 'product-variants' },
          { name: 'quantity', label: 'Quantity', type: 'number', required: true, min: 1 },
          { name: 'unitPrice', label: 'Unit Price', type: 'decimal', required: true },
          { name: 'lineDiscount', label: 'Line Discount', type: 'decimal', defaultValue: 0 },
          { name: 'lineTotal', label: 'Line Total', type: 'decimal' },
          { name: 'notes', label: 'Notes', type: 'textarea', maxLength: 400 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'order-status-history': {
    title: 'Order Status History',
    endpoint: API_ENDPOINTS['order-status-history'],
    sections: [
      {
        title: 'Status Entry',
        fields: [
          { name: 'orderId', label: 'Order', type: 'lookup', required: true,
            endpoint: '/api/orders', valueField: 'orderId', displayField: 'orderNumber', createEntity: 'orders' },
          { name: 'sequenceNumber', label: 'Sequence Number', type: 'number', required: true },
          { name: 'status', label: 'Status', type: 'select', required: true,
            options: ['PENDING', 'PROCESSING', 'SHIPPED', 'DELIVERED', 'CANCELLED'], allowCustom: true, maxLength: 30 },
          { name: 'changedAt', label: 'Changed At', type: 'datetime', disabled: true },
          { name: 'changedByUserId', label: 'Changed By', type: 'lookup',
            endpoint: '/api/users', valueField: 'userId', displayField: 'email', createEntity: 'users' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'order-promotions': {
    title: 'Order Promotion',
    endpoint: API_ENDPOINTS['order-promotions'],
    sections: [
      {
        title: 'Promotion Details',
        fields: [
          { name: 'orderId', label: 'Order', type: 'lookup', required: true,
            endpoint: '/api/orders', valueField: 'orderId', displayField: 'orderNumber', createEntity: 'orders' },
          { name: 'promotionId', label: 'Promotion', type: 'lookup',
            endpoint: '/api/promotions', valueField: 'promotionId', displayField: 'code', createEntity: 'promotions' },
          { name: 'code', label: 'Code', type: 'text', required: true, maxLength: 40 },
          { name: 'discountAmount', label: 'Discount Amount', type: 'decimal', required: true },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'return-request-items': {
    title: 'Return Request Item',
    endpoint: API_ENDPOINTS['return-request-items'] || '/api/return-request-items',
    sections: [
      {
        title: 'Item Details',
        fields: [
          { name: 'returnRequestId', label: 'Return Request', type: 'lookup', required: true,
            endpoint: '/api/return-requests', valueField: 'returnRequestId', displayField: 'returnRequestId', createEntity: 'return-requests' },
          { name: 'orderId', label: 'Order', type: 'lookup', required: true,
            endpoint: '/api/orders', valueField: 'orderId', displayField: 'orderNumber', createEntity: 'orders' },
          { name: 'orderLineNumber', label: 'Order Line', type: 'number', required: true },
          { name: 'quantity', label: 'Quantity', type: 'number', required: true, min: 1 },
          { name: 'action', label: 'Action', type: 'select', options: ['RETURN','REFUND','REPLACE'], allowCustom: true, maxLength: 20 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'cart-items': {
    title: 'Cart Item',
    endpoint: API_ENDPOINTS['cart-items'],
    sections: [
      {
        title: 'Cart Item Details',
        fields: [
          { name: 'cartId', label: 'Cart', type: 'lookup', required: true,
            endpoint: '/api/carts', valueField: 'cartId', displayField: 'cartId', createEntity: 'carts' },
          { name: 'lineNumber', label: 'Line Number', type: 'number', required: true },
          { name: 'productVariantId', label: 'Product Variant', type: 'lookup', required: true,
            endpoint: '/api/product-variants', valueField: 'productVariantId', displayField: 'sku', createEntity: 'product-variants' },
          { name: 'quantity', label: 'Quantity', type: 'number', required: true, min: 1 },
          { name: 'unitPrice', label: 'Unit Price', type: 'decimal', required: true },
          { name: 'configurationJson', label: 'Configuration (JSON)', type: 'textarea' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // SHIPPING
  // ─────────────────────────────────────────────────────────────────────────
  'shipping-carriers': {
    title: 'Shipping Carrier',
    endpoint: API_ENDPOINTS['shipping-carriers'],
    // schema: Shipping.ShippingCarriers (Code varchar(40) unique)
    uniqueFields: ['code'],
    sections: [
      {
        title: 'Carrier Details',
        fields: [
          { name: 'code', label: 'Code', type: 'text', required: true, maxLength: 40 },
          { name: 'name', label: 'Name', type: 'text', required: true, maxLength: 150 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'shipping-charge-types': {
    title: 'Shipping Charge Type',
    endpoint: API_ENDPOINTS['shipping-charge-types'],
    sections: [
      {
        title: 'Charge Type Details',
        fields: [
          { name: 'code', label: 'Code', type: 'text', required: true, maxLength: 50 },
          { name: 'name', label: 'Name', type: 'text', required: true, maxLength: 200 },
          { name: 'description', label: 'Description', type: 'textarea' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'shipments': {
    title: 'Shipment',
    endpoint: API_ENDPOINTS['shipments'],
    sections: [
      {
        title: 'Shipment Details',
        fields: [
          { name: 'orderId', label: 'Order', type: 'lookup', required: true,
            endpoint: '/api/orders', valueField: 'orderId', displayField: 'orderNumber',
            createEntity: 'orders' },
          { name: 'warehouseId', label: 'Warehouse', type: 'lookup', required: true,
            endpoint: '/api/warehouses', valueField: 'warehouseId', displayField: 'name',
            createEntity: 'warehouses' },
          { name: 'shippingCarrierId', label: 'Carrier', type: 'lookup', required: true,
            endpoint: '/api/shipping-carriers', valueField: 'shippingCarrierId', displayField: 'name',
            createEntity: 'shipping-carriers' },
          { name: 'trackingNumber', label: 'Tracking Number', type: 'text' },
          { name: 'serviceLevel', label: 'Service Level', type: 'text', required: true },
          { name: 'status', label: 'Status', type: 'select', required: true,
            options: ['PENDING', 'PICKED', 'PACKED', 'SHIPPED', 'IN_TRANSIT', 'DELIVERED', 'RETURNED'] },
          { name: 'createdAt', label: 'Created At', type: 'datetime', disabled: true },
          { name: 'deliveredAt', label: 'Delivered At', type: 'datetime' },
          { name: 'incoterm', label: 'Incoterm', type: 'text', defaultValue: 'DAP' },
          { name: 'declaredValue', label: 'Declared Value', type: 'decimal' },
          { name: 'declaredCurrencyCode', label: 'Declared Currency', type: 'text', maxLength: 3 },
          { name: 'transportMode', label: 'Transport Mode', type: 'select', options: ['SEA','AIR','LAND'], defaultValue: 'SEA' },
          { name: 'portOfLoadingCode', label: 'Port Of Loading Code', type: 'text' },
          { name: 'portOfLoadingName', label: 'Port Of Loading Name', type: 'text' },
          { name: 'portOfDischargeCode', label: 'Port Of Discharge Code', type: 'text' },
          { name: 'portOfDischargeName', label: 'Port Of Discharge Name', type: 'text' },
          // DB schema has an IsActive flag on shipments
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  // Shipping: additional shipping-related forms
  'shipping-rate-quotes': {
    title: 'Shipping Rate Quote',
    endpoint: API_ENDPOINTS['shipping-rate-quotes'],
    sections: [
      {
        title: 'Quote Details',
        fields: [
          { name: 'orderId', label: 'Order', type: 'lookup', required: true,
            endpoint: '/api/orders', valueField: 'orderId', displayField: 'orderNumber' },
          { name: 'serviceLevel', label: 'Service Level', type: 'text', required: true },
          { name: 'shippingCarrierId', label: 'Carrier', type: 'lookup', required: true,
            endpoint: '/api/shipping-carriers', valueField: 'shippingCarrierId', displayField: 'name' },
          { name: 'amount', label: 'Amount', type: 'decimal', required: true },
          { name: 'currencyCode', label: 'Currency', type: 'text', maxLength: 3, defaultValue: 'LKR' },
          { name: 'expiresAt', label: 'Expires At', type: 'datetime', required: true },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'shipping-rate-quote-charges': {
    title: 'Shipping Rate Quote Charge',
    endpoint: API_ENDPOINTS['shipping-rate-quote-charges'],
    sections: [
      {
        title: 'Charge Details',
        fields: [
          { name: 'shippingRateQuoteId', label: 'Rate Quote', type: 'lookup', required: true,
            endpoint: '/api/shipping-rate-quotes', valueField: 'shippingRateQuoteId', displayField: 'shippingRateQuoteId' },
          { name: 'shippingChargeTypeId', label: 'Charge Type', type: 'lookup', required: true,
            endpoint: '/api/shipping-charge-types', valueField: 'shippingChargeTypeId', displayField: 'name' },
          { name: 'amount', label: 'Amount', type: 'decimal', required: true },
          { name: 'currencyCode', label: 'Currency', type: 'text', maxLength: 3, defaultValue: 'LKR' },
          { name: 'description', label: 'Description', type: 'textarea' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'shipment-items': {
    title: 'Shipment Item',
    endpoint: API_ENDPOINTS['shipment-items'],
    sections: [
      {
        title: 'Shipment Item Details',
        fields: [
          { name: 'shipmentId', label: 'Shipment', type: 'lookup', required: true,
            endpoint: '/api/shipments', valueField: 'shipmentId', displayField: 'trackingNumber' },
          { name: 'orderId', label: 'Order', type: 'lookup', required: true,
            endpoint: '/api/orders', valueField: 'orderId', displayField: 'orderNumber' },
          { name: 'orderLineNumber', label: 'Order Line Number', type: 'number', required: true },
          { name: 'quantity', label: 'Quantity', type: 'number', required: true },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'shipment-item-lots': {
    title: 'Shipment Item Lot',
    endpoint: API_ENDPOINTS['shipment-item-lots'],
    sections: [
      {
        title: 'Lot Details',
        fields: [
          { name: 'shipmentId', label: 'Shipment', type: 'lookup', required: true,
            endpoint: '/api/shipments', valueField: 'shipmentId', displayField: 'trackingNumber' },
          { name: 'orderId', label: 'Order', type: 'lookup', endpoint: '/api/orders', valueField: 'orderId', displayField: 'orderNumber' },
          { name: 'orderLineNumber', label: 'Order Line Number', type: 'number', required: true },
          { name: 'lotId', label: 'Lot', type: 'lookup', endpoint: '/api/lots', valueField: 'lotId', displayField: 'lotNumber' },
          { name: 'quantity', label: 'Quantity', type: 'number', required: true },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'shipment-export-documents': {
    title: 'Shipment Export Document',
    endpoint: API_ENDPOINTS['shipment-export-documents'],
    sections: [
      {
        title: 'Document Details',
        fields: [
          { name: 'shipmentId', label: 'Shipment', type: 'lookup', required: true,
            endpoint: '/api/shipments', valueField: 'shipmentId', displayField: 'trackingNumber' },
          { name: 'documentType', label: 'Document Type', type: 'text', required: true },
          { name: 'documentUrl', label: 'Document URL', type: 'text', required: true },
          { name: 'createdAt', label: 'Created At', type: 'datetime', disabled: true },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'shipment-charges': {
    title: 'Shipment Charge',
    endpoint: API_ENDPOINTS['shipment-charges'],
    sections: [
      {
        title: 'Charge Details',
        fields: [
          { name: 'shipmentId', label: 'Shipment', type: 'lookup', required: true,
            endpoint: '/api/shipments', valueField: 'shipmentId', displayField: 'trackingNumber' },
          { name: 'shippingChargeTypeId', label: 'Charge Type', type: 'lookup', required: true,
            endpoint: '/api/shipping-charge-types', valueField: 'shippingChargeTypeId', displayField: 'name' },
          { name: 'amount', label: 'Amount', type: 'decimal', required: true },
          { name: 'currencyCode', label: 'Currency', type: 'text', maxLength: 3, defaultValue: 'LKR' },
          { name: 'description', label: 'Description', type: 'textarea' },
          { name: 'isCustomerCharge', label: 'Customer Charge', type: 'toggle', defaultValue: true },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'delivery-windows': {
    title: 'Delivery Window',
    endpoint: API_ENDPOINTS['delivery-windows'],
    sections: [
      {
        title: 'Window Details',
        fields: [
          { name: 'orderId', label: 'Order', type: 'lookup', required: true,
            endpoint: '/api/orders', valueField: 'orderId', displayField: 'orderNumber' },
          { name: 'startAt', label: 'Start At', type: 'datetime', required: true },
          { name: 'endAt', label: 'End At', type: 'datetime', required: true },
          { name: 'type', label: 'Type', type: 'text' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // PAYMENTS
  // ─────────────────────────────────────────────────────────────────────────
  'gift-cards': {
    title: 'Gift Card',
    endpoint: API_ENDPOINTS['gift-cards'],
    // schema: Payments.GiftCards (Code varchar(32) unique)
    uniqueFields: ['code'],
    sections: [
      {
        title: 'Gift Card Details',
        fields: [
          { name: 'code', label: 'Code', type: 'text', required: true, maxLength: 32 },
          { name: 'balance', label: 'Balance', type: 'decimal', required: true },
          { name: 'currencyCode', label: 'Currency', type: 'select', required: true,
            options: ['LKR', 'USD', 'EUR', 'GBP'], defaultValue: 'LKR' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'payment-transactions': {
    title: 'Payment Transaction',
    endpoint: API_ENDPOINTS['payment-transactions'],
    sections: [
      {
        title: 'Transaction Details',
        fields: [
          { name: 'orderId', label: 'Order', type: 'lookup', required: true,
            endpoint: '/api/orders', valueField: 'orderId', displayField: 'orderNumber',
            createEntity: 'orders' },
          { name: 'method', label: 'Payment Method', type: 'select', required: true,
            options: ['CREDIT_CARD', 'DEBIT_CARD', 'BANK_TRANSFER', 'CASH', 'GIFT_CARD', 'WALLET'] },
          { name: 'amount', label: 'Amount', type: 'decimal', required: true },
          { name: 'currencyCode', label: 'Currency', type: 'select', required: true,
            options: ['LKR', 'USD', 'EUR', 'GBP'], defaultValue: 'LKR' },
          { name: 'status', label: 'Status', type: 'select', required: true,
            options: ['PENDING', 'COMPLETED', 'FAILED', 'REFUNDED'] },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // RETURNS
  // ─────────────────────────────────────────────────────────────────────────
  'return-requests': {
    title: 'Return Request',
    endpoint: API_ENDPOINTS['return-requests'],
    sections: [
      {
        title: 'Return Details',
        fields: [
          { name: 'orderId', label: 'Order', type: 'lookup', required: true,
            endpoint: '/api/orders', valueField: 'orderId', displayField: 'orderNumber',
            createEntity: 'orders' },
          { name: 'reasonCode', label: 'Reason Code', type: 'select', required: true,
            options: ['DEFECTIVE', 'WRONG_ITEM', 'NOT_AS_DESCRIBED', 'CHANGED_MIND', 'OTHER'],
            // allow admins to type a custom reason code in addition to selecting existing ones
            allowCustom: true,
            maxLength: 50,
            placeholder: 'Select or enter a reason code' },
          { name: 'status', label: 'Status', type: 'select', required: true,
            options: ['PENDING', 'APPROVED', 'REJECTED', 'COMPLETED'],
            // allow manual entry for uncommon status values
            allowCustom: true,
            maxLength: 50,
            placeholder: 'Select or enter status' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'warranties': {
    title: 'Warranty',
    endpoint: API_ENDPOINTS['warranties'],
    sections: [
      {
        title: 'Warranty Details',
        fields: [
          { name: 'orderId', label: 'Order', type: 'lookup', required: true,
            endpoint: '/api/orders', valueField: 'orderId', displayField: 'orderNumber' },
          { name: 'orderLineNumber', label: 'Order Line Number', type: 'number', required: true },
          { name: 'termMonths', label: 'Term (months)', type: 'number', required: true, defaultValue: 12 },
          { name: 'startedAt', label: 'Started At', type: 'date', required: true },
          { name: 'orderNumber', label: 'Order Number', type: 'text', disabled: true },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // MARKETING
  // ─────────────────────────────────────────────────────────────────────────
  'customer-segments': {
    title: 'Customer Segment',
    endpoint: API_ENDPOINTS['customer-segments'],
    sections: [
      {
        title: 'Segment Details',
        fields: [
          { name: 'code', label: 'Code', type: 'text', required: true },
          { name: 'name', label: 'Name', type: 'text', required: true },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'customer-subscriptions': {
    title: 'Subscription',
    endpoint: API_ENDPOINTS['subscriptions'],
    sections: [
      {
        title: 'Subscription Details',
        fields: [
          { name: 'customerId', label: 'Customer', type: 'lookup', required: true,
            endpoint: '/api/customer-accounts', valueField: 'customerId', displayField: 'email',
            createEntity: 'customer-accounts' },
          { name: 'channel', label: 'Channel', type: 'select', required: true,
            options: ['EMAIL', 'SMS', 'PUSH', 'WHATSAPP'],
            // Allow admins to type a custom channel value in addition to selecting existing ones
            allowCustom: true,
            maxLength: 20 },
          // Schema has a 'Status' column (default 'OPT_IN') and an 'IsActive' flag.
          // Replace the legacy boolean `isOptedIn` with an explicit status and active flag
          // so payloads align to Marketing.Subscriptions (CustomerId, Channel, Status, IsActive).
          { name: 'status', label: 'Status', type: 'select', required: true,
            options: ['OPT_IN', 'OPT_OUT', 'PENDING'], defaultValue: 'OPT_IN',
            // Allow manual entry for uncommon status values; keep length aligned with DB
            allowCustom: true,
            maxLength: 20 },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // OPERATIONS
  // ─────────────────────────────────────────────────────────────────────────
  'document-links': {
    title: 'Document Link',
    endpoint: API_ENDPOINTS['document-links'],
    sections: [
      {
        title: 'Document Details',
        fields: [
          { name: 'entityType', label: 'Entity Type', type: 'text', required: true },
          { name: 'entityId', label: 'Entity ID', type: 'text', required: true },
          { name: 'documentUrl', label: 'Document URL', type: 'text', required: true },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'product-recalls': {
    title: 'Product Recall',
    endpoint: API_ENDPOINTS['product-recalls'],
    sections: [
      {
        title: 'Recall Details',
        fields: [
          { name: 'productVariantId', label: 'Product Variant', type: 'lookup', required: true,
            endpoint: '/api/product-variants', valueField: 'productVariantId', displayField: 'sku',
            createEntity: 'product-variants' },
          { name: 'lotId', label: 'Lot', type: 'lookup',
            endpoint: '/api/lots', valueField: 'lotId', displayField: 'lotNumber',
            createEntity: 'lots' },
          { name: 'reason', label: 'Reason', type: 'textarea', required: true },
          { name: 'severity', label: 'Severity', type: 'select', required: true,
            options: ['LOW', 'MEDIUM', 'HIGH', 'CRITICAL'] },
          { name: 'recallDate', label: 'Recall Date', type: 'date', required: true },
        ],
      },
    ],
  },

  // ─────────────────────────────────────────────────────────────────────────
  // ANALYTICS
  // ─────────────────────────────────────────────────────────────────────────
  'experiments': {
    title: 'Experiment',
    endpoint: API_ENDPOINTS['experiments'],
    sections: [
      {
        title: 'Experiment Details',
        fields: [
          { name: 'code', label: 'Code', type: 'text', required: true },
          { name: 'name', label: 'Name', type: 'text', required: true },
          { name: 'status', label: 'Status', type: 'select', required: true,
            options: ['DRAFT', 'RUNNING', 'PAUSED', 'COMPLETED'] },
          { name: 'startAt', label: 'Start At', type: 'datetime' },
          { name: 'endAt', label: 'End At', type: 'datetime' },
          { name: 'isActive', label: 'Active', type: 'toggle', defaultValue: true },
        ],
      },
    ],
  },

  'experiment-variants': {
    title: 'Experiment Variant',
    endpoint: API_ENDPOINTS['experiment-variants'],
    sections: [
      {
        title: 'Variant Details',
        fields: [
          { name: 'experimentId', label: 'Experiment', type: 'lookup', required: true,
            endpoint: '/api/experiments', valueField: 'experimentId', displayField: 'name',
            createEntity: 'experiments' },
          { name: 'variantCode', label: 'Variant Code', type: 'text', required: true },
          { name: 'variantName', label: 'Variant Name', type: 'text', required: true },
          { name: 'trafficPercent', label: 'Traffic Percent', type: 'number', required: true },
        ],
      },
    ],
  },
};

/**
 * Get form configuration for an entity type
 * @param {string} entityType - The entity type (sub-section ID)
 * @returns {Object|null} Form configuration or null if not found
 */
export const getFormConfig = (entityType) => {
  return FORM_CONFIGS[entityType] || null;
};

/**
 * Get API endpoint for creating an entity
 * @param {string} entityType - The entity type
 * @returns {string|null} API endpoint or null
 */
export const getCreateEndpoint = (entityType) => {
  const config = FORM_CONFIGS[entityType];
  return config?.endpoint || null;
};

export default FORM_CONFIGS;
