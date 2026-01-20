import { useEffect, useMemo, useRef, useState } from "react";
import "./CartPage.css";

import sheetImg from "../../images/shopping2.jpg";
import warrantyImg from "../../images/popup2.jpg";
import viewed1 from "../../images/product6.jpg";
import viewed2 from "../../images/product12.jpg";
import viewed3 from "../../images/product3.jpg";
import { API_BASE, resolveImageUrl } from "../../utils/api";
import { getGuestCart, removeFromCart, updateCartItemQuantity } from "../../services/cartService";
import { isAuthenticated, getUser, getAuthToken } from "../../utils/auth";

const recentlyViewed = [
  {
    id: 1,
    image: viewed1,
    title: "Jagger Dining Arm Chair",
    price: "From $364.00 $520.00",
    options: 10,
  },
  {
    id: 2,
    image: viewed2,
    title: "Kirsten Dining Chair",
    price: "$680.00",
    options: 5,
  },
  {
    id: 3,
    image: viewed3,
    title: "Saint Germain Stone Dining Table with Launette Base",
    price: "From $5,300.00",
    options: 24,
  },
];

const CartPage = () => {
  const [cartData, setCartData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const cartItems = cartData?.items ?? [];

  const getDisplayName = (item) => item?.productName || item?.sku || "Cart item";

  const currencyFormatter = useMemo(() => {
    const code = cartData?.currencyCode || "USD";
    try {
      return new Intl.NumberFormat("en-US", {
        style: "currency",
        currency: code,
        minimumFractionDigits: 2,
      });
    } catch (err) {
      console.warn("Falling back to USD formatter", err);
      return new Intl.NumberFormat("en-US", {
        style: "currency",
        currency: "USD",
        minimumFractionDigits: 2,
      });
    }
  }, [cartData?.currencyCode]);

  const formatCurrency = (value) => currencyFormatter.format(value ?? 0);

  const subtotal = useMemo(
    () => cartItems.reduce((sum, item) => sum + (item.lineTotal ?? item.unitPrice * item.quantity), 0),
    [cartItems]
  );

  const warrantyPrice = cartItems.length > 0 ? 99 : 0;
  const total = subtotal + warrantyPrice;

  const [confirmOpen, setConfirmOpen] = useState(false);
  const [removeTarget, setRemoveTarget] = useState(null);
  const [removing, setRemoving] = useState(false);

  const [toastOpen, setToastOpen] = useState(false);
  const [toastMessage, setToastMessage] = useState("");
  const toastTimerRef = useRef(null);

  // Clean up toast timer on unmount
  useEffect(() => {
    return () => {
      if (toastTimerRef.current) {
        clearTimeout(toastTimerRef.current);
        toastTimerRef.current = null;
      }
    };
  }, []);

  const showToast = (msg, timeout = 2500) => {
    if (toastTimerRef.current) {
      clearTimeout(toastTimerRef.current);
    }
    setToastMessage(msg);
    setToastOpen(true);
    toastTimerRef.current = setTimeout(() => {
      setToastOpen(false);
      toastTimerRef.current = null;
    }, timeout);
  };

  // Open confirmation for removal
  const handleRemove = (item) => {
    setRemoveTarget(item);
    setConfirmOpen(true);
  };

  const confirmRemove = async () => {
    if (!removeTarget) return;
    setRemoving(true);
    try {
      let result;
      if (removeTarget.cartId && removeTarget.cartId !== 'guest' && removeTarget.lineNumber != null) {
        result = await removeFromCart({ cartId: removeTarget.cartId, lineNumber: removeTarget.lineNumber });
      } else {
        // For guest cart: pass productId, size, and finish (colorName is stored as finish in localStorage)
        result = await removeFromCart({
          productId: removeTarget.productId || removeTarget.productVariantId || removeTarget.sku,
          size: removeTarget.size,
          finish: removeTarget.colorName || removeTarget.finish,
        });
      }

      // Update UI immediately when we get the updated cart back
      if (result && result.items) {
        setCartData(result);
        showToast('Item removed from cart');
      } else if (Array.isArray(result) || (result && result.items === undefined && result.length !== undefined)) {
        // Guest fallback - older shape
        const items = Array.isArray(result) ? result : (result.items || []);
        setCartData({ cartId: 'guest', currencyCode: cartData?.currencyCode || 'USD', items });
        showToast('Item removed from cart');
      } else if (result === true) {
        // If server returned true but no cart, fall back to dispatching event to refresh
        try { window.dispatchEvent(new CustomEvent('cartUpdated')); } catch (e) {}
        showToast('Item removed from cart');
      }

      setConfirmOpen(false);
      setRemoveTarget(null);
    } catch (err) {
      console.error('Failed to remove item from cart', err);
      setError('Failed to remove item from cart');
    } finally {
      setRemoving(false);
    }
  };

  const cancelRemove = () => {
    setConfirmOpen(false);
    setRemoveTarget(null);
  };

  // Quantity update handlers
  const handleQuantityChange = async (item, delta) => {
    const newQuantity = Math.max(1, (item.quantity || 1) + delta);
    if (newQuantity === item.quantity) return;

    try {
      const result = await updateCartItemQuantity({
        cartId: item.cartId,
        lineNumber: item.lineNumber,
        productId: item.productId,
        productVariantId: item.productVariantId,
        size: item.size,
        finish: item.colorName || item.finish,
        quantity: newQuantity,
        unitPrice: item.unitPrice,
      });

      if (result && result.items) {
        setCartData(result);
      }
    } catch (err) {
      console.error('Failed to update quantity', err);
      setError('Failed to update quantity');
    }
  };

  const handleDecrease = (item) => handleQuantityChange(item, -1);
  const handleIncrease = (item) => handleQuantityChange(item, 1);

  useEffect(() => {
    const controller = new AbortController();

    const fetchCart = async () => {
      setLoading(true);
      
      try {
        // Check if user is authenticated
        if (isAuthenticated()) {
          const user = getUser();
          const token = getAuthToken();
          
          if (user?.customerId) {
            // Try to get user's cart from backend
            const normalizedBase = (API_BASE ?? "").replace(/\/$/, "");
            
            // First get the cart ID for this customer
            const cartResponse = await fetch(
              `${normalizedBase}/api/carts/customer/${user.customerId}`,
              {
                signal: controller.signal,
                headers: token ? { 'Authorization': `Bearer ${token}` } : {},
              }
            );
            
            if (cartResponse.ok) {
              const cart = await cartResponse.json();
              if (cart?.cartId) {
                // Now get cart view with items
                const viewResponse = await fetch(
                  `${normalizedBase}/api/cart-view?cartId=${cart.cartId}`,
                  { signal: controller.signal }
                );
                
                if (viewResponse.ok) {
                  const payload = await viewResponse.json();
                  setCartData(payload);
                  setError(null);
                  setLoading(false);
                  return;
                }
              }
            }
          }
        }
        
        // Fall back to guest cart from localStorage
        const guestItems = getGuestCart();
        if (guestItems.length > 0) {
          // Transform guest cart items to match expected format
          const transformedItems = guestItems.map((item, index) => {
            // Parse configuration if stored
            let config = {};
            try {
              if (item.configurationJson) {
                config = JSON.parse(item.configurationJson);
              }
            } catch (e) {
              // ignore parse errors
            }
            
            return {
              cartId: 'guest',
              lineNumber: index + 1,
              productId: item.productId,
              productVariantId: item.productVariantId || item.productId,
              productName: item.name || config.name || 'Product',
              sku: item.sku || config.sku || item.productId,
              quantity: item.quantity || 1,
              unitPrice: parseFloat(item.price) || 0,
              lineTotal: (parseFloat(item.price) || 0) * (item.quantity || 1),
              imageUrl: item.imageUrl || config.imageUrl,
              colorName: item.finish || config.finish,
              size: item.size || config.size,
              statusLabel: 'In Stock',
            };
          });
          
          setCartData({
            cartId: 'guest',
            currencyCode: 'USD',
            items: transformedItems,
          });
          setError(null);
        } else {
          // Empty cart
          setCartData({
            cartId: null,
            currencyCode: 'USD',
            items: [],
          });
          setError(null);
        }
      } catch (err) {
        if (err.name === "AbortError") return;
        console.error('Cart fetch error:', err);
        
        // On error, still try to show guest cart
        const guestItems = getGuestCart();
        if (guestItems.length > 0) {
          const transformedItems = guestItems.map((item, index) => ({
            cartId: 'guest',
            lineNumber: index + 1,
            productName: item.name || 'Product',
            sku: item.sku || item.productId,
            quantity: item.quantity || 1,
            unitPrice: parseFloat(item.price) || 0,
            lineTotal: (parseFloat(item.price) || 0) * (item.quantity || 1),
            imageUrl: item.imageUrl,
            colorName: item.finish,
            size: item.size,
            statusLabel: 'In Stock',
          }));
          
          setCartData({
            cartId: 'guest',
            currencyCode: 'USD',
            items: transformedItems,
          });
          setError(null);
        } else {
          setError(null); // Don't show error, just show empty cart
          setCartData({ cartId: null, currencyCode: 'USD', items: [] });
        }
      } finally {
        setLoading(false);
      }
    };

    fetchCart();
    
    // Listen for cart updates
    const handleCartUpdate = () => fetchCart();
    window.addEventListener('cartUpdated', handleCartUpdate);
    
    return () => {
      controller.abort();
      window.removeEventListener('cartUpdated', handleCartUpdate);
    };
  }, []);

  return (
    <div className="cart-page">
      <div className="cart-container">
        <h1 className="cart-title">Shopping Bag</h1>

        <div className="cart-table-head">
          <span>Product</span>
          <span>Price</span>
          <span>Quantity</span>
          <span>Total</span>
        </div>

        {loading && <div className="cart-loading">Loading your bag…</div>}
        {error && !loading && <div className="cart-error">{error}</div>}
        {!loading && !error && cartItems.length === 0 && (
          <div className="cart-empty-message">Your shopping bag is empty.</div>
        )}

        {cartItems.map((item) => {
          const key = `${item.cartId}-${item.lineNumber}`;
          const imageSrc = item.imageUrl ? resolveImageUrl(item.imageUrl) : sheetImg;
          const displayName = getDisplayName(item);
          const hasComparePrice = item.compareAt && item.compareAt > item.unitPrice;
          return (
            <div className="cart-item" key={key}>
              <div className="cart-product">
                <img src={imageSrc} alt={displayName} className="cart-product-image" />
                <div className="cart-product-info">
                  <h3>{displayName}</h3>
                  <p className="cart-meta">Sku: {item.sku}</p>
                  {item.colorName && <p className="cart-meta">Color: {item.colorName}</p>}
                  {item.size && <p className="cart-meta">Size: {item.size}</p>}
                  <p className="cart-stock">{item.statusLabel || 'In Stock'}</p>
                </div>
              </div>
              <div className="cart-price">
                <span className="sale-price">{formatCurrency(item.unitPrice)}</span>
                {hasComparePrice && (
                  <span className="regular-price">
                    <span className="regular-price-label">REG: </span>
                    {formatCurrency(item.compareAt)}
                  </span>
                )}
              </div>

              <div className="cart-qty-wrapper">
                <div className="cart-qty">
                  <button
                    aria-label={`Decrease quantity for ${displayName}`}
                    onClick={() => handleDecrease(item)}
                    disabled={item.quantity <= 1}
                  >
                    −
                  </button>
                  <span>{item.quantity}</span>
                  <button
                    aria-label={`Increase quantity for ${displayName}`}
                    onClick={() => handleIncrease(item)}
                  >
                    +
                  </button>
                </div>
                <div className="cart-links">
                  <a href="#">Save for later</a>
                  <a href="#" onClick={(e) => { e.preventDefault(); handleRemove(item); }}>Remove</a>
                </div>
              </div>

              <div className="cart-total">{formatCurrency(item.lineTotal ?? item.unitPrice * item.quantity)}</div>
            </div>
          );
        })}

        <hr className="cart-divider" />

        <div className="cart-warranty">
          <div className="cart-warranty-left">
            <div className="warranty-card">
              <img src={warrantyImg} alt="Worry-Free Protection" />
              <div className="warranty-overlay">
                <span className="brand-name">ARHAUS</span>
                <span className="worry-free">WORRY-FREE</span>
                <span className="indoor-label">INDOOR</span>
              </div>
            </div>
            <div className="warranty-text">
              <p>
                Protect your furniture for many years to come. Protection plans will be
                e-mailed after furniture delivery is complete. <a href="#">Learn More</a>
              </p>
              <div className="warranty-products">
                <p><strong>Products covered in this purchase:</strong></p>
                <ul>
                  {cartItems.map((item) => (
                    <li key={`${item.cartId}-${item.lineNumber}-warranty`}>{getDisplayName(item)}</li>
                  ))}
                </ul>
              </div>
            </div>
          </div>

          <div className="cart-warranty-right">
            <label className="warranty-checkbox">
              <input type="checkbox" />
              <span className="checkbox-box"></span>
              <span>Add Worry Free Protection</span>
            </label>
            <div className="warranty-price">{formatCurrency(warrantyPrice)}</div>
          </div>
        </div>

        <div className="cart-summary-section">
          <div className="cart-credit-card">
            <h3>Archagre Credit Card</h3>
            <p>special financing available*</p>
            <div className="card-links">
              <a href="#">Apply Now</a>
              <a href="#">Learn More</a>
              <a href="#">View Account</a>
            </div>
          </div>

          <div className="cart-summary">
            <div className="summary-row">
              <span>Total</span>
              <span>{formatCurrency(total)}</span>
            </div>
            <button className="checkout-btn">Secure Checkout</button>
            <p className="summary-note">
              Promo codes, shipping, and taxes are calculated at checkout. By proceeding to checkout,
              you are accepting all <a href="#">Terms &amp; Conditions</a> of purchase.
            </p>
            <p className="summary-warning">California Prop 65 Warning</p>
          </div>
        </div>

        <div className="recent-section">
          <h2>Recently Viewed</h2>
          <div className="recent-grid">
            {recentlyViewed.map((item) => (
              <div className="recent-card" key={item.id}>
                <div className="recent-image-wrap">
                  <img src={item.image} alt={item.title} />
                </div>
                <div className="recent-swatches">
                  {[...Array(6)].map((_, idx) => (
                    <span className="swatch" key={idx}></span>
                  ))}
                  <span className="swatch-count">{item.options} OPTIONS</span>
                </div>
                <p className="recent-title">{item.title}</p>
                <p className="recent-price">{item.price}</p>
              </div>
            ))}
          </div>
        </div>

        {confirmOpen && removeTarget && (
          <div className="confirm-modal-overlay" role="dialog" aria-modal="true" aria-label="Confirm remove item">
            <div className="confirm-modal">
              <p>Are you sure you want to remove <strong>{getDisplayName(removeTarget)}</strong> from your cart?</p>
              <div className="confirm-modal-actions">
                <button className="btn btn-cancel" onClick={cancelRemove} disabled={removing}>Cancel</button>
                <button className="btn btn-confirm" onClick={confirmRemove} disabled={removing}>{removing ? 'Removing…' : 'Remove'}</button>
              </div>
            </div>
          </div>
        )}

        {toastOpen && (
          <div className="cart-toast" role="status" aria-live="polite">
            {toastMessage}
          </div>
        )}
      </div>
    </div>
  );
};

export default CartPage;
