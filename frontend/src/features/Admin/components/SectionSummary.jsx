// components/SectionSummary.jsx
// Updated with mode-aware row actions, primary CTA, and column transformation
import { useMemo, useState, useCallback, useEffect } from 'react';
import DataTable from './DataTable';
import AddModal from './AddModal';
import ProductGalleryView from './ProductGalleryView';
import { useAdminMode } from '../context/AdminModeContext';
import { getRowActions, getPrimaryCta, getTableName, API_ENDPOINTS } from '../config/adminConfigV3';
import { transformColumnsForMode } from '../config/columnMappings';
import { getFormConfig, getCreateEndpoint } from '../config/formConfigs';

const ENTITY_ID_FIELD_MAP = {
  'organizations': ['organizationId', 'OrganizationId'],
  'users': ['userId', 'UserId'],
  'roles': ['roleId', 'RoleId'],
  'permissions': ['permissionId', 'PermissionId'],
  'role-permissions': ['rolePermissionId', 'RolePermissionId'],
  'customer-accounts': ['customerId', 'CustomerId'],
  'customer-addresses': ['addressId', 'AddressId'],
  'customer-lists': ['customerListId', 'CustomerListId'],
  'customer-list-items': ['customerListItemId', 'CustomerListItemId'],
  'customer-subscriptions': ['subscriptionId', 'SubscriptionId'],
  'departments': ['departmentId', 'DepartmentId'],
  'categories': ['categoryId', 'CategoryId'],
  'product-types': ['productTypeId', 'ProductTypeId'],
  'products': ['productId', 'ProductId'],
  'product-variants': ['productVariantId', 'ProductVariantId'],
  'product-suppliers': ['productSupplierId', 'ProductSupplierId'],
  'product-attribute-definitions': ['productAttributeDefinitionId', 'ProductAttributeDefinitionId'],
  'product-attribute-values': ['productAttributeValueId', 'ProductAttributeValueId'],
  'product-categories': ['productCategoryId', 'ProductCategoryId'],
  'product-bundles': ['productBundleId', 'ProductBundleId'],
  'product-bundle-items': ['productBundleItemId', 'ProductBundleItemId'],
  'product-media': ['productMediaId', 'ProductMediaId'],
  'product-tags': ['productTagId', 'ProductTagId'],
  'collections': ['collectionId', 'CollectionId'],
  'collection-products': ['collectionProductId', 'CollectionProductId'],
  'price-lists': ['priceListId', 'PriceListId'],
  'price-list-items': ['priceListItemId', 'PriceListItemId'],
  'promotions': ['promotionId', 'PromotionId'],
  'promotion-scopes': ['promotionScopeId', 'PromotionScopeId'],
  'tax-categories': ['taxCategoryId', 'TaxCategoryId'],
  'warehouses': ['warehouseId', 'WarehouseId'],
  'stock-items': ['stockItemId', 'StockItemId'],
  'inventory-reservations': ['inventoryReservationId', 'InventoryReservationId'],
  'lots': ['lotId', 'LotId'],
  'lot-stock-items': ['lotStockItemId', 'LotStockItemId'],
  'store-locations': ['storeLocationId', 'StoreLocationId'],
  'store-hours': ['storeHoursId', 'StoreHoursId'],
  'carts': ['cartId', 'CartId'],
  'orders': ['orderId', 'OrderId'],
  'cart-items': ['cartItemId', 'CartItemId'],
  'order-items': ['orderItemId', 'OrderItemId'],
  'order-status-history': ['orderStatusHistoryId', 'OrderStatusHistoryId'],
  'order-promotions': ['orderPromotionId', 'OrderPromotionId'],
  'shipping-carriers': ['shippingCarrierId', 'ShippingCarrierId'],
  'shipping-charge-types': ['shippingChargeTypeId', 'ShippingChargeTypeId'],
  'shipping-rate-quotes': ['shippingRateQuoteId', 'ShippingRateQuoteId'],
  'shipping-rate-quote-charges': ['shippingRateQuoteChargeId', 'ShippingRateQuoteChargeId'],
  'delivery-windows': ['deliveryWindowId', 'DeliveryWindowId'],
  'shipments': ['shipmentId', 'ShipmentId'],
  'shipment-items': ['shipmentItemId', 'ShipmentItemId'],
  'shipment-item-lots': ['shipmentItemLotId', 'ShipmentItemLotId'],
  'shipment-export-documents': ['shipmentExportDocumentId', 'ShipmentExportDocumentId'],
  'shipment-charges': ['shipmentChargeId', 'ShipmentChargeId'],
  'gift-cards': ['giftCardId', 'GiftCardId'],
  'payment-transactions': ['paymentTransactionId', 'PaymentTransactionId'],
  'return-requests': ['returnRequestId', 'ReturnRequestId'],
  'return-request-items': ['returnRequestItemId', 'ReturnRequestItemId'],
  'warranties': ['warrantyId', 'WarrantyId'],
  'customer-segments': ['customerSegmentId', 'CustomerSegmentId'],
  'segment-members': ['segmentMemberId', 'SegmentMemberId'],
  'document-links': ['documentLinkId', 'DocumentLinkId'],
  'product-recalls': ['productRecallId', 'ProductRecallId'],
  'experiments': ['experimentId', 'ExperimentId'],
  'experiment-variants': ['experimentVariantId', 'ExperimentVariantId'],
};

const getPrimaryKeyField = (subSectionId) => {
  const fields = ENTITY_ID_FIELD_MAP[subSectionId];
  return fields && fields.length > 0 ? fields[0] : null;
};

// Helper to extract the entity primary key ID from a row
const getEntityId = (row, subSectionId) => {
  if (!row) return null;
  // Common ID field patterns mapped by entity type
  const fields = ENTITY_ID_FIELD_MAP[subSectionId] || [];
  for (const field of fields) {
    if (row[field] !== undefined && row[field] !== null) {
      return row[field];
    }
  }
  // Fallback to common id fields
  return row.id ?? row.Id ?? row.ID ?? null;
};

const getRowValue = (row, candidates = []) => {
  if (!row || !Array.isArray(candidates)) return null;
  for (const key of candidates) {
    if (row[key] !== undefined && row[key] !== null) {
      return row[key];
    }
  }
  return null;
};

const SPECIAL_ENTITY_PATH_BUILDERS = {
  'product-bundle-items': (row) => {
    const bundleId = getRowValue(row, ['productBundleId', 'ProductBundleId']);
    const variantId = getRowValue(row, ['productVariantId', 'ProductVariantId']);
    if (!bundleId || !variantId) return null;
    return `/${bundleId}/${variantId}`;
  },
  'price-list-items': (row) => {
    const priceListId = getRowValue(row, ['priceListId', 'PriceListId']);
    const variantId = getRowValue(row, ['productVariantId', 'ProductVariantId']);
    if (!priceListId || !variantId) return null;
    return `/${priceListId}/${variantId}`;
  },
  'collection-products': (row) => {
    const collectionId = getRowValue(row, ['collectionId', 'CollectionId']);
    const productId = getRowValue(row, ['productId', 'ProductId']);
    if (!collectionId || !productId) return null;
    return `/${collectionId}/${productId}`;
  },
  'role-permissions': (row) => {
    const roleId = getRowValue(row, ['roleId', 'RoleId']);
    const permissionId = getRowValue(row, ['permissionId', 'PermissionId']);
    if (!roleId || !permissionId) return null;
    return `/${roleId}/${permissionId}`;
  },
};

const buildEntityPath = (row, subSectionId) => {
  const endpoint = API_ENDPOINTS[subSectionId];
  if (!endpoint) return null;

  const specialBuilder = SPECIAL_ENTITY_PATH_BUILDERS[subSectionId];
  if (specialBuilder) {
    const suffix = specialBuilder(row);
    if (!suffix) return null;
    return `${endpoint}${suffix}`;
  }

  const entityId = getEntityId(row, subSectionId);
  if (!entityId) return null;
  return `${endpoint}/${entityId}`;
};

const mapRowToFormData = (row, formConfig) => {
  if (!row || !formConfig?.sections) return row || {};
  const normalized = { ...row };
  const toPascal = (name) => {
    if (!name) return '';
    return name.charAt(0).toUpperCase() + name.slice(1);
  };

  formConfig.sections.forEach((section) => {
    section.fields?.forEach((field) => {
      const name = field.name;
      if (!name) return;
      const candidates = [
        name,
        toPascal(name),
        name.replace(/([A-Z])/g, '_$1').toLowerCase(),
      ];
      for (const key of candidates) {
        if (row[key] !== undefined && row[key] !== null) {
          normalized[name] = row[key];
          return;
        }
      }
    });
  });

  return normalized;
};

// Helper to check if a row is active
const isRowActive = (row) => {
  const val = row.isActive ?? row.IsActive ?? row.active ?? row.Active ?? row.is_active ?? true;
  if (typeof val === 'boolean') return val;
  if (typeof val === 'number') return val !== 0;
  if (typeof val === 'string') {
    const normalized = val.trim().toLowerCase();
    return ['true', '1', 'active', 'enabled', 'yes', 'y'].includes(normalized);
  }
  return Boolean(val);
};

// Sort rows with inactive rows at the end
const sortRowsWithInactiveAtEnd = (rowsArray) => {
  if (!Array.isArray(rowsArray)) return rowsArray;
  return [...rowsArray].sort((a, b) => {
    const aActive = isRowActive(a);
    const bActive = isRowActive(b);
    if (aActive === bActive) return 0;
    return aActive ? -1 : 1; // Active rows come first
  });
};

const SectionSummary = ({
  commentary,
  rows,
  activeSubSection,
  columns,
  activeQuickActionLabel,
  onDataChange,
}) => {
  const { mode } = useAdminMode();
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [submitError, setSubmitError] = useState(null);
  const [editingRow, setEditingRow] = useState(null);
  const [isEditMode, setIsEditMode] = useState(false);
  
  // Gallery view is only available for products and product-variants
  const isGallerySection = activeSubSection?.id === 'products' || activeSubSection?.id === 'product-variants';
  
  // Gallery view state
  const [showGalleryView, setShowGalleryView] = useState(false);
  
  // Track the current section ID to detect changes
  const currentSectionId = activeSubSection?.id;

  // Handle section changes - auto-open gallery for products AND product-variants
  useEffect(() => {
    if (currentSectionId === 'products' || currentSectionId === 'product-variants') {
      setShowGalleryView(true);
    } else {
      setShowGalleryView(false);
    }
  }, [currentSectionId]);

  const handleOpenEditModal = useCallback((row) => {
    if (!row) return;
    setEditingRow(row);
    setIsEditMode(true);
    setSubmitError(null);
    setIsModalOpen(true);
  }, []);

  const handleRowClick = useCallback((row) => {
    handleOpenEditModal(row);
  }, [handleOpenEditModal]);

  // Get mode-filtered row actions with onClick handlers
  const handleSoftDelete = useCallback(async (row) => {
    const entityId = getEntityId(row, activeSubSection?.id);
    if (!entityId) {
      console.error('Could not determine entity ID for row:', row);
      alert('Error: Could not determine entity ID');
      return;
    }

    // Determine resource name (e.g. '/api/products' -> 'products')
    const endpoint = API_ENDPOINTS[activeSubSection?.id];
    if (!endpoint) {
      console.error('No API endpoint configured for:', activeSubSection?.id);
      alert('Error: No API endpoint configured for this entity');
      return;
    }
    // Prefer using the logical sub-section id as resource key (matches backend allowlist)
    const resource = activeSubSection?.id || endpoint.replace(/^\/+/, '').replace(/^api\//i, '').split('/')[0];
    const entityName = row.name || row.displayName || row.title || row.email || entityId;

    const base = import.meta.env.VITE_API_BASE_URL || '';
    try {
      if (row.isActive ?? row.IsActive ?? true) {
        // Soft-delete
        if (!window.confirm(`Are you sure you want to deactivate "${entityName}"? This will set the item as inactive.`)) return;
        const url = `${base}/api/soft-delete/${resource}/${entityId}`;
        const res = await fetch(url, { method: 'POST' });
        if (!res.ok) {
          const body = await res.json().catch(() => null);
          throw new Error(body?.message || `Failed to deactivate (${res.status})`);
        }
        if (onDataChange) onDataChange();
        console.log('Successfully deactivated:', entityId);
        return;
      }

      // If already inactive, perform permanent delete
      if (!window.confirm(`Item "${entityName}" is already deactivated. Permanently delete? This action cannot be undone.`)) return;
      const delUrl = `${base}/api/soft-delete/${resource}/${entityId}`;
      const delRes = await fetch(delUrl, { method: 'DELETE' });
      if (!delRes.ok) {
        const body = await delRes.json().catch(() => null);
        throw new Error(body?.message || `Failed to permanently delete (${delRes.status})`);
      }
      if (onDataChange) onDataChange();
      console.log('Permanently deleted:', entityId);
    } catch (err) {
      console.error('Soft delete failed:', err);
      alert(`Failed: ${err.message}`);
    }
  }, [activeSubSection?.id, onDataChange]);

  const handleEdit = useCallback((row) => {
    handleOpenEditModal(row);
  }, [handleOpenEditModal]);

  const handleToggleActive = useCallback(async (row, nextValue) => {
    const entityId = getEntityId(row, activeSubSection?.id);
    if (!entityId) {
      console.error('Could not determine entity ID for row:', row);
      alert('Error: Could not determine entity ID for this row');
      return false;
    }

    const endpoint = API_ENDPOINTS[activeSubSection?.id];
    if (!endpoint) {
      console.error('No API endpoint configured for:', activeSubSection?.id);
      alert('Error: No API endpoint configured for this entity');
      return false;
    }
    // Prefer using the logical sub-section id as resource key (matches backend allowlist)
    const resource = activeSubSection?.id || endpoint.replace(/^\/+/, '').replace(/^api\//i, '').split('/')[0];
    try {
      const base = import.meta.env.VITE_API_BASE_URL || '';
      if (nextValue) {
        // restore
        const url = `${base}/api/soft-delete/${resource}/${entityId}/restore`;
        const res = await fetch(url, { method: 'POST' });
        if (!res.ok) {
          const body = await res.json().catch(() => null);
          throw new Error(body?.message || `Failed to restore: ${res.status}`);
        }
      } else {
        // soft-delete
        const url = `${base}/api/soft-delete/${resource}/${entityId}`;
        const res = await fetch(url, { method: 'POST' });
        if (!res.ok) {
          const body = await res.json().catch(() => null);
          throw new Error(body?.message || `Failed to deactivate: ${res.status}`);
        }
      }

      if (onDataChange) onDataChange();
      return true;
    } catch (error) {
      console.error('Failed to toggle isActive:', error);
      alert(`Failed to update active status: ${error.message}`);
      return false;
    }
  }, [activeSubSection?.id, onDataChange]);

  const rowActions = useMemo(() => {
    if (!activeSubSection?.id) return [];
    const baseActions = getRowActions(activeSubSection.id, mode);
    
    // Add onClick handlers to actions
    return baseActions.map(action => {
      if (action.id === 'delete') {
        return { ...action, onClick: handleSoftDelete };
      }
      if (action.id === 'edit') {
        return { ...action, onClick: handleEdit };
      }
      return action;
    });
  }, [activeSubSection?.id, mode, handleSoftDelete, handleEdit]);

  // Transform columns based on mode
  // In Simple mode: hides own table ID, replaces FK IDs with resolved names
  const transformedColumns = useMemo(() => {
    if (!activeSubSection?.id || !columns?.length) return columns;
    const cols = transformColumnsForMode(activeSubSection.id, columns, mode) || [];

    // Ensure product-variants include FinishOptions and OptionJson columns so admin
    // can see and search these values even if the API projection omits them.
    if (activeSubSection?.id === 'product-variants') {
      const keys = cols.map((c) => (c.key || c.label || '').toLowerCase());
      const hasFinish = keys.includes('finishoptions');
      const hasOption = keys.includes('optionjson');

      // Insert after leadTimeDays if present, otherwise append to end
      const insertAfterKey = 'leadtimedays';
      const insertIndex = cols.findIndex((c) => ((c.key || c.label || '').toLowerCase() === insertAfterKey));

      if (insertIndex !== -1) {
        // Insert in order: FinishOptions then OptionJson (skip if already present)
        let offset = 1;
        if (!hasFinish) {
          cols.splice(insertIndex + offset, 0, { key: 'finishOptions', label: 'Finish Options' });
          offset += 1;
        }
        if (!hasOption) {
          cols.splice(insertIndex + offset, 0, { key: 'optionJson', label: 'Options (JSON)' });
        }
      } else {
        if (!hasFinish) cols.push({ key: 'finishOptions', label: 'Finish Options' });
        if (!hasOption) cols.push({ key: 'optionJson', label: 'Options (JSON)' });
      }
    }

    return cols;
  }, [activeSubSection?.id, columns, mode]);

  // Get primary CTA for this sub-section
  const primaryCta = useMemo(() => {
    if (!activeSubSection?.id) return null;
    return getPrimaryCta(activeSubSection.id);
  }, [activeSubSection?.id]);

  const modalTitle = isEditMode
    ? `Edit ${activeSubSection?.label || 'item'}`
    : primaryCta?.label || `Add ${activeSubSection?.label || 'item'}`;

  // Get form configuration for this entity type
  const formConfig = useMemo(() => {
    if (!activeSubSection?.id) return null;
    return getFormConfig(activeSubSection.id);
  }, [activeSubSection?.id]);

  const editingInitialData = useMemo(() => {
    if (!editingRow) return null;
    if (!formConfig) return editingRow;
    return mapRowToFormData(editingRow, formConfig);
  }, [editingRow, formConfig]);

  // Get table title
  const tableTitle = useMemo(() => {
    if (!activeSubSection) return '';
    if (activeQuickActionLabel) return activeQuickActionLabel;
    return getTableName(activeSubSection.id) || activeSubSection.label;
  }, [activeSubSection, activeQuickActionLabel]);

  const handlePrimaryCtaClick = () => {
    if (primaryCta?.action === 'openModal') {
      setEditingRow(null);
      setIsEditMode(false);
      setIsModalOpen(true);
      setSubmitError(null);
    } else {
      console.log('Primary CTA clicked', primaryCta);
    }
  };

  const handleModalClose = () => {
    setIsModalOpen(false);
    setSubmitError(null);
    setEditingRow(null);
    setIsEditMode(false);
  };

  const handleModalSubmit = useCallback(async (formData) => {
    const isEditingEntry = Boolean(editingRow);
    const endpoint = getCreateEndpoint(activeSubSection?.id);
    const entityId = isEditingEntry ? getEntityId(editingRow, activeSubSection?.id) : null;
    if (!endpoint && !isEditingEntry) {
      setSubmitError('No endpoint configured for this entity');
      return;
    }

    setIsSubmitting(true);
    setSubmitError(null);

    // Client-side validation: Products must have a category selected
    if (activeSubSection?.id === 'products' && !formData?.categoryId) {
      // Provide a ModelState-like error object so AddModal can map it to the field
      setSubmitError({ categoryId: ['Category is required'] });
      setIsSubmitting(false);
      return;
    }

    try {
      // Normalize payload for server expectations per-entity
      let payload = { ...formData };
      // Backend UserDto expects GivenName/FamilyName and does not accept passwordHash.
      if (activeSubSection?.id === 'users') {
        payload = {
          organizationId: formData.organizationId || null,
          email: formData.email || '',
          givenName: formData.firstName || formData.givenName || '',
          familyName: formData.lastName || formData.familyName || '',
          isActive: formData.isActive !== undefined ? !!formData.isActive : true,
        };
      }

      // RolePermissions endpoint expects RoleName and PermissionCode in the DTO
      // (the backend validates those fields), so fetch the selected role/permission
      // display values and include them in the payload.
      if (activeSubSection?.id === 'role-permissions') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const [rolesRes, permsRes] = await Promise.all([
            fetch(`${base}/api/roles`),
            fetch(`${base}/api/permissions`),
          ]);

          const parseRows = async (res) => {
            if (!res.ok) return [];
            try {
              const data = await res.json();
              return data.rows || data || [];
            } catch {
              return [];
            }
          };

          const [rolesRows, permsRows] = await Promise.all([parseRows(rolesRes), parseRows(permsRes)]);

          const findById = (rows, id) => {
            if (!rows || !id) return null;
            return rows.find((r) => {
              return (
                String(r.roleId || r.RoleId || r.RoleId).toLowerCase() === String(id).toLowerCase() ||
                String(r.permissionId || r.PermissionId || r.PermissionId).toLowerCase() === String(id).toLowerCase()
              );
            }) || null;
          };

          const selectedRole = findById(rolesRows, formData.roleId);
          const selectedPerm = findById(permsRows, formData.permissionId);

          payload = {
            RoleId: formData.roleId,
            PermissionId: formData.permissionId,
            RoleName: selectedRole?.name || selectedRole?.RoleName || '',
            PermissionCode: selectedPerm?.code || selectedPerm?.PermissionCode || '',
          };
        } catch (err) {
          console.warn('Failed to enrich role-permissions payload:', err);
        }
      }

      // Categories DTO expects DepartmentName alongside DepartmentId per backend DTO (DepartmentName is required)
      if (activeSubSection?.id === 'categories') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const deptId = formData.departmentId;
          if (deptId) {
            const deptRes = await fetch(`${base}/api/departments-catalog/${deptId}`);
            if (deptRes.ok) {
              const dept = await deptRes.json();
              // dept is DepartmentDto { departmentId, name, slug, ... }
              payload = { ...payload, departmentName: dept.name || dept.Name || '' };
            }
          }
        } catch (err) {
          console.warn('Failed to enrich categories payload with department name:', err);
        }
      }

      // ProductVariants endpoint requires ProductName and Status (ModelState expects PascalCase fields)
      if (activeSubSection?.id === 'product-variants') {
        try {
          payload = {
            ...payload,
            ProductName: formData.name || formData.productName || formData.ProductName || '',
            Status: formData.status || formData.Status || 'ACTIVE',
          };
        } catch (err) {
          console.warn('Failed to enrich product-variants payload:', err);
        }
      }

      // ProductTags endpoint expects ProductName and TagLabel alongside IDs/Codes
      if (activeSubSection?.id === 'product-tags') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const productId = formData.productId;
          let productName = '';
          if (productId) {
            try {
              const pres = await fetch(`${base}/api/products/${productId}`);
              if (pres.ok) {
                const pdata = await pres.json();
                // API may return DTO or wrapped object
                productName = pdata?.name || pdata?.Name || pdata?.productName || pdata?.product?.name || '';
              }
            } catch (e) {
              console.warn('Failed to fetch product name for product-tags payload enrichment', e);
            }
          }

          // Determine TagLabel: prefer explicit tagLabel field, otherwise derive from tagCode
          const tagCode = formData.tagCode || formData.TagCode || '';
          const givenLabel = formData.tagLabel || formData.TagLabel || '';
          const deriveLabel = (code) => {
            if (!code) return '';
            // e.g. 'ONLINE_ONLY' -> 'Online Only'
            return String(code).replace(/_/g, ' ').toLowerCase().replace(/(^|\s)\S/g, (t) => t.toUpperCase());
          };

          payload = {
            ...payload,
            ProductName: productName,
            TagCode: tagCode,
            TagLabel: givenLabel || deriveLabel(tagCode) || '',
          };
        } catch (err) {
          console.warn('Failed to enrich product-tags payload:', err);
        }
      }

      // ProductBundles endpoint expects ProductName along with ProductId
      if (activeSubSection?.id === 'product-bundles') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const productId = formData.productId;
          let productName = '';
          if (productId) {
            const productsRes = await fetch(`${base}/api/products`);
            if (productsRes.ok) {
              const data = await productsRes.json();
              const rows = data.rows || data || [];
              const match = rows.find((r) => {
                const idCandidate = r.productId || r.ProductId || r.id || r.Id;
                return idCandidate && String(idCandidate) === String(productId);
              });
              productName = match?.name || match?.Name || '';
            }
          }
          payload = {
            ...payload,
            ProductName: productName || formData.productName || '',
          };
        } catch (err) {
          console.warn('Failed to enrich product-bundles payload with product name:', err);
        }
      }

      // ProductBundleItems endpoint expects BundleName, VariantSku, and ProductName
      if (activeSubSection?.id === 'product-bundle-items') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const [bundlesRes, variantsRes] = await Promise.all([
            fetch(`${base}/api/product-bundles`),
            fetch(`${base}/api/product-variants`),
          ]);

          const parseRows = async (res) => {
            if (!res.ok) return [];
            try {
              const data = await res.json();
              return data.rows || data || [];
            } catch {
              return [];
            }
          };

          const [bundleRows, variantRows] = await Promise.all([parseRows(bundlesRes), parseRows(variantsRes)]);
          const bundleId = formData.productBundleId;
          const variantId = formData.productVariantId;

          const bundle = bundleRows.find((b) => {
            const idCandidate = b.productBundleId || b.ProductBundleId || b.id || b.Id;
            return idCandidate && String(idCandidate) === String(bundleId);
          });
          const variant = variantRows.find((v) => {
            const idCandidate = v.productVariantId || v.ProductVariantId || v.id || v.Id;
            return idCandidate && String(idCandidate) === String(variantId);
          });

          payload = {
            ...payload,
            BundleName: bundle?.name || bundle?.Name || '',
            VariantSku: variant?.sku || variant?.Sku || '',
            ProductName: variant?.productName || variant?.ProductName || '',
          };
        } catch (err) {
          console.warn('Failed to enrich product-bundle-items payload with bundle/variant info:', err);
        }
        delete payload.bundleProductId;
      }

      // CollectionProducts endpoint expects CollectionName and ProductName
      if (activeSubSection?.id === 'collection-products') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const [collectionsRes, productsRes] = await Promise.all([
            fetch(`${base}/api/collections`),
            fetch(`${base}/api/products`),
          ]);

          const parseList = async (res) => {
            if (!res.ok) return [];
            try {
              const data = await res.json();
              return data.rows || data || [];
            } catch {
              return [];
            }
          };

          const [collections, products] = await Promise.all([parseList(collectionsRes), parseList(productsRes)]);
          const collection = collections.find((c) => {
            const idCandidate = c.collectionId || c.CollectionId || c.id || c.Id;
            return idCandidate && String(idCandidate) === String(formData.collectionId);
          });
          const product = products.find((p) => {
            const idCandidate = p.productId || p.ProductId || p.id || p.Id;
            return idCandidate && String(idCandidate) === String(formData.productId);
          });

          payload = {
            ...payload,
            CollectionName: collection?.name || collection?.Name || '',
            ProductName: product?.name || product?.Name || '',
            CollectionProductId: formData.collectionId && formData.productId
              ? `${formData.collectionId}-${formData.productId}`
              : undefined,
          };
        } catch (err) {
          console.warn('Failed to enrich collection-products payload with names:', err);
        }
      }

      if (activeSubSection?.id === 'product-suppliers') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const [variantsRes, orgsRes] = await Promise.all([
            fetch(`${base}/api/product-variants`),
            fetch(`${base}/api/organizations`),
          ]);

          const parse = async (res) => {
            if (!res.ok) return [];
            try {
              const data = await res.json();
              return data.rows || data || [];
            } catch {
              return [];
            }
          };

          const [variants, orgs] = await Promise.all([parse(variantsRes), parse(orgsRes)]);
          const variant = variants.find((v) => {
            const idCandidate = v.productVariantId || v.ProductVariantId || v.id || v.Id;
            return idCandidate && String(idCandidate) === String(formData.productVariantId);
          });
          const supplierOrg = orgs.find((o) => {
            const idCandidate = o.organizationId || o.OrganizationId || o.id || o.Id;
            return idCandidate && String(idCandidate) === String(formData.organizationId);
          });

          payload = {
            ...payload,
            VariantSku: variant?.sku || variant?.Sku || '',
            ProductName: variant?.productName || variant?.ProductName || '',
            SupplierName: supplierOrg?.displayName || supplierOrg?.DisplayName || '',
            Status: payload.status || payload.Status || 'ACTIVE',
            MinimumOrderQuantity: (() => {
              const val = payload.minimumOrderQuantity ?? payload.MinimumOrderQuantity;
              const parsed = val !== undefined ? Number(val) : undefined;
              return Number.isFinite(parsed) && parsed > 0 ? parsed : 1;
            })(),
            IsPreferred: payload.isPreferred ?? payload.IsPreferred ?? false,
            IsActive: payload.isActive ?? payload.IsActive ?? true,
          };
        } catch (err) {
          console.warn('Failed to enrich product-suppliers payload:', err);
        }
      }

      if (activeSubSection?.id === 'promotion-scopes') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const promosRes = await fetch(`${base}/api/promotions`);
          let promo = null;
          if (promosRes.ok) {
            const data = await promosRes.json();
            const rows = data.rows || data || [];
            promo = rows.find((p) => {
              const idCandidate = p.promotionId || p.PromotionId || p.id || p.Id;
              return idCandidate && String(idCandidate) === String(formData.promotionId);
            }) || null;
          }

          const scopedId = payload.scopeReferenceId ?? payload.ScopeReferenceId;
          const cleanedScopedId = scopedId ? scopedId : null;
          const scopedName = payload.scopeReferenceName ?? payload.ScopeReferenceName ?? null;

          payload = {
            ...payload,
            PromotionCode: promo?.code || promo?.Code || '',
            PromotionName: promo?.name || promo?.Name || '',
            ScopeReferenceId: cleanedScopedId,
            ScopeReferenceName: scopedName || null,
            IsActive: payload.isActive ?? payload.IsActive ?? true,
          };
          delete payload.scopeReferenceId;
          delete payload.scopeReferenceName;
        } catch (err) {
          console.warn('Failed to enrich promotion-scopes payload:', err);
        }
      }

      if (activeSubSection?.id === 'stock-items') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const [warehousesRes, variantsRes] = await Promise.all([
            fetch(`${base}/api/warehouses`),
            fetch(`${base}/api/product-variants`),
          ]);

          const parseRows = async (res) => {
            if (!res.ok) return [];
            try {
              const data = await res.json();
              return data.rows || data || [];
            } catch {
              return [];
            }
          };

          const [warehouses, variants] = await Promise.all([parseRows(warehousesRes), parseRows(variantsRes)]);
          const warehouse = warehouses.find((w) => {
            const idCandidate = w.warehouseId || w.WarehouseId || w.id || w.Id;
            return idCandidate && String(idCandidate) === String(formData.warehouseId);
          });
          const variant = variants.find((v) => {
            const idCandidate = v.productVariantId || v.ProductVariantId || v.id || v.Id;
            return idCandidate && String(idCandidate) === String(formData.productVariantId);
          });

          const qtyOnHand = Number(formData.quantityOnHand ?? 0);
          const qtyReserved = Number(formData.quantityReserved ?? 0);
          const safetyStock = Number(formData.reorderPoint ?? 0);

          payload = {
            ...payload,
            WarehouseName: warehouse?.name || warehouse?.Name || '',
            VariantSku: variant?.sku || variant?.Sku || '',
            ProductName: variant?.productName || variant?.ProductName || '',
            OnHandQuantity: Number.isFinite(qtyOnHand) ? qtyOnHand : 0,
            ReservedQuantity: Number.isFinite(qtyReserved) ? qtyReserved : 0,
            SafetyStockQuantity: Number.isFinite(safetyStock) ? safetyStock : 0,
            IsActive: payload.isActive ?? payload.IsActive ?? true,
          };
        } catch (err) {
          console.warn('Failed to enrich stock-items payload:', err);
        }
      }

      if (activeSubSection?.id === 'inventory-reservations') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const [warehousesRes, variantsRes] = await Promise.all([
            fetch(`${base}/api/warehouses`),
            fetch(`${base}/api/product-variants`),
          ]);

          const parseRows = async (res) => {
            if (!res.ok) return [];
            try {
              const data = await res.json();
              return data.rows || data || [];
            } catch {
              return [];
            }
          };

          const [warehouses, variants] = await Promise.all([parseRows(warehousesRes), parseRows(variantsRes)]);
          const warehouse = warehouses.find((w) => {
            const idCandidate = w.warehouseId || w.WarehouseId || w.id || w.Id;
            return idCandidate && String(idCandidate) === String(formData.warehouseId);
          });
          const variant = variants.find((v) => {
            const idCandidate = v.productVariantId || v.ProductVariantId || v.id || v.Id;
            return idCandidate && String(idCandidate) === String(formData.productVariantId);
          });

          const qty = Number(formData.quantity ?? formData.Quantity ?? 0);
          const expires = formData.expiresAt || formData.ExpiresAt;

          payload = {
            ...payload,
            WarehouseName: warehouse?.name || warehouse?.Name || '',
            VariantSku: variant?.sku || variant?.Sku || '',
            ProductName: variant?.productName || variant?.ProductName || '',
            Quantity: Number.isFinite(qty) ? qty : 0,
            Purpose: payload.purpose || payload.Purpose || 'RESERVATION',
            ExpiresAt: expires || new Date().toISOString(),
            IsActive: payload.isActive ?? payload.IsActive ?? true,
          };
        } catch (err) {
          console.warn('Failed to enrich inventory-reservations payload:', err);
        }
      }

      if (activeSubSection?.id === 'lots') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const variantsRes = await fetch(`${base}/api/product-variants`);
          let variant = null;
          if (variantsRes.ok) {
            const data = await variantsRes.json();
            const rows = data.rows || data || [];
            variant = rows.find((v) => {
              const idCandidate = v.productVariantId || v.ProductVariantId || v.id || v.Id;
              return idCandidate && String(idCandidate) === String(formData.productVariantId);
            }) || null;
          }

          payload = {
            ...payload,
            VariantSku: variant?.sku || variant?.Sku || '',
            ProductName: variant?.productName || variant?.ProductName || '',
            ManufactureDate: formData.manufacturedDate || formData.ManufactureDate || null,
            ExpirationDate: formData.expirationDate || formData.ExpirationDate || null,
            Notes: formData.notes ?? formData.Notes ?? null,
          };
          delete payload.manufacturedDate;
          delete payload.expirationDate;
        } catch (err) {
          console.warn('Failed to enrich lots payload:', err);
        }
      }

      if (activeSubSection?.id === 'store-locations') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const warehousesRes = await fetch(`${base}/api/warehouses`);
          let warehouses = [];
          if (warehousesRes.ok) {
            try {
              const data = await warehousesRes.json();
              warehouses = data.rows || data || [];
            } catch {
              warehouses = [];
            }
          }
          const warehouse = warehouses.find((w) => {
            const idCandidate = w.warehouseId || w.WarehouseId || w.id || w.Id;
            return idCandidate && String(idCandidate) === String(formData.warehouseId);
          });

          let addressId = formData.addressId;
          if (!addressId && formData.addressLine1) {
            try {
              const addrRes = await fetch(`${base}/api/customer-addresses`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                  customerId: null,
                  line1: formData.addressLine1 || '',
                  line2: formData.addressLine2 || '',
                  city: formData.city || '',
                  region: formData.region || '',
                  postalCode: formData.postalCode || '',
                  countryCode: formData.countryCode || '',
                  isBusiness: false,
                }),
              });
              if (addrRes.ok) {
                const addr = await addrRes.json();
                addressId = addr?.addressId || addr?.AddressId || null;
              }
            } catch (err) {
              console.warn('Failed to create customer address for store location:', err);
            }
          }

          payload = {
            ...payload,
            WarehouseCode: warehouse?.code || warehouse?.Code || '',
            WarehouseName: warehouse?.name || warehouse?.Name || '',
            AddressId: addressId || null,
            PhoneE164: formData.phoneE164 || payload.PhoneE164 || '',
            IsActive: payload.isActive ?? payload.IsActive ?? true,
          };
          // clean manual fields so they aren't sent
          delete payload.addressLine1;
          delete payload.addressLine2;
          delete payload.city;
          delete payload.region;
          delete payload.postalCode;
          delete payload.countryCode;
        } catch (err) {
          console.warn('Failed to enrich store-locations payload:', err);
        }
      }

      if (activeSubSection?.id === 'store-hours') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const storesRes = await fetch(`${base}/api/store-locations`);

          let stores = [];
          if (storesRes.ok) {
            try {
              const data = await storesRes.json();
              stores = data.rows || data || [];
            } catch {
              stores = [];
            }
          }

          const selectedStore = stores.find((s) => {
            const idCandidate = s.storeLocationId || s.StoreLocationId || s.id || s.Id;
            return idCandidate && String(idCandidate) === String(formData.storeLocationId);
          });

          const dayMap = {
            MONDAY: 1,
            TUESDAY: 2,
            WEDNESDAY: 3,
            THURSDAY: 4,
            FRIDAY: 5,
            SATURDAY: 6,
            SUNDAY: 7,
          };
          const dayValue = dayMap[(formData.dayOfWeek || formData.DayOfWeek || '').toUpperCase()] || null;

          payload = {
            ...payload,
            StoreCode: selectedStore?.code || selectedStore?.Code || '',
            StoreName: selectedStore?.name || selectedStore?.Name || '',
            DayOfWeek: dayValue,
            OpenTime: formData.openTime || formData.OpenTime || '00:00',
            CloseTime: formData.closeTime || formData.CloseTime || '00:00',
            IsActive: payload.isActive ?? payload.IsActive ?? true,
          };
        } catch (err) {
          console.warn('Failed to enrich store-hours payload:', err);
        }
      }

      if (activeSubSection?.id === 'customer-accounts') {
        try {
          const payloadFirstName = formData.firstName || formData.GivenName || '';
          const payloadLastName = formData.lastName || formData.FamilyName || '';
          payload = {
            ...payload,
            GivenName: payloadFirstName,
            FamilyName: payloadLastName,
            PreferredLanguage: formData.preferredLanguage || formData.PreferredLanguage || 'en',
            PreferredCurrency: formData.preferredCurrency || formData.PreferredCurrency || 'LKR',
            LoyaltyTier: formData.loyaltyTier || formData.LoyaltyTier || 'NONE',
            MarketingOptIn: formData.marketingOptIn ?? formData.MarketingOptIn ?? false,
            IsBusiness: formData.isBusiness ?? formData.IsBusiness ?? false,
            BusinessName: formData.businessName || formData.BusinessName || '',
            TaxRegistrationNumber: formData.taxRegistrationNumber || formData.TaxRegistrationNumber || '',
            PhoneNumber: formData.phoneNumber || formData.PhoneNumber || '',
            PhoneE164: formData.phoneNumber || formData.PhoneNumber || '',
            IsActive: payload.isActive ?? payload.IsActive ?? true,
          };
        } catch (err) {
          console.warn('Failed to enrich customer-accounts payload:', err);
        }
      }

      if (activeSubSection?.id === 'customer-addresses') {
        try {
          payload = {
            ...payload,
            CustomerId: formData.customerId || formData.CustomerId || null,
            AddressType: formData.addressType || formData.AddressType || 'BOTH',
            Line1: formData.addressLine1 || formData.AddressLine1 || '',
            Line2: formData.addressLine2 || formData.AddressLine2 || '',
            City: formData.city || formData.City || '',
            Region: formData.region || formData.Region || '',
            PostalCode: formData.postalCode || formData.PostalCode || '',
            CountryCode: formData.countryCode || formData.CountryCode || '',
            IsBusiness: formData.isBusiness ?? formData.IsBusiness ?? false,
            IsActive: payload.isActive ?? payload.IsActive ?? true,
          };
        } catch (err) {
          console.warn('Failed to enrich customer-addresses payload:', err);
        }
      }

      if (activeSubSection?.id === 'lot-stock-items') {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const [warehousesRes, lotsRes] = await Promise.all([
            fetch(`${base}/api/warehouses`),
            fetch(`${base}/api/lots`),
          ]);

          const parseRows = async (res) => {
            if (!res.ok) return [];
            try {
              const data = await res.json();
              return data.rows || data || [];
            } catch {
              return [];
            }
          };

          const [warehouses, lots] = await Promise.all([parseRows(warehousesRes), parseRows(lotsRes)]);
          const warehouse = warehouses.find((w) => {
            const idCandidate = w.warehouseId || w.WarehouseId || w.id || w.Id;
            return idCandidate && String(idCandidate) === String(formData.warehouseId);
          });
          const lot = lots.find((l) => {
            const idCandidate = l.lotId || l.LotId || l.id || l.Id;
            return idCandidate && String(idCandidate) === String(formData.lotId);
          });

          const onHand = Number(formData.onHandQuantity ?? formData.OnHandQuantity ?? 0);
          const reserved = Number(formData.reservedQuantity ?? formData.ReservedQuantity ?? 0);
          const productVariantId = lot?.productVariantId || lot?.ProductVariantId || payload.productVariantId || payload.ProductVariantId;

          payload = {
            ...payload,
            WarehouseName: warehouse?.name || warehouse?.Name || '',
            LotNumber: lot?.lotNumber || lot?.LotNumber || '',
            ProductVariantId: productVariantId || null,
            VariantSku: lot?.variantSku || lot?.VariantSku || '',
            ProductName: lot?.productName || lot?.ProductName || '',
            OnHandQuantity: Number.isFinite(onHand) ? onHand : 0,
            ReservedQuantity: Number.isFinite(reserved) ? reserved : 0,
            IsActive: payload.isActive ?? payload.IsActive ?? true,
          };
          delete payload.onHandQuantity;
          delete payload.reservedQuantity;
        } catch (err) {
          console.warn('Failed to enrich lot-stock-items payload:', err);
        }
      }

      // Generic duplicate checks for common unique fields to avoid server unique-index errors.
      // This checks a few common candidates (code, slug, email, sku) and also
      // checks composite duplicates for role-permissions (roleId+permissionId).
      try {
        const base = import.meta.env.VITE_API_BASE_URL || '';

        // Special-case: role-permissions duplicate pair
        if (activeSubSection?.id === 'role-permissions' && formData.roleId && formData.permissionId) {
          const rpRes = await fetch(`${base}/api/role-permissions`);
          if (rpRes.ok) {
            const rpData = await rpRes.json();
            const rpRows = rpData.rows || rpData || [];
            const exists = rpRows.some((r) =>
              String(r.roleId || r.RoleId).toLowerCase() === String(formData.roleId).toLowerCase() &&
              String(r.permissionId || r.PermissionId).toLowerCase() === String(formData.permissionId).toLowerCase()
            );
            if (exists) {
              setSubmitError('This role already has the selected permission.');
              setIsSubmitting(false);
              return;
            }
          }
        }

        // Generic single-field uniqueness candidates
        const UNIQUE_CANDIDATES = ['code', 'slug', 'email', 'sku'];
        const keysToCheck = Object.keys(formData).filter((k) => UNIQUE_CANDIDATES.includes(k));
        if (keysToCheck.length > 0) {
          const listRes = await fetch(`${base}${endpoint}`);
          if (listRes.ok) {
            const listData = await listRes.json();
            const rowsList = listData.rows || listData || [];
            for (const key of keysToCheck) {
              const val = formData[key];
              if (!val) continue;
              const found = rowsList.some((r) => {
                const candidate = r[key] ?? r[key.charAt(0).toUpperCase() + key.slice(1)];
                if (candidate === undefined || candidate === null) return false;
                return String(candidate).toLowerCase() === String(val).toLowerCase();
              });
              if (found) {
                setSubmitError(`${key} '${val}' already exists.`);
                setIsSubmitting(false);
                return;
              }
            }
          }
        }
      } catch (dupErr) {
        // If duplicate-check fails (network), we continue to attempt create and rely on server handling
        console.warn('Duplicate-check failed, proceeding to create:', dupErr);
      }

      if (isEditingEntry && entityId) {
        const primaryField = getPrimaryKeyField(activeSubSection?.id);
        if (primaryField) {
          payload[primaryField] = entityId;
        }
      }
      console.debug('[SectionSummary] submitting to', endpoint, 'payload:', payload);

      const base = import.meta.env.VITE_API_BASE_URL || '';
      const path = isEditingEntry
        ? buildEntityPath(editingRow, activeSubSection?.id)
        : endpoint;

      if (!path) {
        setSubmitError('Unable to determine endpoint for this action');
        setIsSubmitting(false);
        return;
      }

      const response = await fetch(`${base}${path}`, {
        method: isEditingEntry ? 'PUT' : 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(payload),
      });

  // If creating a product-variant and it succeeds, we may need to create a PriceListItem
  // when the form supplied a unitPrice. We'll read the created variant body below.
      if (!response.ok) {
        let errorBody;
        try {
          errorBody = await response.json();
        } catch {
          try {
            errorBody = await response.text();
          } catch {
            errorBody = '<no body>';
          }
        }
        console.error('[SectionSummary] create failed', { status: response.status, body: errorBody });
        // If server returned ModelState-like 'errors' object, pass it to AddModal to map to field-level errors
        if (errorBody && errorBody.errors && typeof errorBody.errors === 'object') {
          setSubmitError(errorBody.errors);
          throw new Error('Validation failed');
        }

        // Normalize server error body into a readable message
        let serverMessage = `Failed to create (${response.status})`;
        if (errorBody) {
          if (errorBody.message) serverMessage = errorBody.message;
          else if (typeof errorBody === 'string') serverMessage = errorBody;
          else {
            try { serverMessage = JSON.stringify(errorBody); } catch { /* ignore */ }
          }
        }
        throw new Error(serverMessage);
      }

      // Success - parse response body for downstream enrichment
      const createdBody = await response.json().catch(() => null);

      // If creating a product and category data was supplied, auto-create the placement record
      if (activeSubSection?.id === 'products' && (formData.categoryId || formData.rowNumber || formData.columnNumber || formData.displayOrder)) {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          let productId = createdBody?.productId || createdBody?.ProductId || createdBody?.id || createdBody?.Id || null;
          const productName = createdBody?.name || createdBody?.Name || formData.name || '';

          if (!productId) {
            try {
              const pRes = await fetch(`${base}/api/products`);
              if (pRes.ok) {
                const pData = await pRes.json();
                const pRows = pData.rows || pData || [];
                const slugToFind = formData.slug || formData.Slug || formData.slug?.toString();
                const found = pRows.find((r) => {
                  const candidate = r.slug || r.Slug || r.SLUG;
                  if (slugToFind && candidate) return String(candidate).toLowerCase() === String(slugToFind).toLowerCase();
                  const nameCandidate = r.name || r.Name || r.productName;
                  if (productName && nameCandidate) return String(nameCandidate).toLowerCase() === String(productName).toLowerCase();
                  return false;
                });
                productId = found?.productId || found?.ProductId || found?.id || found?.Id || null;
              }
            } catch (e) {
              console.warn('Failed to lookup product id after create:', e);
            }
          }

          if (!productId) {
            console.warn('Could not determine ProductId for created product; skipping placement creation. createdBody:', createdBody);
          } else if (formData.categoryId) {
            let category = null;
            try {
              const cRes = await fetch(`${base}/api/categories`);
              if (cRes.ok) {
                const cData = await cRes.json();
                const cRows = cData.rows || cData || [];
                const catIdToFind = formData.categoryId || formData.CategoryId || null;
                category = cRows.find((r) => {
                  const idCandidate = r.categoryId || r.CategoryId || r.id || r.Id;
                  return idCandidate && String(idCandidate) === String(catIdToFind);
                }) || null;
              }
            } catch (e) {
              console.warn('Failed to fetch categories for placement enrichment', e);
            }

            if (!category) {
              console.warn('Selected category not found; skipping placement create');
            } else {
              const payload = {
                ProductId: productId,
                ProductName: productName,
                CategoryId: category.categoryId || category.CategoryId || null,
                CategoryName: category.name || category.Name || '',
                DepartmentId: category.departmentId || category.DepartmentId || null,
                DepartmentName: category.departmentName || category.DepartmentName || '',
                IsPrimary: formData.isPrimary !== undefined ? !!formData.isPrimary : true,
                RowNumber: formData.rowNumber !== undefined ? Number(formData.rowNumber) : undefined,
                ColumnNumber: formData.columnNumber !== undefined ? Number(formData.columnNumber) : undefined,
                DisplayOrder: formData.displayOrder !== undefined ? Number(formData.displayOrder) : undefined,
                IsActive: true,
              };

              console.debug('Creating ProductCategoryPlacement with payload:', payload);

              try {
                const pcRes = await fetch(`${base}/api/product-category-placements`, {
                  method: 'POST',
                  headers: { 'Content-Type': 'application/json' },
                  body: JSON.stringify(payload),
                });

                if (!pcRes.ok) {
                  let txt = '<no body>';
                  try { txt = await pcRes.text(); } catch { /* ignore */ }
                  console.warn('Failed to create ProductCategoryPlacement:', pcRes.status, txt);
                }
              } catch (e) {
                console.warn('ProductCategoryPlacement POST error', e);
              }
            }
          }
        } catch (placementErr) {
          console.warn('ProductCategoryPlacement creation error:', placementErr);
        }
      }

      // Success - optionally create PriceListItem for variants
      if (activeSubSection?.id === 'product-variants' && (formData.unitPrice || formData.unitPrice === 0)) {
        try {
          const base = import.meta.env.VITE_API_BASE_URL || '';
          const chosenPriceListId = formData.priceListId || formData.PriceListId || null;
          let priceListId = chosenPriceListId;

          if (!priceListId) {
            const plRes = await fetch(`${base}/api/price-lists`);
            if (!plRes.ok) throw new Error('Failed to fetch price lists');
            const plData = await plRes.json();
            const plRows = plData.rows || plData || [];
            if (!Array.isArray(plRows) || plRows.length === 0) {
              setSubmitError('No Price List found. Create a Price List before setting variant prices.');
            } else {
              const defaultPl = plRows.find((p) => p.isDefault || p.IsDefault) || plRows[0];
              priceListId = defaultPl.priceListId || defaultPl.PriceListId || defaultPl.priceListId;
            }
          }

          if (priceListId) {
            // try to extract created variant id from response in various shapes
            let productVariantId = createdBody?.productVariantId || createdBody?.ProductVariantId || createdBody?.id || createdBody?.Id || null;

            // if not present, attempt to find by SKU using the listing endpoint as a fallback
            if (!productVariantId) {
              try {
                const pvRes = await fetch(`${base}/api/product-variants`);
                if (pvRes.ok) {
                  const pvData = await pvRes.json();
                  const pvRows = pvData.rows || pvData || [];
                  const skuToFind = formData.sku || formData.Sku || formData.sku?.toString();
                  const found = pvRows.find((r) => {
                    const candidate = r.sku || r.Sku || r.SKU || r.sku?.toString();
                    return candidate && skuToFind && String(candidate).toLowerCase() === String(skuToFind).toLowerCase();
                  });
                  productVariantId = found?.productVariantId || found?.ProductVariantId || found?.id || found?.Id || null;
                }
              } catch (e) {
                console.warn('Failed to lookup product-variant id after create:', e);
              }
            }

            if (!productVariantId) {
              console.warn('Could not determine ProductVariantId for created variant; skipping price item creation. createdBody:', createdBody);
              setSubmitError((prev) => prev || 'Variant created but unable to attach price (missing variant id).');
            } else {
              // fetch price list details and variant details to populate DTO fields required by the API
              let priceListDetails = null;
              try {
                const plRes = await fetch(`${base}/api/price-lists/${priceListId}`);
                if (plRes.ok) priceListDetails = await plRes.json();
              } catch (e) {
                console.warn('Failed to fetch price list details', e);
              }

              let variantDetails = null;
              try {
                // API doesn't expose a single-GET for product-variants; fetch list and find by id
                const pvRes = await fetch(`${base}/api/product-variants`);
                if (pvRes.ok) {
                  const pvData = await pvRes.json();
                  const pvRows = pvData.rows || pvData || [];
                  variantDetails = pvRows.find((r) => {
                    const idCandidate = r.productVariantId || r.ProductVariantId || r.id || r.Id;
                    return idCandidate && String(idCandidate) === String(productVariantId);
                  }) || null;
                }
              } catch (e) {
                console.warn('Failed to fetch product variant details', e);
              }

              const priceListName = priceListDetails?.name || priceListDetails?.Name || '';
              const currencyCode = priceListDetails?.currencyCode || priceListDetails?.CurrencyCode || '';
              const variantSku = variantDetails?.sku || variantDetails?.Sku || variantDetails?.SKU || createdBody?.sku || createdBody?.Sku || '';
              const productName = variantDetails?.productName || variantDetails?.ProductName || createdBody?.ProductName || createdBody?.productName || '';
              const pricePayload = {
                PriceListId: priceListId,
                ProductVariantId: productVariantId,
                UnitPrice: Number(formData.unitPrice) || 0,
                CompareAtPrice: formData.compareAtPrice ? Number(formData.compareAtPrice) : undefined,
                IsActive: true,
                // populate the additional DTO fields expected by the API
                PriceListName: priceListName,
                CurrencyCode: currencyCode,
                ProductName: productName,
                VariantSku: variantSku,
              };

              console.debug('Creating PriceListItem with payload:', pricePayload);

              const pliRes = await fetch(`${base}/api/price-list-items`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(pricePayload),
              });

              if (!pliRes.ok) {
                const txt = await pliRes.text().catch(() => '<no body>');
                console.warn('Failed to create PriceListItem:', pliRes.status, txt);
                // try to parse JSON error body for ModelState errors
                let errBody = null;
                try { errBody = await pliRes.json(); } catch (e) { console.debug('PriceListItem error body parse failed', e); }
                if (errBody && errBody.errors) {
                  setSubmitError(errBody.errors);
                } else {
                  setSubmitError('Variant created but failed to create price item. See console for details.');
                }
              }
            }
          }
        } catch (priceErr) {
          console.warn('PriceListItem creation error:', priceErr);
          setSubmitError((prev) => prev || 'Variant created but failed to create price item.');
        }
      }

      // Success - close modal and refresh data
      if (isEditingEntry) {
        setEditingRow(null);
        setIsEditMode(false);
      }
      setIsModalOpen(false);

      // Trigger data refresh if callback provided
      if (onDataChange) {
        onDataChange();
      }
    } catch (err) {
      console.error('Form submission failed:', err);
      setSubmitError(err.message || 'Failed to create. Please try again.');
      throw err; // Re-throw so AddModal can handle it
    } finally {
      setIsSubmitting(false);
    }
  }, [activeSubSection?.id, editingRow, onDataChange]);

  return (
    <section
      className="super-admin-section"
      data-section-id={activeSubSection?.id}
      data-section-title={tableTitle}
    >
      <div className="super-admin-section__header">
        <div>
          {activeSubSection && (
            <h2 className="super-admin-section__title">
              {tableTitle}
            </h2>
          )}
          {commentary && <p>{commentary}</p>}
        </div>
        <div className="super-admin-section__actions">
          {/* Gallery View Button - only for products and product-variants */}
          {isGallerySection && (
            <button
              type="button"
              className="super-admin-section__gallery-btn"
              onClick={() => setShowGalleryView(true)}
            >
              🖼️ Gallery View
            </button>
          )}
          {primaryCta && formConfig && (
            <button
              type="button"
              className="super-admin-section__cta"
              onClick={handlePrimaryCtaClick}
            >
              {primaryCta.label}
            </button>
          )}
        </div>
      </div>

      {/* Hide DataTable when Gallery View is shown */}
      {!(isGallerySection && showGalleryView) && (
        <DataTable
          rows={sortRowsWithInactiveAtEnd(rows)}
          rowActions={rowActions}
          columns={transformedColumns}
          onToggleActive={handleToggleActive}
          onRowClick={handleRowClick}
        />
      )}

      {/* Add Modal */}
      {formConfig && (
        <AddModal
          isOpen={isModalOpen}
          onClose={handleModalClose}
          onSubmit={handleModalSubmit}
          title={modalTitle}
          initialData={editingInitialData || undefined}
          isEditing={isEditMode}
          formConfig={formConfig}
          isSubmitting={isSubmitting}
          submitError={submitError}
          entityType={activeSubSection?.id}
        />
      )}

      {/* Product Gallery View - only for products and product-variants */}
      {isGallerySection && showGalleryView && (
        <ProductGalleryView 
          onClose={() => setShowGalleryView(false)} 
          sectionType={activeSubSection?.id}
        />
      )}
    </section>
  );
};

export default SectionSummary;
