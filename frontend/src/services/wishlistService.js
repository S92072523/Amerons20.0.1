/**
 * Wishlist Service - Handles wishlist operations for authenticated users.
 * Uses the backend CustomerLists and CustomerListItems APIs.
 */

import { API_BASE } from '../utils/api';
import { getAuthToken, getUser, isAuthenticated } from '../utils/auth';

const API_URL = `${API_BASE}/api`;

/**
 * Get all wishlists for the current user
 * @returns {Promise<Array>} Array of wishlist objects
 */
export const getWishlists = async () => {
  if (!isAuthenticated()) {
    return [];
  }

  const user = getUser();
  if (!user?.customerId) {
    return [];
  }

  const token = getAuthToken();
  const response = await fetch(`${API_URL}/customer-lists/customer/${user.customerId}`, {
    headers: {
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json',
    },
  });

  if (!response.ok) {
    console.error('Failed to fetch wishlists:', response.status);
    return [];
  }

  return await response.json();
};

/**
 * Get or create the default wishlist for the current user
 * @returns {Promise<Object|null>} The default wishlist or null
 */
export const getOrCreateDefaultWishlist = async () => {
  if (!isAuthenticated()) {
    return null;
  }

  const user = getUser();
  if (!user?.customerId) {
    return null;
  }

  const token = getAuthToken();

  // First, try to get existing wishlists
  const wishlists = await getWishlists();
  
  if (wishlists.length > 0) {
    // Return the first (most recent) wishlist
    return wishlists[0];
  }

  // Create a default wishlist if none exists
  const response = await fetch(`${API_URL}/customer-lists`, {
    method: 'POST',
    headers: {
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({
      customerId: user.customerId,
      listType: 'Wishlist',
      name: 'My Wishlist',
      isActive: true,
    }),
  });

  if (!response.ok) {
    console.error('Failed to create default wishlist:', response.status);
    return null;
  }

  return await response.json();
};

/**
 * Get items for a specific wishlist
 * @param {string} listId - The wishlist ID
 * @returns {Promise<Array>} Array of wishlist items
 */
export const getWishlistItems = async (listId) => {
  if (!isAuthenticated() || !listId) {
    return [];
  }

  const token = getAuthToken();
  const response = await fetch(`${API_URL}/customer-list-items/list/${listId}`, {
    headers: {
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json',
    },
  });

  if (!response.ok) {
    console.error('Failed to fetch wishlist items:', response.status);
    return [];
  }

  return await response.json();
};

/**
 * Add a product to a wishlist
 * @param {string} listId - The wishlist ID
 * @param {Object} product - The product to add
 * @returns {Promise<Object|null>} The created list item or null
 */
export const addToWishlist = async (listId, product) => {
  if (!isAuthenticated()) {
    throw new Error('Please sign in to save items');
  }

  const token = getAuthToken();
  const productVariantId = product.productVariantId || product.productId || product.id;

  if (!productVariantId) {
    throw new Error('Invalid product');
  }

  console.debug('Adding to wishlist:', { listId, productVariantId, product });

  const payload = {
    listId,
    productVariantId,
    quantity: 1,
    note: '',
    isActive: true,
  };

  console.debug('Wishlist item payload:', payload);

  const response = await fetch(`${API_URL}/customer-list-items`, {
    method: 'POST',
    headers: {
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(payload),
  });

  console.debug('Add to wishlist response status:', response.status);

  if (!response.ok) {
    const errorText = await response.text();
    console.error('Failed to add to wishlist:', response.status, errorText);
    
    // Check if it's a duplicate entry (item already in wishlist)
    if (response.status === 500 && errorText.includes('duplicate') || errorText.includes('PRIMARY KEY')) {
      throw new Error('Item is already in your wishlist');
    }
    
    // Check for foreign key constraint (product variant doesn't exist)
    if (response.status === 500 && errorText.includes('FOREIGN KEY')) {
      throw new Error('This product cannot be saved at this time');
    }
    
    throw new Error('Failed to save item');
  }

  return await response.json();
};

/**
 * Remove a product from a wishlist
 * @param {string} listId - The wishlist ID
 * @param {string} productVariantId - The product variant ID
 * @returns {Promise<boolean>} True if successful
 */
export const removeFromWishlist = async (listId, productVariantId) => {
  if (!isAuthenticated()) {
    throw new Error('Please sign in');
  }

  const token = getAuthToken();

  // Update the item to set isActive = false
  const response = await fetch(`${API_URL}/customer-list-items/${listId}/${productVariantId}`, {
    method: 'PUT',
    headers: {
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({
      listId,
      productVariantId,
      quantity: 0,
      isActive: false,
    }),
  });

  return response.ok;
};

/**
 * Quick save a product to the default wishlist
 * @param {Object} product - The product to save
 * @returns {Promise<Object>} Result with success status
 */
export const quickSaveToWishlist = async (product) => {
  // Get or create the default wishlist
  const wishlist = await getOrCreateDefaultWishlist();
  
  if (!wishlist) {
    throw new Error('Could not access wishlist');
  }

  // Add the product to the wishlist
  const item = await addToWishlist(wishlist.listId, product);
  
  return {
    success: true,
    wishlist,
    item,
  };
};
