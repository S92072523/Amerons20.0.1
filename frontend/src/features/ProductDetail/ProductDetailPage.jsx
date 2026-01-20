import React, { useEffect, useMemo, useRef, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import "./ProductDetailPage.css";
import { API_BASE, resolveImageUrl } from "../../utils/api";
import LoadingSpinner from "../../shared/components/LoadingSpinner";
import { toast } from "react-hot-toast";
import { addToCart, getGuestCart, removeFromCart, updateCartItemQuantity } from "../../services/cartService";
import { quickSaveToWishlist } from "../../services/wishlistService";
import { isAuthenticated } from "../../utils/auth";

export default function ProductDetailPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [product, setProduct] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [quantity, setQuantity] = useState(1);
  const [selectedSize, setSelectedSize] = useState(null);
  const [selectedFinish, setSelectedFinish] = useState(null);
  const [bagPreviewItem, setBagPreviewItem] = useState(null);
  const [bagPreviewTotals, setBagPreviewTotals] = useState({ subtotal: 0, totalQuantity: 0 });
  const [bagPreviewVisible, setBagPreviewVisible] = useState(false);
  const [savingToList, setSavingToList] = useState(false);
  const hidePreviewTimer = useRef(null);

  const parsePriceNumber = (value) => {
    const numeric = parseFloat(String(value ?? 0).replace(/[$,]/g, ""));
    return Number.isNaN(numeric) ? 0 : numeric;
  };

  const formatCurrency = (value) => {
    const numeric = typeof value === "number" ? value : parsePriceNumber(value);
    return `$${numeric.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
  };

  const calculateGuestTotals = (items = []) =>
    items.reduce(
      (acc, item) => {
        const itemPrice = parsePriceNumber(item.price);
        const itemQty = item.quantity || 1;
        acc.subtotal += itemPrice * itemQty;
        acc.totalQuantity += itemQty;
        return acc;
      },
      { subtotal: 0, totalQuantity: 0 }
    );

  const openBagPreview = (item, totals) => {
    if (hidePreviewTimer.current) clearTimeout(hidePreviewTimer.current);
    setBagPreviewItem(item);
    setBagPreviewTotals(totals);
    setBagPreviewVisible(true);
    // No auto-close timer - popup closes only when user clicks X or View Full Bag
  };

  const closeBagPreview = () => {
    if (hidePreviewTimer.current) clearTimeout(hidePreviewTimer.current);
    setBagPreviewVisible(false);
  };

  useEffect(() => {
    const load = async () => {
      try {
        const res = await fetch(`${API_BASE}/api/products/${id}`);
        if (!res.ok) throw new Error(`Failed to load product ${id}`);
        const data = await res.json();
        setProduct(data);
        if (data.sizeOptions) {
          const sizes = data.sizeOptions.split(',').map(s => s.trim());
          if (sizes.length > 0) setSelectedSize(sizes[0]);
        }
      } catch (err) {
        setError(err.message);
      } finally {
        setLoading(false);
      }
    };
    load();
  }, [id]);

  useEffect(() => {
    return () => {
      if (hidePreviewTimer.current) clearTimeout(hidePreviewTimer.current);
    };
  }, []);

  const swatches = useMemo(() => {
    if (!product?.swatches) return [];
    return typeof product.swatches === "string"
      ? product.swatches.split(",").map((s) => s.trim()).filter(Boolean)
      : product.swatches;
  }, [product]);

  const productImage = resolveImageUrl(product?.imageUrl);
  const badgeLabel = product?.badge || (product?.tags ? product.tags.split(",").map((tag) => tag.trim()).filter(Boolean)[0] : null);
  const compareAt = product?.compareAt || product?.compareat || product?.compare_at;
  const sku = product?.sku || product?.skuRoot || product?.SKU || product?.id;
  const inStock = product?.inStock ?? (typeof product?.stock === "number" ? product.stock > 0 : product?.available ?? true);

  const formatPrice = (price) => {
    if (!price) return null;
    if (typeof price === 'number') return `$${price.toLocaleString()}`;
    if (typeof price === 'string' && !price.startsWith('$')) return `$${price}`;
    return price;
  };

  const handleQuantityChange = (delta) => {
    setQuantity(prev => Math.max(1, prev + delta));
  };

  const [addingToBag, setAddingToBag] = useState(false);

  const handleAddToBag = async () => {
    console.log('handleAddToBag called', { product, inStock, quantity });
    
    if (!inStock) {
      toast.error("This product is currently out of stock");
      return;
    }

    if (!product) {
      toast.error("Product data not available");
      return;
    }

    setAddingToBag(true);
    try {
      const numericPrice = parsePriceNumber(product.price || product.unitPrice || 0);
      const skuValue = product.sku || product.skuRoot || product.SKU || product.id;

      const cartItem = {
        productId: product.productId || product.id,
        productVariantId: product.productVariantId || product.productId || product.id,
        name: product.name,
        price: numericPrice,
        quantity,
        imageUrl: product.imageUrl,
        size: selectedSize,
        finish: selectedFinish,
        sku: skuValue,
      };

      console.log('Cart item to add:', cartItem);

      const fallbackTotals = {
        subtotal: numericPrice * cartItem.quantity,
        totalQuantity: cartItem.quantity,
      };

      const previewItem = {
        ...cartItem,
        compareAt,
        imageUrl: resolveImageUrl(cartItem.imageUrl) || productImage,
      };

      // Optimistically show the preview so the user gets instant feedback
      openBagPreview(previewItem, fallbackTotals);

      const result = await addToCart(cartItem);
      console.log('addToCart result:', result);
      
      const authMessage = isAuthenticated() 
        ? "Item saved to your account cart!" 
        : "Item added to bag!";
      
      toast.success(`${quantity} x ${product.name} added! ${authMessage}`);
      
      if (!isAuthenticated()) {
        const guestCart = getGuestCart();
        console.log('Guest cart after add:', guestCart);
        const totals = guestCart.length ? calculateGuestTotals(guestCart) : fallbackTotals;
        const matchingGuestItem = guestCart.find(
          (i) =>
            i.productId === cartItem.productId &&
            i.size === cartItem.size &&
            i.finish === cartItem.finish
        );

        setBagPreviewItem({
          ...previewItem,
          quantity: matchingGuestItem?.quantity || cartItem.quantity,
        });
        setBagPreviewTotals(totals);
      } else {
        setBagPreviewItem(previewItem);
        setBagPreviewTotals(fallbackTotals);
      }

      // cartService dispatches the cartUpdated event; no-op here
    } catch (error) {
      console.error("Failed to add to cart:", error);
      toast.error("Failed to add item to bag. Please try again.");
      closeBagPreview();
    } finally {
      setAddingToBag(false);
    }
  };

  const handleSaveToList = async () => {
    if (!isAuthenticated()) {
      toast.error("Please sign in to save items to your wishlist");
      navigate('/account');
      return;
    }

    if (!product) {
      toast.error("Product data not available");
      return;
    }

    setSavingToList(true);
    try {
      await quickSaveToWishlist(product);
      toast.success(`${product.name} saved to your wishlist!`);
    } catch (error) {
      console.error("Failed to save to wishlist:", error);
      toast.error(error.message || "Failed to save item. Please try again.");
    } finally {
      setSavingToList(false);
    }
  };

  if (loading) return <LoadingSpinner message="Loading product..." />;
  if (error) return <div className="text-danger p-5 text-center">Error: {error}</div>;
  if (!product) return <div className="p-5 text-center">Product not found.</div>;

  const handlePreviewQtyChange = async (delta) => {
    if (!bagPreviewItem) return;

    const nextQuantity = Math.max(1, (bagPreviewItem.quantity || 1) + delta);

    if (isAuthenticated()) {
      const unitPrice = parsePriceNumber(bagPreviewItem.price);
      setBagPreviewItem((prev) => (prev ? { ...prev, quantity: nextQuantity } : prev));
      setBagPreviewTotals({
        subtotal: unitPrice * nextQuantity,
        totalQuantity: nextQuantity,
      });
      return;
    }

    try {
      const updatedCart = await updateCartItemQuantity(
        bagPreviewItem.productId,
        bagPreviewItem.size,
        bagPreviewItem.finish,
        nextQuantity
      );
      const guestCart = updatedCart || getGuestCart() || [];
      const totals = calculateGuestTotals(guestCart);
      const refreshedItem = guestCart.find(
        (i) =>
          i.productId === bagPreviewItem.productId &&
          i.size === bagPreviewItem.size &&
          i.finish === bagPreviewItem.finish
      );

      setBagPreviewItem((prev) =>
        prev
          ? {
              ...prev,
              quantity: refreshedItem?.quantity || nextQuantity,
            }
          : prev
      );
      setBagPreviewTotals(totals);
      try { window.dispatchEvent(new CustomEvent('cartUpdated')); } catch (e) {}
    } catch (err) {
      console.error("Failed to update cart quantity from preview", err);
    }
  };

  const handlePreviewRemove = async () => {
    if (!bagPreviewItem) return;

    if (isAuthenticated()) {
      closeBagPreview();
      navigate('/cart');
      return;
    }

    try {
      const updatedCart = await removeFromCart(
        bagPreviewItem.productId,
        bagPreviewItem.size,
        bagPreviewItem.finish
      );
      const guestCart = updatedCart || [];
      const totals = calculateGuestTotals(guestCart);

      setBagPreviewTotals(totals);
      setBagPreviewItem(null);
      closeBagPreview();
      try { window.dispatchEvent(new CustomEvent('cartUpdated')); } catch (e) {}
    } catch (err) {
      console.error("Failed to remove item from cart preview", err);
    }
  };

  return (
    <div className="product-page">
      <div className="product-image">
        {productImage && <img src={productImage} alt={product.name} className="product-photo" />}
      </div>

      <div className="product-info">
        {badgeLabel && <span className="product-badge">{badgeLabel}</span>}
        
        <h1 className="product-title">{product.name}</h1>
        
        <div className="price-row">
          <span className="price-current">{formatPrice(product.price) || formatPrice(product.unitPrice)}</span>
          {compareAt && <span className="price-compare">{formatPrice(compareAt)}</span>}
        </div>
        
        {sku && <div className="product-sku">SKU : {sku}</div>}

        {/* Size Options */}
        {product.sizeOptions && (
          <div className="product-options">
            <p className="option-label">Size: {selectedSize}</p>
            <div className="size-options">
              {product.sizeOptions.split(',').map((size, i) => {
                const s = size.trim();
                return (
                  <button
                    key={i}
                    className={`size-btn ${selectedSize === s ? 'selected' : ''}`}
                    onClick={() => setSelectedSize(s)}
                  >
                    {s}
                  </button>
                );
              })}
            </div>
          </div>
        )}

        {/* Swatches / Finishes */}
        {swatches.length > 0 && (
          <div className="product-options">
            <p className="option-label">Finish</p>
            <div className="finish-color-squares">
              {swatches.map((color, idx) => (
                <span
                  key={idx}
                  className={`color-square ${selectedFinish === color ? 'selected' : ''}`}
                  onClick={() => setSelectedFinish(color)}
                  style={{ backgroundColor: color }}
                  title={color}
                />
              ))}
            </div>
          </div>
        )}

        <hr className="divider subtle" />

        <div className="quantity-row">
          <div className="quantity-left">
            <span className="quantity-label">QTY:</span>
            <div className="quantity-controls">
              <button onClick={() => handleQuantityChange(-1)} aria-label="Decrease quantity">−</button>
              <span>{quantity}</span>
              <button onClick={() => handleQuantityChange(1)} aria-label="Increase quantity">+</button>
            </div>
          </div>
          <span className={`stock-status ${inStock ? "in-stock" : "out-of-stock"}`}>
            {inStock ? "In Stock" : "Out of Stock"}
          </span>
        </div>

        <div className="add-to-bag-container">
          <button 
            className="add-to-bag" 
            onClick={handleAddToBag}
            disabled={addingToBag || !inStock}
          >
            {addingToBag ? "ADDING..." : inStock ? "ADD TO BAG" : "OUT OF STOCK"}
          </button>
        </div>

        <button 
          type="button" 
          className="save-to-list"
          onClick={handleSaveToList}
          disabled={savingToList}
        >
          <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.5">
            <path d="M20.84 4.61a5.5 5.5 0 0 0-7.78 0L12 5.67l-1.06-1.06a5.5 5.5 0 0 0-7.78 7.78l1.06 1.06L12 21.23l7.78-7.78 1.06-1.06a5.5 5.5 0 0 0 0-7.78z"></path>
          </svg>
          {savingToList ? "Saving..." : "Save to List"}
        </button>

        <hr className="divider" />

        {/* Dimensions Section */}
        <div className="product-section">
          <div className="section-label">DIMENSIONS</div>
          <div className="dimensions-inline">
            {product.dimensions || "17.75\" Width x 21.75\" Depth x 23.5\" Height"}
          </div>
          <button type="button" className="link-button">See full dimensions</button>
        </div>

        {/* Accordion Sections */}
        <div className="accordion">
          <details>
            <summary>
              <span>DETAILS</span>
              <svg className="accordion-chevron" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                <polyline points="6 9 12 15 18 9"></polyline>
              </svg>
            </summary>
            <div className="accordion-content">
              <p>{product.description || "Product details will be displayed here."}</p>
            </div>
          </details>
          
          <details>
            <summary>
              <span>WARRANTY</span>
              <svg className="accordion-chevron" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                <polyline points="6 9 12 15 18 9"></polyline>
              </svg>
            </summary>
            <div className="accordion-content">
              <p>{product.warranty || product.warrantyDescription || "Warranty information will be displayed here."}</p>
            </div>
          </details>
          
          <details>
            <summary>
              <span>PROTECTION</span>
              <svg className="accordion-chevron" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                <polyline points="6 9 12 15 18 9"></polyline>
              </svg>
            </summary>
            <div className="accordion-content">
              <p>{product.protection || "Protection plan information will be displayed here."}</p>
            </div>
          </details>
          
          <details>
            <summary>
              <span>CARE, SHIPPING & RETURNS</span>
              <svg className="accordion-chevron" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                <polyline points="6 9 12 15 18 9"></polyline>
              </svg>
            </summary>
            <div className="accordion-content">
              <p>{product.care || product.shippingReturns || product.careShippingReturns || "Care, shipping and returns information will be displayed here."}</p>
            </div>
          </details>
        </div>
      </div>

      {bagPreviewVisible && bagPreviewItem && (
        <div className="bag-preview">
          <div className="bag-preview__header">
            <span>Added to your bag</span>
            <button
              type="button"
              className="bag-preview__close"
              onClick={closeBagPreview}
              aria-label="Close added to bag panel"
            >
              &times;
            </button>
          </div>

          <div className="bag-preview__body">
            <img
              src={bagPreviewItem.imageUrl || productImage}
              alt={bagPreviewItem.name || "Added product"}
              className="bag-preview__image"
            />
            <div className="bag-preview__details">
              <p className="bag-preview__name">{bagPreviewItem.name}</p>

              <div className="bag-preview__price-row">
                <span className="bag-preview__price">{formatCurrency(bagPreviewItem.price)}</span>
                {bagPreviewItem.compareAt && (
                  <span className="bag-preview__compare">REG. {formatCurrency(bagPreviewItem.compareAt)}</span>
                )}
              </div>

              {(bagPreviewItem.finish || bagPreviewItem.size) && (
                <div className="bag-preview__options">
                  {bagPreviewItem.finish && <span>{bagPreviewItem.finish}</span>}
                  {bagPreviewItem.size && <span>{bagPreviewItem.size}</span>}
                </div>
              )}

              <div className="bag-preview__meta">
                <span className="bag-preview__label">QTY:</span>
                <div className="bag-preview__qty-controls">
                  <button
                    type="button"
                    aria-label="Decrease bag quantity"
                    onClick={() => handlePreviewQtyChange(-1)}
                    disabled={bagPreviewItem.quantity <= 1}
                  >
                    -
                  </button>
                  <span>{bagPreviewItem.quantity}</span>
                  <button
                    type="button"
                    aria-label="Increase bag quantity"
                    onClick={() => handlePreviewQtyChange(1)}
                  >
                    +
                  </button>
                </div>
                <button type="button" className="bag-preview__remove" onClick={handlePreviewRemove}>
                  Remove
                </button>
              </div>
            </div>
          </div>

          <div className="bag-preview__subtotal">
            <span>
              Subtotal ({bagPreviewTotals.totalQuantity} item{bagPreviewTotals.totalQuantity === 1 ? "" : "s"})
            </span>
            <span>{formatCurrency(bagPreviewTotals.subtotal)}</span>
          </div>

          <button type="button" className="bag-preview__cta" onClick={() => navigate('/cart')}>
            View Full Bag
          </button>
        </div>
      )}
    </div>
  );
}
