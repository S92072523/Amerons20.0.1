// components/DataTable.jsx
import { useEffect, useState } from 'react';

const IS_ACTIVE_KEY = 'isactive';

const deriveRowKey = (row) =>
  row.userId ??
  row.UserId ??
  row.organizationId ??
  row.OrganizationId ??
  row.departmentId ??
  row.DepartmentId ??
  row.productId ??
  row.ProductId ??
  row.productAttributeDefinitionId ??
  row.ProductAttributeDefinitionId ??
  row.collectionId ??
  row.CollectionId ??
  row.roleId ??
  row.RoleId ??
  row.priceListId ??
  row.PriceListId ??
  row.productVariantId ??
  row.ProductVariantId ??
  row.promotionId ??
  row.PromotionId ??
  row.taxCategoryId ??
  row.TaxCategoryId ??
  row.warehouseId ??
  row.WarehouseId ??
  row.storeLocationId ??
  row.StoreLocationId ??
  row.lotId ??
  row.LotId ??
  row.customerId ??
  row.CustomerId ??
  row.addressId ??
  row.AddressId ??
  row.orderId ??
  row.OrderId ??
  row.shippingCarrierId ??
  row.ShippingCarrierId ??
  row.shippingRateQuoteId ??
  row.ShippingRateQuoteId ??
  row.shipmentId ??
  row.ShipmentId ??
  row.paymentTransactionId ??
  row.PaymentTransactionId ??
  row.giftCardId ??
  row.GiftCardId ??
  row.customerSegmentId ??
  row.CustomerSegmentId ??
  row.segmentMemberId ??
  row.SegmentMemberId ??
  row.permissionId ??
  row.PermissionId ??
  row.rolePermissionId ??
  row.RolePermissionId ??
  row.auditLogId ??
  row.AuditLogId ??
  row.documentLinkId ??
  row.DocumentLinkId ??
  row.categoryId ??
  row.CategoryId ??
  row.productTypeId ??
  row.ProductTypeId ??
  row.productBundleId ??
  row.ProductBundleId ??
  row.productMediaId ??
  row.ProductMediaId ??
  row.productSupplierId ??
  row.ProductSupplierId ??
  row.productAttributeValueId ??
  row.ProductAttributeValueId ??
  row.productTagId ??
  row.ProductTagId ??
  row.promotionScopeId ??
  row.PromotionScopeId ??
  row.collectionProductId ??
  row.CollectionProductId ??
  row.inventoryReservationId ??
  row.InventoryReservationId ??
  row.shippingChargeTypeId ??
  row.ShippingChargeTypeId ??
  row.shippingRateQuoteChargeId ??
  row.ShippingRateQuoteChargeId ??
  row.deliveryWindowId ??
  row.DeliveryWindowId ??
  row.shipmentChargeId ??
  row.ShipmentChargeId ??
  row.shipmentExportDocumentId ??
  row.ShipmentExportDocumentId ??
  row.shipmentItemId ??
  row.ShipmentItemId ??
  row.shipmentItemLotId ??
  row.ShipmentItemLotId ??
  row.errorEventId ??
  row.ErrorEventId ??
  row.performanceEventId ??
  row.PerformanceEventId ??
  row.outboxEventId ??
  row.OutboxEventId ??
  row.productRecallId ??
  row.ProductRecallId ??
  row.dailyKpiSnapshotId ??
  row.DailyKpiSnapshotId ??
  row.sessionId ??
  row.SessionId ??
  row.searchEventId ??
  row.SearchEventId ??
  row.visitEventId ??
  row.VisitEventId ??
  row.recommendationEventId ??
  row.RecommendationEventId ??
  row.experimentId ??
  row.ExperimentId ??
  row.experimentVariantId ??
  row.ExperimentVariantId ??
  row.returnRequestId ??
  row.ReturnRequestId ??
  row.returnRequestItemId ??
  row.ReturnRequestItemId ??
  row.warrantyId ??
  row.WarrantyId ??
  row.id ??
  `${row.displayName ?? row.DisplayName}-${row.organizationType ?? row.OrganizationType}`;

const normalizeBoolean = (value) => {
  if (typeof value === 'boolean') return value;
  if (typeof value === 'number') return value !== 0;
  if (typeof value === 'string') {
    const normalized = value.trim().toLowerCase();
    if (['true', '1', 'active', 'enabled', 'yes', 'y'].includes(normalized)) return true;
    if (['false', '0', 'inactive', 'disabled', 'no', 'n'].includes(normalized)) return false;
  }
  return Boolean(value);
};

const getInitialIsActive = (row) => {
  const raw =
    row.isActive ??
    row.IsActive ??
    row.active ??
    row.Active ??
    row.is_active ??
    row.Is_active ??
    row.Is_Active;
  if (raw === undefined || raw === null) return true;
  return normalizeBoolean(raw);
};

const isIsActiveColumn = (key = '') => key.toLowerCase() === IS_ACTIVE_KEY;

// Known boolean flag columns we want to render as visible checkboxes
const BOOLEAN_FLAG_KEYS = [
  'isHazardousMaterial',
  'isPerishable',
  'isTemperatureControlled',
  'isFragile',
  // Non-prefixed boolean present on some entities
  'madeToOrder',
];

const isBooleanFlagColumn = (key = '') => {
  if (!key) return false;
  if (BOOLEAN_FLAG_KEYS.includes(key)) return true;
  // Heuristic: columns that start with 'is' followed by an uppercase letter
  return /^is[A-Z]/.test(key);
};

const DataTable = ({ rows = [], rowActions = [], columns = [], onToggleActive, onRowClick }) => {
  // Build stable, unique keys for rows for this render pass.
  // Some backends may return duplicate or missing id fields; this ensures
  // React keys are unique by appending a numeric suffix when collisions occur.
  const buildUniqueRowKeys = (rowsArray = []) => {
    const counts = Object.create(null);
    return rowsArray.map((r, i) => {
      let base = deriveRowKey(r);
      if (base === undefined || base === null) base = r?.id ?? r?.ID ?? `${i}`;
      let key = String(base);
      if (counts[key] === undefined) {
        counts[key] = 0;
      } else {
        counts[key] += 1;
        key = `${base}-${counts[key]}`;
      }
      return key;
    });
  };

  const uniqueRowKeys = buildUniqueRowKeys(rows);
  const normalizedColumns = Array.isArray(columns) ? columns : [];
  const handleRowClick = (row) => {
    if (!onRowClick) return;
    onRowClick(row);
  };
  const hasCustomColumns = normalizedColumns.length > 0;
  const hasIsActiveColumn =
    hasCustomColumns && normalizedColumns.some((col) => isIsActiveColumn(col.key ?? ''));
  const [rowActiveState, setRowActiveState] = useState({});

  useEffect(() => {
    // Reset per-row active overrides when rows or columns change.
    // Schedule the reset asynchronously to avoid calling setState
    // synchronously inside the effect body, which can trigger
    // cascading renders and a React warning.
    const t = setTimeout(() => {
      setRowActiveState({});
    }, 0);
    return () => clearTimeout(t);
  }, [rows, columns]);

  const resolveRowIsActive = (row, rowKey) => {
    if (!hasIsActiveColumn) return true;
    if (rowActiveState[rowKey] !== undefined) {
      return rowActiveState[rowKey];
    }
    return getInitialIsActive(row);
  };

  const handleToggleRowActive = async (rowKey, row, nextValue) => {
    // Optimistic UI update
    setRowActiveState((prev) => ({
      ...prev,
      [rowKey]: nextValue,
    }));

    if (onToggleActive) {
      try {
        const success = await onToggleActive(row, nextValue);
        if (!success) {
          setRowActiveState((prev) => ({
            ...prev,
            [rowKey]: !nextValue,
          }));
        }
      } catch (error) {
        console.error('Failed to toggle active state:', error);
        setRowActiveState((prev) => ({
          ...prev,
          [rowKey]: !nextValue,
        }));
      }
    }

    console.log('Row active state changed', {
      rowId: rowKey,
      isActive: nextValue,
      row,
    });
  };

  const renderActiveToggle = (rowKey, row, isActive) => (
    <label
      className={`super-admin-toggle ${isActive ? 'is-active' : 'is-inactive'}`}
      aria-label={`Toggle active status for ${row.name ?? row.id ?? rowKey}`}
      onClick={(e) => { e.stopPropagation(); }}
    >
      <input
        type="checkbox"
        className="super-admin-toggle__checkbox"
        checked={isActive}
        onClick={(e) => { e.stopPropagation(); }}
        onChange={(e) => { e.stopPropagation(); handleToggleRowActive(rowKey, row, !isActive); }}
      />
      <span className="super-admin-toggle__track" onClick={(e) => { e.stopPropagation(); }}>
        <span className="super-admin-toggle__thumb" />
      </span>
      <span className="super-admin-toggle__text" onClick={(e) => { e.stopPropagation(); }}>{isActive ? 'Active' : 'Inactive'}</span>
    </label>
  );

  if (!hasCustomColumns) {
    const hasActions = rowActions.length > 0;
    const gridTemplateColumns = hasActions
      ? '2fr 1fr 1.5fr 1fr auto'
      : '2fr 1fr 1.5fr 1fr';

    return (
      <div className="super-admin-table">
        <div
          className="super-admin-table__row super-admin-table__head"
          style={{ gridTemplateColumns }}
        >
          <span>Entity</span>
          <span>Status</span>
          <span>Owner</span>
          <span>Signal</span>
          {hasActions && <span>Actions</span>}
        </div>

        {rows.map((row, _idx) => (
          <div
            className="super-admin-table__row"
            style={{ gridTemplateColumns }}
            key={uniqueRowKeys[_idx]}
            onClick={() => handleRowClick(row)}
            role={onRowClick ? 'button' : undefined}
            tabIndex={onRowClick ? 0 : -1}
            onKeyDown={(event) => {
              if (!onRowClick) return;
              if (event.key === 'Enter' || event.key === ' ') {
                event.preventDefault();
                handleRowClick(row);
              }
            }}
          >
            <div>
              <p className="super-admin-table__title">{row.name}</p>
              <small>{row.id}</small>
            </div>

            <span className="super-admin-table__status">{row.status}</span>
            <span>{row.owner}</span>

            {/* Signal column */}
            <span className="super-admin-table__signal">
              <span className="super-admin-table__signal-label">
                {row.risk ?? row.stock}
              </span>
            </span>
            {hasActions && (
              <span className="super-admin-table__actions super-admin-table__actions--stacked">
                {rowActions.map((action) => {
                  const toneClass =
                    action.tone === 'primary'
                      ? ' super-admin-table__action-btn--primary'
                      : action.tone === 'danger'
                      ? ' super-admin-table__action-btn--danger'
                      : '';

                  const handleClick =
                    action.onClick ??
                    ((clickedRow) => {
                      console.log('Row action clicked', {
                        actionId: action.id,
                        row: clickedRow,
                      });
                    });

                  return (
                    <button
                      key={action.id}
                      type="button"
                      className={`super-admin-table__action-btn${toneClass}`}
                      onClick={(event) => {
                        event.stopPropagation();
                        handleClick(row);
                      }}
                    >
                      {action.label}
                    </button>
                  );
                })}
              </span>
            )}
          </div>
        ))}
      </div>
    );
  }

  const getValue = (row, key = '') => {
    if (!key) return '';
    if (row[key] !== undefined && row[key] !== null) return row[key];
    const altKey = key.charAt(0).toUpperCase() + key.slice(1);
    return row[altKey] ?? '';
  };

  const columnCount = normalizedColumns.length + (rowActions.length > 0 ? 1 : 0);

  return (
    <div className="super-admin-table super-admin-table--scroll">
      <div
        className="super-admin-table__row super-admin-table__head super-admin-table__row--dynamic"
        style={{
          '--col-count': columnCount,
        }}
      >
        {normalizedColumns.map((col) => (
          <span key={col.key ?? col.label}>{col.label}</span>
        ))}
        {rowActions.length > 0 && <span>Actions</span>}
      </div>

      {rows.map((row, _idx) => {
        const rowKey = uniqueRowKeys[_idx];
        const rowIsActive = resolveRowIsActive(row, rowKey);
        const rowClassName = `super-admin-table__row super-admin-table__row--dynamic${
          hasIsActiveColumn && !rowIsActive ? ' super-admin-table__row--inactive' : ''
        }`;
        return (
          <div
            className={rowClassName}
            style={{
              '--col-count': columnCount,
            }}
            key={rowKey}
            onClick={() => handleRowClick(row)}
            role={onRowClick ? 'button' : undefined}
            tabIndex={onRowClick ? 0 : -1}
            onKeyDown={(event) => {
              if (!onRowClick) return;
              if (event.key === 'Enter' || event.key === ' ') {
                event.preventDefault();
                handleRowClick(row);
              }
            }}
          >
            {normalizedColumns.map((col) => {
              const colKey = col.key ?? col.label;
              const renderToggle = isIsActiveColumn(col.key ?? '');
              const rawVal = getValue(row, col.key);
              const isBool = isBooleanFlagColumn(col.key ?? '');

              return (
                <span key={colKey}>
                      {renderToggle ? (
                        renderActiveToggle(rowKey, row, rowIsActive)
                      ) : isBool ? (
                        // Render boolean flags as disabled checkboxes so they are visible
                        // Center the checkbox within the cell using a flex wrapper
                        <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'center', height: '100%' }}>
                          <input
                            type="checkbox"
                            disabled
                            aria-label={col.label || col.key}
                            checked={normalizeBoolean(rawVal)}
                            onChange={() => {}}
                          />
                        </div>
                      ) : (
                        // Special-case: pretty/truncate JSON stored in optionJson so the table remains readable
                        (col.key === 'optionJson' || col.key === 'optionjson') ? (
                          (() => {
                            try {
                              const raw = getValue(row, col.key);
                              if (!raw && raw !== 0) return '';
                              // If it's already an object (in case API parsed it), stringify
                              const parsed = typeof raw === 'string' ? raw : JSON.stringify(raw);
                              const pretty = parsed.length > 160 ? parsed.slice(0, 157) + '…' : parsed;
                              return <code style={{ whiteSpace: 'pre-wrap', display: 'block', maxWidth: 420 }}>{pretty}</code>;
                            } catch {
                              return getValue(row, col.key);
                            }
                          })()
                        ) : (
                          getValue(row, col.key)
                        )
                      )}
                </span>
              );
            })}

            {rowActions.length > 0 && (
              <span className="super-admin-table__actions super-admin-table__actions--stacked">
                {rowActions.map((action) => {
                  const toneClass =
                    action.tone === 'primary'
                      ? ' super-admin-table__action-btn--primary'
                      : action.tone === 'danger'
                      ? ' super-admin-table__action-btn--danger'
                      : '';

                  const handleClick =
                    action.onClick ??
                    ((clickedRow) => {
                      console.log('Row action clicked', {
                        actionId: action.id,
                        row: clickedRow,
                      });
                    });

                  return (
                    <button
                      key={action.id}
                      type="button"
                      className={`super-admin-table__action-btn${toneClass}`}
                      onClick={(event) => { event.stopPropagation(); handleClick(row); }}
                    >
                      {action.label}
                    </button>
                  );
                })}
              </span>
            )}
          </div>
        );
      })}
    </div>
  );
};

export default DataTable;
