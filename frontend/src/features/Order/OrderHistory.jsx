import React, { useMemo } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import './order-history.css';

const ensureNumber = (value) => {
  const parsed = Number(value);
  return Number.isFinite(parsed) ? parsed : 0;
};

const formatCurrency = (value, currencyCode = 'USD') => {
  if (value === null || value === undefined) return '—';
  const numericValue = Number(value);
  if (!Number.isFinite(numericValue)) return '—';

  try {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: currencyCode || 'USD',
      minimumFractionDigits: 2,
      maximumFractionDigits: 2,
    }).format(numericValue);
  } catch (err) {
    return `$${numericValue.toFixed(2)}`;
  }
};

const formatDate = (value) => {
  if (!value) return '—';
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return value;

  return new Intl.DateTimeFormat('en-US', {
    dateStyle: 'medium',
    timeStyle: 'short',
  }).format(date);
};

const computeOrderTotal = (order) => {
  const explicitTotal = Number(order?.totalAmount);
  if (Number.isFinite(explicitTotal) && explicitTotal > 0) return explicitTotal;

  const subtotal = ensureNumber(order?.subtotalAmount);
  const shipping = ensureNumber(order?.shippingAmount);
  const tax = ensureNumber(order?.taxAmount);
  const discount = ensureNumber(order?.discountAmount);
  return subtotal + shipping + tax - discount;
};

const OrderHistory = () => {
  const { state } = useLocation();
  const navigate = useNavigate();
  const orders = Array.isArray(state?.orders) ? state.orders : [];
  const email = state?.email;
  const zip = state?.zip;

  const totals = useMemo(() => {
    if (!orders.length) return null;
    const currencyCode = orders.find((o) => o.currencyCode)?.currencyCode || 'USD';

    const subtotal = orders.reduce((sum, order) => sum + ensureNumber(order.subtotalAmount), 0);
    const shipping = orders.reduce((sum, order) => sum + ensureNumber(order.shippingAmount), 0);
    const tax = orders.reduce((sum, order) => sum + ensureNumber(order.taxAmount), 0);
    const discount = orders.reduce((sum, order) => sum + ensureNumber(order.discountAmount), 0);
    const grand = orders.reduce((sum, order) => sum + ensureNumber(computeOrderTotal(order)), 0);

    return { subtotal, shipping, tax, discount, grand, currencyCode };
  }, [orders]);

  const handleNewLookup = () => navigate('/orders');
  const missingContext = state?.orders === undefined;
  const noResults = !missingContext && orders.length === 0;

  return (
    <div className="cart-page order-history-page">
      <div className="cart-container">
        <div className="order-history-header">
          <div>
            <p className="order-history-eyebrow">Order lookup for</p>
            <h1 className="cart-title">{email || 'Your Orders'}</h1>
            {zip && <p className="order-history-sub">Delivery ZIP: {zip}</p>}
          </div>
          <button className="order-history-back" onClick={handleNewLookup}>
            New lookup
          </button>
        </div>

        {missingContext && (
          <div className="order-history-empty">
            <h3>Start with your email & ZIP code</h3>
            <p>Your lookup session expired. Please submit your email address and delivery ZIP code again to see your orders.</p>
            <button className="lookup-submit" onClick={handleNewLookup}>
              Go to Order Lookup
            </button>
          </div>
        )}

        {!missingContext && noResults && (
          <div className="order-history-empty">
            <h3>No orders found</h3>
            <p>We couldn't find any orders that match {email} and ZIP code {zip}. Check for typos or try a different ZIP.</p>
            <button className="lookup-submit" onClick={handleNewLookup}>
              Try another search
            </button>
          </div>
        )}

        {!missingContext && !noResults && (
          <>
            <div className="cart-table-head order-table-head">
              <span>Order</span>
              <span>Subtotal</span>
              <span>Shipping &amp; Tax</span>
              <span>Total</span>
            </div>

            {orders.map((order, index) => {
              const key = order.orderId || order.orderNumber || index;
              const currencyCode = order.currencyCode || 'USD';
              const subtotal = ensureNumber(order.subtotalAmount);
              const shipping = ensureNumber(order.shippingAmount);
              const tax = ensureNumber(order.taxAmount);
              const discount = ensureNumber(order.discountAmount);
              const shippingAndTax = shipping + tax;
              const total = computeOrderTotal(order);
              const status = order.latestStatus || order.status;
              const statusLabel = status || 'Processing';
              const customerEmail = order.customerEmail || email || '—';
              const channel = order.channel || 'Online';
              const fulfillment = order.fulfillmentType || 'Standard';
              const orderIdLabel = order.orderId || '—';

              return (
                <React.Fragment key={key}>
                  <article className="cart-item order-row">
                    <div className="cart-product">
                      <div className="order-status-chip">{statusLabel}</div>
                      <div className="cart-product-info">
                        <h3>Order #{order.orderNumber || key}</h3>
                        <p className="cart-meta">Placed: {formatDate(order.placedAt)}</p>
                        <p className="cart-meta">Updated: {formatDate(order.updatedAt)}</p>
                        {order.customerName && <p className="cart-meta">Customer: {order.customerName}</p>}
                        <p className="cart-meta">Channel: {channel}</p>
                        <p className="cart-meta">Fulfillment: {fulfillment}</p>
                        <p className="cart-meta">Order ID: {orderIdLabel}</p>
                        <p className="cart-stock">{customerEmail}</p>
                        <div className="cart-links order-links">
                          <button type="button" className="text-link" onClick={handleNewLookup}>
                            View another order
                          </button>
                          <a href="/contact">Need help?</a>
                        </div>
                      </div>
                    </div>

                    <div className="cart-price">{formatCurrency(subtotal, currencyCode)}</div>

                    <div className="cart-qty order-qty">
                      <span>{formatCurrency(shippingAndTax, currencyCode)}</span>
                      <small>Shipping &amp; Tax</small>
                    </div>

                    <div className="cart-total">{formatCurrency(total, currencyCode)}</div>
                  </article>

                </React.Fragment>
              );
            })}

            {totals && (
              <div className="order-summary-panel">
                <div>
                  <p>Total orders</p>
                  <strong>{orders.length}</strong>
                </div>
                <div>
                  <p>Subtotal</p>
                  <strong>{formatCurrency(totals.subtotal, totals.currencyCode)}</strong>
                </div>
                <div>
                  <p>Shipping &amp; Tax</p>
                  <strong>{formatCurrency(totals.shipping + totals.tax, totals.currencyCode)}</strong>
                </div>
                <div>
                  <p>Discounts</p>
                  <strong>{totals.discount ? `−${formatCurrency(totals.discount, totals.currencyCode)}` : '—'}</strong>
                </div>
                <div>
                  <p>Grand total</p>
                  <strong>{formatCurrency(totals.grand, totals.currencyCode)}</strong>
                </div>
              </div>
            )}
          </>
        )}
      </div>
    </div>
  );
};

export default OrderHistory;
