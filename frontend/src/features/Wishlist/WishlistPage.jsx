import React, { useEffect, useMemo, useState, useCallback } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import { getWishlists, getWishlistItems, removeFromWishlist } from '../../services/wishlistService';
import { getAuthToken } from '../../utils/auth';
import './wishlist.css';

export default function WishlistPage() {
  const navigate = useNavigate();
  const location = useLocation();
  const [mode, setMode] = useState('lists');
  const [lists, setLists] = useState([]);
  const [items, setItems] = useState([]);
  const [loading, setLoading] = useState(false);
  const [currentListId, setCurrentListId] = useState(null);
  const [showListMenu, setShowListMenu] = useState(false);

  const isOpen = useMemo(() => {
    if (!location) return false;
    const params = new URLSearchParams(location.search);
    return location.pathname === '/wishlist' || params.get('wishlistOpen') === 'true';
  }, [location]);

  // Fetch wishlists from backend
  const fetchWishlists = useCallback(async () => {
    const token = getAuthToken();
    
    if (!token) {
      console.log('WishlistPage: No auth, skipping fetch');
      setLists([]);
      setItems([]);
      return;
    }

    setLoading(true);
    try {
      console.log('WishlistPage: Fetching wishlists');
      const fetchedLists = await getWishlists();
      console.log('WishlistPage: Fetched lists:', fetchedLists);
      setLists(fetchedLists);
      
      // Set current list to first one if not set
      if (fetchedLists.length > 0 && !currentListId) {
        setCurrentListId(fetchedLists[0].listId);
      }
    } catch (error) {
      console.error('WishlistPage: Error fetching wishlists:', error);
    } finally {
      setLoading(false);
    }
  }, [currentListId]);

  // Fetch items for current list
  const fetchItems = useCallback(async () => {
    if (!currentListId) {
      setItems([]);
      return;
    }

    const token = getAuthToken();
    if (!token) return;

    setLoading(true);
    try {
      console.log('WishlistPage: Fetching items for list:', currentListId);
      const fetchedItems = await getWishlistItems(currentListId);
      console.log('WishlistPage: Fetched items:', fetchedItems);
      setItems(fetchedItems);
    } catch (error) {
      console.error('WishlistPage: Error fetching items:', error);
    } finally {
      setLoading(false);
    }
  }, [currentListId]);

  // Fetch wishlists when drawer opens
  useEffect(() => {
    if (isOpen) {
      fetchWishlists();
    }
  }, [isOpen, fetchWishlists]);

  // Fetch items when current list changes
  useEffect(() => {
    if (isOpen && currentListId) {
      fetchItems();
    }
  }, [isOpen, currentListId, fetchItems]);

  // Listen for wishlist updates
  useEffect(() => {
    const handleWishlistUpdate = () => {
      console.log('WishlistPage: Received wishlistUpdated event');
      fetchWishlists();
      if (currentListId) {
        fetchItems();
      }
    };
    
    window.addEventListener('wishlistUpdated', handleWishlistUpdate);
    return () => window.removeEventListener('wishlistUpdated', handleWishlistUpdate);
  }, [fetchWishlists, fetchItems, currentListId]);

  const close = () => {
    const params = new URLSearchParams(location.search);
    if (params.get('wishlistOpen') === 'true') {
      params.delete('wishlistOpen');
      const to = location.pathname + (params.toString() ? `?${params.toString()}` : '');
      navigate(to, { replace: true });
      return;
    }
    navigate(-1);
  };

  const handleRemoveItem = async (listId, productVariantId) => {
    try {
      await removeFromWishlist(listId, productVariantId);
      // Refresh items
      fetchItems();
    } catch (error) {
      console.error('Error removing item:', error);
    }
  };

  const handleAddToBag = (item) => {
    // Navigate to product page to add to cart
    if (item.productId) {
      navigate(`/product/${item.productId}`);
      close();
    }
  };

  const isAuthenticated = !!getAuthToken();

  if (!isOpen) return null;

  return (
    <div className="wishlist-drawer-root">
      <div className="wishlist-overlay" onClick={close} />

      <aside className="wishlist-drawer" role="dialog" aria-label="Saved Items">
        <header className="wishlist-header">
          <h2>Saved Items</h2>
          <button className="drawer-close" aria-label="Close wishlist" onClick={close}>
            ×
          </button>
        </header>

        {mode === 'lists' && (
          <>
            <div className="wishlist-list-header">
              <h3>My Wishlist</h3>
              {lists.length > 1 && (
                <div className="list-controls">
                  <div className="current-list-wrap">
                    <button
                      className="current-list-btn"
                      onClick={() => setShowListMenu((s) => !s)}
                      aria-haspopup="true"
                      aria-expanded={showListMenu}
                    >
                      {lists.find((l) => l.listId === currentListId)?.listName ?? 'My Lists'}
                      <span className="caret">▾</span>
                    </button>
                    {showListMenu && (
                      <ul className="list-menu" role="menu">
                        {lists.map((l) => (
                          <li
                            key={l.listId}
                            role="menuitem"
                            className={`list-menu-item ${l.listId === currentListId ? 'active' : ''}`}
                            onClick={() => {
                              setCurrentListId(l.listId);
                              setShowListMenu(false);
                            }}
                          >
                            {l.listName}
                          </li>
                        ))}
                      </ul>
                    )}
                  </div>
                </div>
              )}
            </div>

            <div className="wishlist-content">
              {loading ? (
                <div className="loading-state">
                  <p>Loading...</p>
                </div>
              ) : !isAuthenticated ? (
                <div className="empty-state">
                  <p className="empty-title">
                    Sign in to save items to your wishlist!
                  </p>
                  <button className="cta-continue" onClick={() => navigate('/account')}>SIGN IN</button>
                </div>
              ) : items.length === 0 ? (
                <div className="empty-state">
                  <p className="empty-title">
                    Saved items allows you to keep track of all of your favorites and easily add them to your bag!
                  </p>
                  <button className="cta-continue" onClick={() => navigate('/')}>CONTINUE SHOPPING</button>
                </div>
              ) : (
                <div className="wishlist-items">
                  {items.map((item) => (
                    <div className="wishlist-item" key={`${item.listId}-${item.productVariantId}`}>
                      <div className="wishlist-item-image">
                        {item.imageUrl ? (
                          <img src={item.imageUrl} alt={item.productName || 'Product'} />
                        ) : (
                          <div className="placeholder-image">No Image</div>
                        )}
                      </div>
                      <div className="wishlist-item-details">
                        <h4 className="wishlist-item-name">{item.productName || 'Product'}</h4>
                        {item.unitPrice && (
                          <p className="wishlist-item-price">${item.unitPrice.toFixed(2)}</p>
                        )}
                        <div className="wishlist-item-actions">
                          <button 
                            className="add-to-bag-btn"
                            onClick={() => handleAddToBag(item)}
                          >
                            Add to Bag
                          </button>
                          <button 
                            className="remove-btn"
                            onClick={() => handleRemoveItem(item.listId, item.productVariantId)}
                          >
                            Remove
                          </button>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </>
        )}
      </aside>
    </div>
  );
}
