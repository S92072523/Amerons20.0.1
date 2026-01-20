// config/columnMappings.js
// Maps table columns to readable names for Simple mode
// - primaryKey: The table's own ID column (hidden in simple mode)
// - foreignKeys: Map foreign key columns to their related table/display field
// - API will need to join/include these related names

// ═══════════════════════════════════════════════════════════════════════════
// FOREIGN KEY MAPPINGS
// Defines how to resolve foreign key IDs to readable names
// ═══════════════════════════════════════════════════════════════════════════
export const COLUMN_MAPPINGS = {
  // ─────────────────────────────────────────────────────────────────────────
  // SYSTEM & SECURITY
  // ─────────────────────────────────────────────────────────────────────────
  'organizations': {
    primaryKey: 'organizationId',
    foreignKeys: {},
  },
  'users': {
    primaryKey: 'userId',
    foreignKeys: {
      'organizationId': { relatedTable: 'organizations', displayField: 'displayName', resolvedColumn: 'organizationName' },
    },
  },
  'roles': {
    primaryKey: 'roleId',
    foreignKeys: {
      'organizationScopeId': { relatedTable: 'organizations', displayField: 'displayName', resolvedColumn: 'organizationName' },
    },
  },
  'permissions': {
    primaryKey: 'permissionId',
    foreignKeys: {},
  },
  'role-permissions': {
    primaryKey: 'rolePermissionId',
    foreignKeys: {
      'roleId': { relatedTable: 'roles', displayField: 'roleName', resolvedColumn: 'roleName' },
      'permissionId': { relatedTable: 'permissions', displayField: 'permissionName', resolvedColumn: 'permissionName' },
    },
  },

  // ─────────────────────────────────────────────────────────────────────────
  // CUSTOMERS
  // ─────────────────────────────────────────────────────────────────────────
  'customer-accounts': {
    primaryKey: 'customerId',
    foreignKeys: {
      'defaultAddressId': { relatedTable: 'customer-addresses', displayField: 'line1', resolvedColumn: 'defaultAddress' },
    },
  },
  'customer-addresses': {
    primaryKey: 'addressId',
    foreignKeys: {
      'customerId': { relatedTable: 'customer-accounts', displayField: 'givenName,familyName', resolvedColumn: 'customerName' },
    },
  },
  'customer-lists': {
    primaryKey: 'listId',
    foreignKeys: {
      'customerId': { relatedTable: 'customer-accounts', displayField: 'givenName,familyName', resolvedColumn: 'customerName' },
    },
  },
  'customer-list-items': {
    primaryKey: 'productVariantId',
    foreignKeys: {
      'listId': { relatedTable: 'customer-lists', displayField: 'name', resolvedColumn: 'listName' },
      'productVariantId': { relatedTable: 'product-variants', displayField: 'sku', resolvedColumn: 'variantSku' },
    },
  },
  'customer-subscriptions': {
    primaryKey: 'subscriptionId',
    foreignKeys: {
      'customerId': { relatedTable: 'customer-accounts', displayField: 'givenName,familyName', resolvedColumn: 'customerName' },
    },
  },

  // ─────────────────────────────────────────────────────────────────────────
  // CATALOG
  // ─────────────────────────────────────────────────────────────────────────
  'departments': {
    primaryKey: 'departmentId',
    foreignKeys: {},
  },
  'categories': {
    primaryKey: 'categoryId',
    foreignKeys: {
      'departmentId': { relatedTable: 'departments', displayField: 'name', resolvedColumn: 'departmentName' },
      'parentCategoryId': { relatedTable: 'categories', displayField: 'name', resolvedColumn: 'parentCategoryName' },
    },
  },
  'product-types': {
    primaryKey: 'productTypeId',
    foreignKeys: {},
  },
  'products': {
    primaryKey: 'productId',
    foreignKeys: {
      'productTypeId': { relatedTable: 'product-types', displayField: 'name', resolvedColumn: 'productTypeName' },
      'taxCategoryId': { relatedTable: 'tax-categories', displayField: 'code', resolvedColumn: 'taxCategoryCode' },
      'categoryId': { relatedTable: 'categories', displayField: 'name', resolvedColumn: 'categoryName' },
    },
  },
  'product-variants': {
    primaryKey: 'productVariantId',
    foreignKeys: {
      'productId': { relatedTable: 'products', displayField: 'name', resolvedColumn: 'productName' },
    },
  },
  'product-suppliers': {
    primaryKey: 'productSupplierId',
    foreignKeys: {
      'productVariantId': { relatedTable: 'product-variants', displayField: 'sku', resolvedColumn: 'variantSku' },
      'organizationId': { relatedTable: 'organizations', displayField: 'displayName', resolvedColumn: 'supplierName' },
    },
    // Additional resolved columns from backend: variantSku, productName, supplierName
  },
  'product-attribute-definitions': {
    primaryKey: 'productAttributeDefinitionId',
    foreignKeys: {},
  },
  'product-attribute-values': {
    primaryKey: 'productAttributeValueId',
    foreignKeys: {
      'productAttributeDefinitionId': { relatedTable: 'product-attribute-definitions', displayField: 'name', resolvedColumn: 'attributeName' },
      'productId': { relatedTable: 'products', displayField: 'name', resolvedColumn: 'productName' },
      'productVariantId': { relatedTable: 'product-variants', displayField: 'sku', resolvedColumn: 'variantSku' },
    },
  },
  'product-categories': {
    primaryKey: 'productCategoryId',
    foreignKeys: {
      'productId': { relatedTable: 'products', displayField: 'name', resolvedColumn: 'productName' },
      'categoryId': { relatedTable: 'categories', displayField: 'name', resolvedColumn: 'categoryName' },
    },
  },
  'product-bundles': {
    primaryKey: 'productBundleId',
    foreignKeys: {
      'productId': { relatedTable: 'products', displayField: 'name', resolvedColumn: 'productName' },
    },
  },
  'product-bundle-items': {
    primaryKey: 'productBundleId',
    foreignKeys: {
      'productBundleId': { relatedTable: 'product-bundles', displayField: 'name', resolvedColumn: 'bundleName' },
      'productVariantId': { relatedTable: 'product-variants', displayField: 'sku', resolvedColumn: 'variantSku' },
    },
  },
  'product-media': {
    primaryKey: 'productMediaId',
    foreignKeys: {
      'productId': { relatedTable: 'products', displayField: 'name', resolvedColumn: 'productName' },
      'productVariantId': { relatedTable: 'product-variants', displayField: 'sku', resolvedColumn: 'variantSku' },
    },
  },
  'product-tags': {
    primaryKey: 'productTagId',
    foreignKeys: {
      'productId': { relatedTable: 'products', displayField: 'name', resolvedColumn: 'productName' },
    },
  },

  // ─────────────────────────────────────────────────────────────────────────
  // CONTENT
  // ─────────────────────────────────────────────────────────────────────────
  'collections': {
    primaryKey: 'collectionId',
    foreignKeys: {},
  },
  'collection-products': {
    primaryKey: 'collectionProductId',
    foreignKeys: {
      'collectionId': { relatedTable: 'collections', displayField: 'name', resolvedColumn: 'collectionName' },
      'productId': { relatedTable: 'products', displayField: 'name', resolvedColumn: 'productName' },
    },
  },

  // ─────────────────────────────────────────────────────────────────────────
  // PRICING
  // ─────────────────────────────────────────────────────────────────────────
  'price-lists': {
    primaryKey: 'priceListId',
    foreignKeys: {},
  },
  'price-list-items': {
    primaryKey: 'priceListItemId',
    foreignKeys: {
      'priceListId': { relatedTable: 'price-lists', displayField: 'name', resolvedColumn: 'priceListName' },
      'productVariantId': { relatedTable: 'product-variants', displayField: 'sku', resolvedColumn: 'variantSku' },
    },
  },
  'promotions': {
    primaryKey: 'promotionId',
    foreignKeys: {},
  },
  'promotion-scopes': {
    primaryKey: 'promotionScopeId',
    foreignKeys: {
      'promotionId': { relatedTable: 'promotions', displayField: 'name', resolvedColumn: 'promotionName' },
    },
  },
  'tax-categories': {
    primaryKey: 'taxCategoryId',
    foreignKeys: {},
  },

  // ─────────────────────────────────────────────────────────────────────────
  // INVENTORY
  // ─────────────────────────────────────────────────────────────────────────
  'warehouses': {
    primaryKey: 'warehouseId',
    foreignKeys: {},
  },
  'stock-items': {
    primaryKey: 'stockItemId',
    foreignKeys: {
      'warehouseId': { relatedTable: 'warehouses', displayField: 'name', resolvedColumn: 'warehouseName' },
      'productVariantId': { relatedTable: 'product-variants', displayField: 'sku', resolvedColumn: 'variantSku' },
    },
  },
  'inventory-reservations': {
    primaryKey: 'inventoryReservationId',
    foreignKeys: {
      'warehouseId': { relatedTable: 'warehouses', displayField: 'name', resolvedColumn: 'warehouseName' },
      'productVariantId': { relatedTable: 'product-variants', displayField: 'sku', resolvedColumn: 'variantSku' },
      'orderId': { relatedTable: 'orders', displayField: 'orderNumber', resolvedColumn: 'orderNumber' },
    },
  },
  'lots': {
    primaryKey: 'lotId',
    foreignKeys: {
      'productVariantId': { relatedTable: 'product-variants', displayField: 'sku', resolvedColumn: 'variantSku' },
    },
    // Additional resolved columns from backend: variantSku, productName
  },
  'lot-stock-items': {
    primaryKey: 'lotStockItemId',
    foreignKeys: {
      'warehouseId': { relatedTable: 'warehouses', displayField: 'name', resolvedColumn: 'warehouseName' },
      'lotId': { relatedTable: 'lots', displayField: 'lotNumber', resolvedColumn: 'lotNumber' },
    },
  },

  // ─────────────────────────────────────────────────────────────────────────
  // STORES
  // ─────────────────────────────────────────────────────────────────────────
  'store-locations': {
    primaryKey: 'storeLocationId',
    foreignKeys: {
      'warehouseId': { relatedTable: 'warehouses', displayField: 'name', resolvedColumn: 'warehouseName' },
      'addressId': { relatedTable: 'customer-addresses', displayField: 'line1', resolvedColumn: 'addressLine1' },
    },
  },
  'store-hours': {
    primaryKey: 'storeHoursId',
    foreignKeys: {
      'storeLocationId': { relatedTable: 'store-locations', displayField: 'name', resolvedColumn: 'storeName' },
    },
  },

  // ─────────────────────────────────────────────────────────────────────────
  // SALES
  // ─────────────────────────────────────────────────────────────────────────
  'carts': {
    primaryKey: 'cartId',
    foreignKeys: {
      'customerId': { relatedTable: 'customer-accounts', displayField: 'givenName,familyName', resolvedColumn: 'customerName' },
    },
  },
  'orders': {
    primaryKey: 'orderId',
    foreignKeys: {
      'customerId': { relatedTable: 'customer-accounts', displayField: 'givenName,familyName', resolvedColumn: 'customerName' },
      'shippingAddressId': { relatedTable: 'customer-addresses', displayField: 'line1', resolvedColumn: 'shippingAddress' },
      'billingAddressId': { relatedTable: 'customer-addresses', displayField: 'line1', resolvedColumn: 'billingAddress' },
    },
  },

  // ─────────────────────────────────────────────────────────────────────────
  // SHIPPING
  // ─────────────────────────────────────────────────────────────────────────
  'shipping-carriers': {
    primaryKey: 'shippingCarrierId',
    foreignKeys: {},
  },
  'shipping-charge-types': {
    primaryKey: 'shippingChargeTypeId',
    foreignKeys: {},
  },
  'shipping-rate-quotes': {
    primaryKey: 'shippingRateQuoteId',
    foreignKeys: {
      'shippingCarrierId': { relatedTable: 'shipping-carriers', displayField: 'name', resolvedColumn: 'carrierName' },
      'orderId': { relatedTable: 'orders', displayField: 'orderNumber', resolvedColumn: 'orderNumber' },
    },
  },
  'shipping-rate-quote-charges': {
    primaryKey: 'shippingRateQuoteChargeId',
    foreignKeys: {
      'shippingRateQuoteId': { relatedTable: 'shipping-rate-quotes', displayField: 'shippingRateQuoteId', resolvedColumn: 'shippingRateQuoteId' },
      'shippingChargeTypeId': { relatedTable: 'shipping-charge-types', displayField: 'name', resolvedColumn: 'chargeTypeName' },
    },
  },
  'delivery-windows': {
    primaryKey: 'deliveryWindowId',
    foreignKeys: {
      'orderId': { relatedTable: 'orders', displayField: 'orderNumber', resolvedColumn: 'orderNumber' },
    },
  },
  'shipments': {
    primaryKey: 'shipmentId',
    foreignKeys: {
      'orderId': { relatedTable: 'orders', displayField: 'orderNumber', resolvedColumn: 'orderNumber' },
      'shippingCarrierId': { relatedTable: 'shipping-carriers', displayField: 'name', resolvedColumn: 'carrierName' },
      'warehouseId': { relatedTable: 'warehouses', displayField: 'name', resolvedColumn: 'warehouseName' },
    },
  },
  'shipment-items': {
    primaryKey: 'shipmentItemId',
    foreignKeys: {
      'shipmentId': { relatedTable: 'shipments', displayField: 'trackingNumber', resolvedColumn: 'shipmentNumber' },
      'orderId': { relatedTable: 'orders', displayField: 'orderNumber', resolvedColumn: 'orderNumber' },
      'productVariantId': { relatedTable: 'product-variants', displayField: 'sku', resolvedColumn: 'variantSku' },
    },
  },
  'shipment-item-lots': {
    primaryKey: 'shipmentItemLotId',
    foreignKeys: {
      'shipmentId': { relatedTable: 'shipments', displayField: 'trackingNumber', resolvedColumn: 'shipmentTracking' },
      'lotId': { relatedTable: 'lots', displayField: 'lotNumber', resolvedColumn: 'lotNumber' },
    },
  },
  'shipment-export-documents': {
    primaryKey: 'shipmentExportDocumentId',
    foreignKeys: {
      'shipmentId': { relatedTable: 'shipments', displayField: 'trackingNumber', resolvedColumn: 'shipmentTracking' },
    },
  },
  'shipment-charges': {
    primaryKey: 'shipmentChargeId',
    foreignKeys: {
      'shipmentId': { relatedTable: 'shipments', displayField: 'trackingNumber', resolvedColumn: 'shipmentTracking' },
      'shippingChargeTypeId': { relatedTable: 'shipping-charge-types', displayField: 'name', resolvedColumn: 'chargeTypeName' },
    },
  },

  // ─────────────────────────────────────────────────────────────────────────
  // PAYMENTS
  // ─────────────────────────────────────────────────────────────────────────
  'gift-cards': {
    primaryKey: 'giftCardId',
    foreignKeys: {},
  },
  'payment-transactions': {
    primaryKey: 'paymentTransactionId',
    foreignKeys: {
      'orderId': { relatedTable: 'orders', displayField: 'orderNumber', resolvedColumn: 'orderNumber' },
    },
  },

  // ─────────────────────────────────────────────────────────────────────────
  // RETURNS
  // ─────────────────────────────────────────────────────────────────────────
  'return-requests': {
    primaryKey: 'returnRequestId',
    foreignKeys: {
      'orderId': { relatedTable: 'orders', displayField: 'orderNumber', resolvedColumn: 'orderNumber' },
      'customerId': { relatedTable: 'customer-accounts', displayField: 'givenName,familyName', resolvedColumn: 'customerName' },
    },
  },
  'return-request-items': {
    primaryKey: 'returnRequestItemId',
    foreignKeys: {
      'returnRequestId': { relatedTable: 'return-requests', displayField: 'returnRequestId', resolvedColumn: 'returnRequestId' },
      'orderId': { relatedTable: 'orders', displayField: 'orderNumber', resolvedColumn: 'orderNumber' },
    },
  },
  'warranties': {
    primaryKey: 'warrantyId',
    foreignKeys: {
      'productVariantId': { relatedTable: 'product-variants', displayField: 'sku', resolvedColumn: 'variantSku' },
    },
  },

  // ─────────────────────────────────────────────────────────────────────────
  // MARKETING
  // ─────────────────────────────────────────────────────────────────────────
  'customer-segments': {
    primaryKey: 'customerSegmentId',
    foreignKeys: {},
  },
  'segment-members': {
    primaryKey: 'segmentMemberId',
    foreignKeys: {
      'customerSegmentId': { relatedTable: 'customer-segments', displayField: 'name', resolvedColumn: 'segmentName' },
      'customerId': { relatedTable: 'customer-accounts', displayField: 'givenName,familyName', resolvedColumn: 'customerName' },
    },
  },

  // ─────────────────────────────────────────────────────────────────────────
  // OPERATIONS
  // ─────────────────────────────────────────────────────────────────────────
  'outbox-events': {
    primaryKey: 'outboxEventId',
    foreignKeys: {},
  },
  'audit-logs': {
    primaryKey: 'auditLogId',
    foreignKeys: {
      'userId': { relatedTable: 'users', displayField: 'email', resolvedColumn: 'userEmail' },
    },
  },
  'document-links': {
    primaryKey: 'documentLinkId',
    foreignKeys: {},
  },
  'product-recalls': {
    primaryKey: 'productRecallId',
    foreignKeys: {
      'productId': { relatedTable: 'products', displayField: 'name', resolvedColumn: 'productName' },
    },
  },

  // ─────────────────────────────────────────────────────────────────────────
  // ANALYTICS
  // ─────────────────────────────────────────────────────────────────────────
  'sessions': {
    primaryKey: 'sessionId',
    foreignKeys: {
      'customerId': { relatedTable: 'customer-accounts', displayField: 'givenName,familyName', resolvedColumn: 'customerName' },
    },
  },
  'search-events': {
    primaryKey: 'searchEventId',
    foreignKeys: {
      'sessionId': { relatedTable: 'sessions', displayField: 'sessionId', resolvedColumn: 'sessionRef' },
    },
  },
  'visit-events': {
    primaryKey: 'visitEventId',
    foreignKeys: {
      'sessionId': { relatedTable: 'sessions', displayField: 'sessionId', resolvedColumn: 'sessionRef' },
    },
  },
  'experiments': {
    primaryKey: 'experimentId',
    foreignKeys: {},
  },
  'experiment-variants': {
    primaryKey: 'experimentVariantId',
    foreignKeys: {
      'experimentId': { relatedTable: 'experiments', displayField: 'name', resolvedColumn: 'experimentName' },
    },
  },
  'experiment-results': {
    primaryKey: 'experimentResultId',
    foreignKeys: {
      'experimentId': { relatedTable: 'experiments', displayField: 'name', resolvedColumn: 'experimentName' },
      'experimentVariantId': { relatedTable: 'experiment-variants', displayField: 'name', resolvedColumn: 'variantName' },
    },
  },
  'error-events': {
    primaryKey: 'errorEventId',
    foreignKeys: {
      'sessionId': { relatedTable: 'sessions', displayField: 'sessionId', resolvedColumn: 'sessionRef' },
    },
  },
  'performance-events': {
    primaryKey: 'performanceEventId',
    foreignKeys: {
      'sessionId': { relatedTable: 'sessions', displayField: 'sessionId', resolvedColumn: 'sessionRef' },
    },
  },
  'daily-kpi-snapshots': {
    primaryKey: 'dailyKpiSnapshotId',
    foreignKeys: {},
  },
  'recommendation-analytics': {
    primaryKey: 'recommendationEventId',
    foreignKeys: {
      'sessionId': { relatedTable: 'sessions', displayField: 'sessionId', resolvedColumn: 'sessionRef' },
      'productId': { relatedTable: 'products', displayField: 'name', resolvedColumn: 'productName' },
    },
  },
};

/**
 * Get column mapping for a specific entity
 * @param {string} entityId - The entity/table identifier
 * @returns {Object} Column mapping configuration
 */
export const getColumnMapping = (entityId) => {
  return COLUMN_MAPPINGS[entityId] || { primaryKey: null, foreignKeys: {} };
};

/**
 * Check if a column is the primary key for the entity
 * @param {string} entityId - The entity/table identifier
 * @param {string} columnKey - The column key to check
 * @returns {boolean}
 */
export const isPrimaryKeyColumn = (entityId, columnKey) => {
  const mapping = getColumnMapping(entityId);
  if (!mapping.primaryKey) return false;
  // Case-insensitive comparison
  return columnKey.toLowerCase() === mapping.primaryKey.toLowerCase();
};

/**
 * Check if a column is a foreign key
 * @param {string} entityId - The entity/table identifier
 * @param {string} columnKey - The column key to check
 * @returns {Object|null} Foreign key config or null
 */
export const getForeignKeyConfig = (entityId, columnKey) => {
  const mapping = getColumnMapping(entityId);
  const fkKeys = Object.keys(mapping.foreignKeys);
  // Case-insensitive lookup
  const matchedKey = fkKeys.find(k => k.toLowerCase() === columnKey.toLowerCase());
  return matchedKey ? mapping.foreignKeys[matchedKey] : null;
};

// Columns to hide in Simple mode (technical/audit columns)
const SIMPLE_MODE_HIDDEN_COLUMNS = [
  'createdat',
  'updatedat',
  'created_at',
  'updated_at',
  'modifiedat',
  'modified_at',
];

/**
 * Transform columns for Simple mode view
 * - Hides primary key column (table's own ID)
 * - Hides foreign key ID columns only if a resolved name column exists
 * - Hides audit/timestamp columns (createdAt, updatedAt)
 * - Ensures isActive column is always present
 * - Keeps original column order
 * @param {string} entityId - The entity/table identifier  
 * @param {Array} columns - Original columns from API
 * @param {string} mode - 'simple' or 'advanced'
 * @returns {Array} Transformed columns
 */
export const transformColumnsForMode = (entityId, columns, mode) => {
  // Helper to ensure isActive column is present
  const ensureIsActiveColumn = (cols) => {
    if (!cols || !Array.isArray(cols)) return cols;
    const hasIsActive = cols.some(c => 
      (c.key || '').toLowerCase() === 'isactive'
    );
    if (!hasIsActive) {
      // Add isActive column at the end (before any actions)
      return [...cols, { key: 'isActive', label: 'Active' }];
    }
    return cols;
  };
  // If advanced mode is requested, allow specific entity overrides
  if (mode === 'advanced') {
    // For products, return an explicit full column set so advanced users
    // see all database fields even if the API/consumer provides a reduced set.
    if (entityId === 'products') {
      return [
        { key: 'productId', label: 'Product ID' },
        { key: 'skuRoot', label: 'SKU Root' },
        { key: 'slug', label: 'Slug' },
        { key: 'name', label: 'Name' },
        { key: 'description', label: 'Description' },
        { key: 'collectionName', label: 'Collection' },
        { key: 'warrantyDescription', label: 'Warranty' },
        { key: 'taxCategoryId', label: 'Tax Category ID' },
        { key: 'taxCategoryCode', label: 'Tax Category' },
        { key: 'productTypeId', label: 'Product Type ID' },
        { key: 'productTypeName', label: 'Product Type' },
        { key: 'categoryId', label: 'Category ID' },
        { key: 'categoryName', label: 'Category' },
        { key: 'freightClass', label: 'Freight Class' },
        { key: 'status', label: 'Status' },
        { key: 'hsCode', label: 'HS Code' },
        { key: 'countryOfOriginCode', label: 'Country of Origin' },
        { key: 'unitOfMeasure', label: 'Unit of Measure' },
        { key: 'isHazardousMaterial', label: 'Hazardous' },
        { key: 'isPerishable', label: 'Perishable' },
        { key: 'isTemperatureControlled', label: 'Temperature Controlled' },
        { key: 'isFragile', label: 'Fragile' },
        { key: 'isActive', label: 'Active' },
        { key: 'createdAt', label: 'Created At' },
        { key: 'updatedAt', label: 'Updated At' },
      ];
    }

    // Default: in advanced mode fall back to the provided columns with isActive ensured
    return ensureIsActiveColumn(columns);
  }

  if (!columns?.length) {
    return ensureIsActiveColumn(columns);
  }

  const mapping = getColumnMapping(entityId);
  const pkKey = mapping.primaryKey?.toLowerCase() || '';
  const columnKeysLower = columns.map(c => (c.key || '').toLowerCase());
  
  const filteredCols = columns.filter(col => {
    const colKey = (col.key || '').toLowerCase();
    
    // Hide the primary key column in simple mode (table's own ID)
    if (pkKey && colKey === pkKey) {
      return false;
    }
    
    // Hide audit/timestamp columns in simple mode
    if (SIMPLE_MODE_HIDDEN_COLUMNS.includes(colKey)) {
      return false;
    }
    
    // Check if this column is a foreign key
    const fkKeys = Object.keys(mapping.foreignKeys);
    for (const fk of fkKeys) {
      if (fk.toLowerCase() === colKey) {
        // This is a foreign key column
        const fkConfig = mapping.foreignKeys[fk];
        const resolvedColKey = fkConfig.resolvedColumn?.toLowerCase();
        
        // Hide FK ID only if the resolved name column exists in the data
        if (resolvedColKey && columnKeysLower.includes(resolvedColKey)) {
          return false;
        }
        
        // Also check for common naming patterns (e.g., departmentId -> departmentName)
        const baseKey = colKey.replace(/id$/i, '');
        const possibleNameCols = [
          `${baseKey}name`,
          `${baseKey}_name`,
          `${baseKey}displayname`,
          `${baseKey}title`,
        ];
        
        for (const nameCol of possibleNameCols) {
          if (columnKeysLower.includes(nameCol)) {
            return false;
          }
        }
      }
    }
    
    return true;
  });

  // Ensure isActive column is present after filtering
  return ensureIsActiveColumn(filteredCols);
};

export default COLUMN_MAPPINGS;
