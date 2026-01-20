/**
 * Cart Service - Handles cart operations for both authenticated and guest users.
 * - Guest users: cart stored in localStorage
 * - Authenticated users: cart stored in backend
 * - On login: guest cart is merged into user's account cart
 */

import { API_BASE } from '../utils/api';
import { getAuthToken, getUser, isAuthenticated } from '../utils/auth';

const GUEST_CART_KEY = 'guestCart';
const API_URL = `${API_BASE}/api`;

/**
 * Generate a unique session ID for guest users
 */
const getOrCreateSessionId = () => {
  let sessionId = localStorage.getItem('guestSessionId');
  if (!sessionId) {
    sessionId = `guest-${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;
    localStorage.setItem('guestSessionId', sessionId);
  }
  return sessionId;
};

/**
 * Get guest cart from localStorage
 * @returns {Array} Array of cart items
 */
export const getGuestCart = () => {
  try {
    const cart = localStorage.getItem(GUEST_CART_KEY);
    return cart ? JSON.parse(cart) : [];
  } catch (e) {
    console.error('Error reading guest cart:', e);
    return [];
  }
};

/**
 * Save guest cart to localStorage
 * @param {Array} items - Cart items to save
 */
export const saveGuestCart = (items) => {
  try {
    localStorage.setItem(GUEST_CART_KEY, JSON.stringify(items));
  } catch (e) {
    console.error('Error saving guest cart:', e);
  }
};

/**
 * Clear guest cart from localStorage
 */
export const clearGuestCart = () => {
  localStorage.removeItem(GUEST_CART_KEY);
  localStorage.removeItem('guestSessionId');
};

/**
 * Add item to guest cart (localStorage)
 * @param {Object} item - Item to add { productId, productVariantId, name, price, quantity, imageUrl, size, finish, sku }
 */
const addToGuestCart = (item) => {
  const cart = getGuestCart();
  
  // Check if item already exists (same product, size, finish)
  const existingIndex = cart.findIndex(
    (i) =>
      i.productId === item.productId &&
      i.size === item.size &&
      i.finish === item.finish
  );

  if (existingIndex >= 0) {
    // Update quantity
    cart[existingIndex].quantity += item.quantity;
    console.debug('Updated existing guest cart item', cart[existingIndex]);
  } else {
    // Add new item
    const toAdd = {
      ...item,
      addedAt: new Date().toISOString(),
    };
    cart.push(toAdd);
    console.debug('Added new guest cart item', toAdd);
  }

  saveGuestCart(cart);
  return cart;
};

/**
 * Add item to authenticated user's cart (backend)
 * @param {Object} item - Item to add
 * @param {string} customerId - Customer ID from auth
 */
const addToUserCart = async (item, customerId) => {
  const token = getAuthToken();
  
  if (!token) {
    console.error('No auth token available');
    throw new Error('Authentication required');
  }

  // First, get or create cart for this customer
  let cartId;
  try {
    cartId = await getOrCreateCartForCustomer(customerId);
    console.debug('Got cartId:', cartId);
  } catch (e) {
    console.error('Failed to get/create cart for customer', e);
    throw new Error('Failed to access cart');
  }
  
  if (!cartId) {
    console.error('No cartId returned');
    throw new Error('Failed to create cart');
  }
  
  // Get existing items to check for duplicates and determine next line number
  const cartResponse = await fetch(`${API_URL}/cart-view?cartId=${cartId}`, {
    headers: {
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json',
    },
  });
  
  let nextLineNumber = 1;
  let existingItem = null;
  
  if (cartResponse.ok) {
    const cartData = await cartResponse.json();
    if (cartData.items && cartData.items.length > 0) {
      const maxLine = Math.max(...cartData.items.map(i => i.lineNumber || 0));
      nextLineNumber = maxLine + 1;
      
      // Check if same product with same size/finish already exists
      const productVariantId = item.productVariantId || item.productId;
      existingItem = cartData.items.find((i) => {
        const isSameProduct = i.productVariantId === productVariantId || i.productId === productVariantId;
        // CartItemDetailDto has size and colorName directly (not in configurationJson)
        const existingSize = i.size || null;
        const existingFinish = i.colorName || null;
        const isSameSize = existingSize === (item.size || null);
        const isSameFinish = existingFinish === (item.finish || null);
        return isSameProduct && isSameSize && isSameFinish;
      });
    }
  }

  // If item already exists, update quantity instead of creating duplicate
  if (existingItem) {
    const newQuantity = (existingItem.quantity || 1) + item.quantity;
    const updateResponse = await fetch(`${API_URL}/cart-items/${existingItem.cartId}/${existingItem.lineNumber}`, {
      method: 'PUT',
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({
        cartId: existingItem.cartId,
        lineNumber: existingItem.lineNumber,
        productVariantId: existingItem.productVariantId,
        quantity: newQuantity,
        unitPrice: existingItem.unitPrice,
        configurationJson: existingItem.configurationJson || JSON.stringify({
          name: item.name,
          size: item.size,
          finish: item.finish,
          imageUrl: item.imageUrl,
          sku: item.sku,
        }),
        isActive: true,
      }),
    });

    if (!updateResponse.ok) {
      const error = await updateResponse.json().catch(() => ({}));
      console.error('Failed to update cart item quantity', { status: updateResponse.status, error });
      throw new Error(error.message || 'Failed to update item quantity');
    }

    const updated = await updateResponse.json();
    console.debug('Updated existing cart item quantity', updated);
    return updated;
  }

  // Add new item to cart
  const cartItemPayload = {
    cartId,
    lineNumber: nextLineNumber,
    productVariantId: item.productVariantId || item.productId,
    quantity: item.quantity,
    unitPrice: parseFloat(item.price) || 0,
    configurationJson: JSON.stringify({
      name: item.name,
      size: item.size,
      finish: item.finish,
      imageUrl: item.imageUrl,
      sku: item.sku,
    }),
    isActive: true,
  };

  console.debug('Creating cart item with payload:', cartItemPayload);

  const response = await fetch(`${API_URL}/cart-items`, {
    method: 'POST',
    headers: {
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(cartItemPayload),
  });

  console.debug('Create cart item response status:', response.status);

  if (!response.ok) {
    const errorText = await response.text();
    console.error('Failed to add to user cart', { status: response.status, payload: cartItemPayload, errorText });
    let errorMessage = 'Failed to add item to cart';
    try {
      const errorJson = JSON.parse(errorText);
      errorMessage = errorJson.message || errorJson.error || errorMessage;
    } catch (e) {
      errorMessage = errorText || errorMessage;
    }
    throw new Error(errorMessage);
  }

  const created = await response.json();
  console.debug('Created cart item on server', created);
  return created;
};

/**
 * Get or create a cart for the authenticated customer
 * @param {string} customerId - Customer ID
 * @returns {Promise<string>} Cart ID
 */
const getOrCreateCartForCustomer = async (customerId) => {
  const token = getAuthToken();
  
  console.debug('getOrCreateCartForCustomer called with customerId:', customerId);
  
  // Try to find existing active cart for customer
  const response = await fetch(`${API_URL}/carts/customer/${customerId}`, {
    headers: {
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json',
    },
  });

  console.debug('Get cart response status:', response.status);

  if (response.ok) {
    const cart = await response.json();
    console.debug('Found existing cart:', cart);
    if (cart && cart.cartId) {
      return cart.cartId;
    }
  }

  // Create new cart if none exists
  console.debug('Creating new cart for customer:', customerId);
  const user = getUser();
  const createPayload = {
    customerId,
    currencyCode: 'USD',
    isActive: true,
    customerEmail: user?.email,
    customerName: user?.firstName ? `${user.firstName} ${user.lastName || ''}`.trim() : null,
  };
  console.debug('Create cart payload:', createPayload);
  
  const createResponse = await fetch(`${API_URL}/carts`, {
    method: 'POST',
    headers: {
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(createPayload),
  });

  console.debug('Create cart response status:', createResponse.status);

  if (!createResponse.ok) {
    const errorText = await createResponse.text();
    console.error('Failed to create cart:', createResponse.status, errorText);
    throw new Error('Failed to create cart');
  }

  const newCart = await createResponse.json();
  console.debug('Created new cart:', newCart);
  return newCart.cartId;
};

/**
 * Main function to add item to cart
 * Routes to guest cart or user cart based on authentication status
 * @param {Object} item - Item to add
 * @returns {Promise<Object>} Result of the operation
 */
export const addToCart = async (item) => {
  try {
    if (isAuthenticated()) {
      const user = getUser();
      if (user?.customerId) {
        console.debug('Adding item to user cart', { customerId: user.customerId, item });
        const res = await addToUserCart(item, user.customerId);
        try { window.dispatchEvent(new CustomEvent('cartUpdated')); } catch (e) {}
        console.debug('Added to user cart result', res);
        return { source: 'user', result: res };
      }
    }

    // Fall back to guest cart
    console.debug('Adding item to guest cart', item);
    const guestRes = addToGuestCart(item);
    try { window.dispatchEvent(new CustomEvent('cartUpdated')); } catch (e) {}
    console.debug('Guest cart now has', guestRes.length, 'items');
    return { source: 'guest', result: guestRes };
  } catch (err) {
    console.error('addToCart error', err);
    throw err;
  }
};

/**
 * Merge guest cart into user's account cart after login
 * @param {string} customerId - Customer ID
 * @returns {Promise<boolean>} Success status
 */
export const mergeGuestCartOnLogin = async (customerId) => {
  const guestCart = getGuestCart();
  
  if (guestCart.length === 0) {
    return true; // Nothing to merge
  }

  try {
    const token = getAuthToken();
    
    // Call backend merge endpoint
    const response = await fetch(`${API_URL}/carts/merge-guest-cart`, {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({
        customerId,
        guestCartItems: guestCart.map(item => ({
          productVariantId: item.productVariantId || item.productId,
          quantity: item.quantity,
          unitPrice: parseFloat(item.price) || 0,
          configurationJson: JSON.stringify({
            name: item.name,
            size: item.size,
            finish: item.finish,
            imageUrl: item.imageUrl,
            sku: item.sku,
          }),
        })),
      }),
    });

    if (response.ok) {
      // Clear guest cart after successful merge
      clearGuestCart();
      return true;
    }
    
    // If merge endpoint fails, try adding items one by one
    for (const item of guestCart) {
      try {
        await addToUserCart(item, customerId);
      } catch (e) {
        console.error('Failed to merge item:', item, e);
      }
    }
    
    clearGuestCart();
    return true;
  } catch (error) {
    console.error('Error merging guest cart:', error);
    return false;
  }
};

/**
 * Get cart item count (for header badge display)
 * @returns {Promise<number>} Item count
 */
export const getCartItemCount = async () => {
  if (isAuthenticated()) {
    const user = getUser();
    if (user?.customerId) {
      try {
        const token = getAuthToken();
        const response = await fetch(`${API_URL}/carts/customer/${user.customerId}`, {
          headers: {
            'Authorization': `Bearer ${token}`,
          },
        });
        
        if (response.ok) {
          const cart = await response.json();
          if (cart?.cartId) {
            const itemsResponse = await fetch(`${API_URL}/cart-view?cartId=${cart.cartId}`, {
              headers: { 'Authorization': `Bearer ${token}` },
            });
            if (itemsResponse.ok) {
              const data = await itemsResponse.json();
              return data.items?.length || 0;
            }
          }
        }
      } catch (e) {
        console.error('Error fetching cart count:', e);
      }
    }
  }
  
  // Guest cart
  return getGuestCart().length;
};

/**
 * Remove item from cart
 * Accepts either (productId, size, finish) OR an options object: { productId, productVariantId, size, finish, cartId, lineNumber }
 */
export const removeFromCart = async (productIdOrOpts, size, finish) => {
  const opts = typeof productIdOrOpts === 'object'
    ? productIdOrOpts
    : { productId: productIdOrOpts, size, finish };

  // Authenticated user: find matching line and mark inactive via API
  if (isAuthenticated()) {
    try {
      const user = getUser();
      const token = getAuthToken();
      if (!user?.customerId) return;

      // Get cart for customer
      const cartResp = await fetch(`${API_URL}/carts/customer/${user.customerId}`, {
        headers: token ? { 'Authorization': `Bearer ${token}` } : {},
      });
      if (!cartResp.ok) return;
      const cart = await cartResp.json();
      if (!cart?.cartId) return;
      const cartId = cart.cartId;

      // Get cart view to locate line number
      const viewResp = await fetch(`${API_URL}/cart-view?cartId=${cartId}`, {
        headers: token ? { 'Authorization': `Bearer ${token}` } : {},
      });
      if (!viewResp.ok) return;
      const view = await viewResp.json();
      const items = view.items || view.Items || [];

      // Try to find by explicit cartId/lineNumber if provided
      let match = null;
      if (opts.cartId && opts.lineNumber != null) {
        match = items.find((i) => `${i.cartId}` === `${opts.cartId}` && i.lineNumber === opts.lineNumber);
      }

      if (!match) {
        // Match by productVariantId, sku, and size/finish
        match = items.find((i) => {
          const byVariant = opts.productVariantId && `${i.productVariantId}` === `${opts.productVariantId}`;
          const bySku = opts.productId && `${i.sku || ''}` === `${opts.productId}`;
          const sizeMatch = (opts.size == null) || (i.size == null) || `${i.size}` === `${opts.size}`;
          const finishMatch = (opts.finish == null) || (i.colorName == null) || `${i.colorName}` === `${opts.finish}`;
          return (byVariant || bySku) && sizeMatch && finishMatch;
        });
      }

      if (!match) {
        // Nothing to remove
        return;
      }

      const payload = {
        cartId: cartId,
        lineNumber: match.lineNumber,
        productVariantId: match.productVariantId || match.productVariantId,
        quantity: 0,
        unitPrice: match.unitPrice ?? match.UnitPrice ?? 0,
        configurationJson: JSON.stringify({
          name: match.productName || match.ProductName || opts.productName,
          size: match.size || match.Size || opts.size,
          finish: match.colorName || match.ColorName || opts.finish,
          imageUrl: match.imageUrl || match.ImageUrl,
          sku: match.sku || match.Sku,
        }),
        isActive: false,
      };

      const putResp = await fetch(`${API_URL}/cart-items/${cartId}/${match.lineNumber}`, {
        method: 'PUT',
        headers: {
          'Authorization': token ? `Bearer ${token}` : '',
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(payload),
      });

      if (!putResp.ok) {
        const err = await putResp.text().catch(() => '');
        console.error('Failed to remove cart item on server', putResp.status, err);
        return;
      }

      // After successful update, fetch the updated cart view and return it so UI can update immediately
      try {
        const viewResp2 = await fetch(`${API_URL}/cart-view?cartId=${cartId}`, {
          headers: token ? { 'Authorization': `Bearer ${token}` } : {},
        });

        if (viewResp2.ok) {
          const updatedView = await viewResp2.json();
          try { window.dispatchEvent(new CustomEvent('cartUpdated')); } catch (e) {}
          return updatedView;
        }

        // Fallback: still notify and return true
        try { window.dispatchEvent(new CustomEvent('cartUpdated')); } catch (e) {}
        return true;
      } catch (e) {
        try { window.dispatchEvent(new CustomEvent('cartUpdated')); } catch (er) {}
        return true;
      }
    } catch (err) {
      console.error('removeFromCart error (user):', err);
      return;
    }
  }

  // Guest cart removal (backwards compatible)
  const cart = getGuestCart();
  console.debug('Guest cart before removal:', cart, 'opts:', opts);
  const filtered = cart.filter((i) => {
    // Match by productId or productVariantId
    const idMatch =
      (opts.productId && (i.productId === opts.productId || i.productVariantId === opts.productId)) ||
      (opts.productVariantId && (i.productId === opts.productVariantId || i.productVariantId === opts.productVariantId));
    // Match size (treat null/undefined as equal)
    const sizeMatch = (opts.size == null && i.size == null) || opts.size === i.size;
    // Match finish/colorName (guest cart stores as "finish")
    const finishMatch =
      (opts.finish == null && i.finish == null) ||
      opts.finish === i.finish ||
      opts.finish === i.colorName;
    const isMatch = idMatch && sizeMatch && finishMatch;
    return !isMatch; // keep items that do NOT match
  });
  console.debug('Guest cart after removal:', filtered);
  saveGuestCart(filtered);
  try { window.dispatchEvent(new CustomEvent('cartUpdated')); } catch (e) {}

  // Transform filtered items to match CartPage expected shape
  const transformedItems = filtered.map((item, index) => {
    let config = {};
    try {
      if (item.configurationJson) {
        config = JSON.parse(item.configurationJson);
      }
    } catch (e) {}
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

  return { cartId: 'guest', currencyCode: 'USD', items: transformedItems };
};

/**
 * Update item quantity in cart
 * Accepts an options object: { cartId, lineNumber, productId, productVariantId, size, finish, quantity, unitPrice }
 */
export const updateCartItemQuantity = async (opts) => {
  const { cartId, lineNumber, productId, productVariantId, size, finish, quantity, unitPrice } = opts;

  // Authenticated user: update via API
  if (isAuthenticated() && cartId && cartId !== 'guest') {
    try {
      const token = getAuthToken();

      const payload = {
        cartId,
        lineNumber,
        productVariantId: productVariantId || productId,
        quantity,
        unitPrice: unitPrice ?? 0,
        configurationJson: JSON.stringify({
          size,
          finish,
        }),
        isActive: true,
      };

      const putResp = await fetch(`${API_URL}/cart-items/${cartId}/${lineNumber}`, {
        method: 'PUT',
        headers: {
          'Authorization': token ? `Bearer ${token}` : '',
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(payload),
      });

      if (!putResp.ok) {
        const err = await putResp.text().catch(() => '');
        console.error('Failed to update cart item quantity on server', putResp.status, err);
        throw new Error('Failed to update quantity');
      }

      // Fetch updated cart view
      const viewResp = await fetch(`${API_URL}/cart-view?cartId=${cartId}`, {
        headers: token ? { 'Authorization': `Bearer ${token}` } : {},
      });

      if (viewResp.ok) {
        const updatedView = await viewResp.json();
        try { window.dispatchEvent(new CustomEvent('cartUpdated')); } catch (e) {}
        return updatedView;
      }

      try { window.dispatchEvent(new CustomEvent('cartUpdated')); } catch (e) {}
      return true;
    } catch (err) {
      console.error('updateCartItemQuantity error (user):', err);
      throw err;
    }
  }

  // Guest cart update
  const cart = getGuestCart();
  const index = cart.findIndex((i) => {
    const idMatch =
      (productId && (i.productId === productId || i.productVariantId === productId)) ||
      (productVariantId && (i.productId === productVariantId || i.productVariantId === productVariantId));
    const sizeMatch = (size == null && i.size == null) || size === i.size;
    const finishMatch = (finish == null && i.finish == null) || finish === i.finish || finish === i.colorName;
    return idMatch && sizeMatch && finishMatch;
  });

  if (index >= 0) {
    if (quantity <= 0) {
      cart.splice(index, 1);
    } else {
      cart[index].quantity = quantity;
    }
    saveGuestCart(cart);
  }

  try { window.dispatchEvent(new CustomEvent('cartUpdated')); } catch (e) {}

  // Transform to match CartPage expected shape
  const transformedItems = cart.map((item, idx) => {
    let config = {};
    try {
      if (item.configurationJson) {
        config = JSON.parse(item.configurationJson);
      }
    } catch (e) {}
    return {
      cartId: 'guest',
      lineNumber: idx + 1,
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

  return { cartId: 'guest', currencyCode: 'USD', items: transformedItems };
};

export default {
  addToCart,
  getGuestCart,
  saveGuestCart,
  clearGuestCart,
  mergeGuestCartOnLogin,
  getCartItemCount,
  removeFromCart,
  updateCartItemQuantity,
};
