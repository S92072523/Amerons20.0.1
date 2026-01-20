// ProductGalleryView.jsx - Gallery view for products and variants with images
import { useState, useEffect, useCallback } from 'react';
import { HiOutlineArrowLeft, HiOutlinePhotograph, HiOutlineX } from 'react-icons/hi';
import './ProductGalleryView.css';

// API base URL for fetching data
const API_BASE = import.meta.env.VITE_API_BASE_URL || '';

// Image server URL - can be different from API server
// In future, set VITE_IMAGE_SERVER_URL in .env to point to your image hosting server
// Example: VITE_IMAGE_SERVER_URL=https://images.yourserver.com
const IMAGE_SERVER = import.meta.env.VITE_IMAGE_SERVER_URL || API_BASE;

/**
 * Resolves an image URL to its full path
 * - If URL starts with http/https, returns as-is (already absolute)
 * - Otherwise, prepends the IMAGE_SERVER base URL
 * - Returns null for invalid/placeholder URLs
 */
const resolveImageUrl = (url) => {
  if (!url) return null;
  
  // Skip invalid/placeholder URLs
  const invalidPatterns = ['/image/collection', '/image/', 'placeholder', 'example.com'];
  const lowerUrl = url.toLowerCase();
  if (invalidPatterns.some(pattern => lowerUrl.includes(pattern) && !lowerUrl.includes('/uploads/'))) {
    return null;
  }
  
  // Check if it's a valid image path (should contain file extension or uploads folder)
  const hasValidPath = url.includes('.') || url.includes('/uploads/');
  if (!hasValidPath && !url.startsWith('http')) {
    return null;
  }
  
  if (url.startsWith('http://') || url.startsWith('https://')) return url;
  return `${IMAGE_SERVER}${url.startsWith('/') ? '' : '/'}${url}`;
};

/**
 * ProductGalleryView Component
 * Shows products in a gallery view with images, and clicking a product shows its variants
 * @param {function} onClose - Callback to close the gallery
 * @param {string} sectionType - 'products' or 'product-variants'
 */
const ProductGalleryView = ({ onClose, sectionType = 'products' }) => {
  const [products, setProducts] = useState([]);
  const [productMedia, setProductMedia] = useState([]);
  const [variants, setVariants] = useState([]);
  const [categories, setCategories] = useState([]);
  const [departments, setDepartments] = useState([]);
  const [selectedProduct, setSelectedProduct] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  
  // If opened from product-variants section, show all variants directly
  const showVariantsDirectly = sectionType === 'product-variants';

  // Fetch products, variants, media, categories and departments
  useEffect(() => {
    const fetchData = async () => {
      setLoading(true);
      setError(null);
      try {
        const [productsRes, mediaRes, variantsRes, categoriesRes, departmentsRes] = await Promise.all([
          fetch(`${API_BASE}/api/products`),
          fetch(`${API_BASE}/api/product-media`),
          fetch(`${API_BASE}/api/product-variants`),
          fetch(`${API_BASE}/api/categories`),
          fetch(`${API_BASE}/api/departments-catalog`),
        ]);

        if (!productsRes.ok || !mediaRes.ok || !variantsRes.ok) {
          throw new Error('Failed to fetch data');
        }

        const [productsData, mediaData, variantsData, categoriesData, departmentsData] = await Promise.all([
          productsRes.json(),
          mediaRes.json(),
          variantsRes.json(),
          categoriesRes.ok ? categoriesRes.json() : { rows: [] },
          departmentsRes.ok ? departmentsRes.json() : { rows: [] },
        ]);

        // Extract rows array from API response
        const productsRows = productsData.rows || productsData || [];
        const mediaRows = mediaData.rows || mediaData || [];
        const variantsRows = variantsData.rows || variantsData || [];
        const categoriesRows = categoriesData.rows || categoriesData || [];
        const departmentsRows = departmentsData.rows || departmentsData || [];

        // Filter to ensure we only have valid objects with required IDs
        const validProducts = Array.isArray(productsRows) 
          ? productsRows.filter(p => p && (p.productId || p.ProductId))
          : [];
        const validMedia = Array.isArray(mediaRows)
          ? mediaRows.filter(m => m && (m.productMediaId || m.ProductMediaId))
          : [];
        const validVariants = Array.isArray(variantsRows)
          ? variantsRows.filter(v => v && (v.productVariantId || v.ProductVariantId))
          : [];

        setProducts(validProducts);
        setProductMedia(validMedia);
        setVariants(validVariants);
        setCategories(categoriesRows);
        setDepartments(departmentsRows);
      } catch (err) {
        console.error('Gallery fetch error:', err);
        setError(err.message);
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, []);

  // Get department name for a product (via category)
  const getDepartmentName = useCallback((categoryId) => {
    if (!categoryId) return null;
    const category = categories.find(c => 
      (c.categoryId || c.CategoryId) === categoryId
    );
    if (!category) return null;
    
    const deptId = category.departmentId || category.DepartmentId;
    if (!deptId) return category.departmentName || category.DepartmentName || null;
    
    const dept = departments.find(d => 
      (d.departmentId || d.DepartmentId) === deptId
    );
    return dept?.name || dept?.Name || category.departmentName || category.DepartmentName || null;
  }, [categories, departments]);

  const extractProductMeta = useCallback((product) => {
    if (!product) return {};
    const categoryId = product.categoryId || product.CategoryId;
    return {
      productId: product.productId || product.ProductId,
      productName: product.name || product.Name || 'Unnamed Product',
      categoryId,
      categoryName: product.categoryName || product.CategoryName || null,
      productTypeName: product.productTypeName || product.ProductTypeName || null,
      departmentName: getDepartmentName(categoryId),
    };
  }, [getDepartmentName]);

  const getProductMetadata = useCallback((productId) => {
    if (!productId) return {};
    const product = products.find(p => (p.productId || p.ProductId) === productId);
    return extractProductMeta(product);
  }, [products, extractProductMeta]);

  const renderBadgeOverlays = (meta = {}, fallbackName = null) => {
    const { departmentName, productTypeName, categoryName, productName } = meta || {};
    const resolvedName = productName || fallbackName;

    return (
      <>
        {(departmentName || productTypeName || categoryName) && (
          <div className="product-gallery__badge-stack">
            {departmentName && (
              <span className="product-gallery__badge product-gallery__department">{departmentName}</span>
            )}
            {productTypeName && (
              <span className="product-gallery__badge product-gallery__product-type">{productTypeName}</span>
            )}
            {categoryName && (
              <span className="product-gallery__badge product-gallery__category">{categoryName}</span>
            )}
          </div>
        )}
        {resolvedName && (
          <span className="product-gallery__name-badge">{resolvedName}</span>
        )}
      </>
    );
  };

  // Get primary image for a product (falls back to first variant image if no product image)
  const getProductImage = useCallback((productId) => {
    // First try to find product-level image
    let media = productMedia.find(m => 
      (m.productId === productId || m.ProductId === productId) && 
      !m.productVariantId && !m.ProductVariantId &&
      (m.mediaType === 'IMAGE' || m.MediaType === 'IMAGE')
    );
    
    // If no product image, find any variant image for this product
    if (!media) {
      media = productMedia.find(m => 
        (m.productId === productId || m.ProductId === productId) &&
        (m.mediaType === 'IMAGE' || m.MediaType === 'IMAGE')
      );
    }
    
    if (media) {
      const url = media.url || media.Url;
      return resolveImageUrl(url);
    }
    return null;
  }, [productMedia]);

  // Get image for a variant
  const getVariantImage = useCallback((productId, variantId) => {
    // First try to find variant-specific image
    let media = productMedia.find(m => 
      (m.productVariantId === variantId || m.ProductVariantId === variantId) &&
      (m.mediaType === 'IMAGE' || m.MediaType === 'IMAGE')
    );
    
    // Fall back to product image
    if (!media) {
      media = productMedia.find(m => 
        (m.productId === productId || m.ProductId === productId) && 
        !m.productVariantId && !m.ProductVariantId &&
        (m.mediaType === 'IMAGE' || m.MediaType === 'IMAGE')
      );
    }
    
    if (media) {
      const url = media.url || media.Url;
      return resolveImageUrl(url);
    }
    return null;
  }, [productMedia]);

  // Get variants for a product
  const getProductVariants = useCallback((productId) => {
    return variants.filter(v => 
      v.productId === productId || v.ProductId === productId
    );
  }, [variants]);

  // Handle product click
  const handleProductClick = (product) => {
    setSelectedProduct(product);
  };

  // Handle back button
  const handleBack = () => {
    setSelectedProduct(null);
  };

  // Render loading state
  if (loading) {
    return (
      <div className="product-gallery">
        <div className="product-gallery__header">
          <h2>Product Gallery</h2>
          <button className="product-gallery__close" onClick={onClose}>
            <HiOutlineX />
          </button>
        </div>
        <div className="product-gallery__loading">
          <div className="product-gallery__spinner"></div>
          <p>Loading products...</p>
        </div>
      </div>
    );
  }

  // Render error state
  if (error) {
    return (
      <div className="product-gallery">
        <div className="product-gallery__header">
          <h2>Product Gallery</h2>
          <button className="product-gallery__close" onClick={onClose}>
            <HiOutlineX />
          </button>
        </div>
        <div className="product-gallery__error">
          <p>Error: {error}</p>
          <button onClick={() => window.location.reload()}>Retry</button>
        </div>
      </div>
    );
  }

  // Render variant gallery for selected product
  if (selectedProduct) {
    const productId = selectedProduct.productId || selectedProduct.ProductId;
  const productName = selectedProduct.name || selectedProduct.Name;
  const productVariants = getProductVariants(productId);
  const selectedProductMeta = extractProductMeta(selectedProduct);

    return (
      <div className="product-gallery">
        <div className="product-gallery__header">
          <button className="product-gallery__back" onClick={handleBack}>
            <HiOutlineArrowLeft />
            <span>Back to Products</span>
          </button>
          <h2>{productName} - Variants ({productVariants.length})</h2>
          <button className="product-gallery__close" onClick={onClose}>
            <HiOutlineX />
          </button>
        </div>

        {productVariants.length === 0 ? (
          <div className="product-gallery__empty">
            <HiOutlinePhotograph />
            <p>No variants found for this product</p>
          </div>
        ) : (
          <div className="product-gallery__grid">
            {productVariants.map((variant) => {
              const variantId = variant.productVariantId || variant.ProductVariantId;
              
              // Skip if no valid variant ID
              if (!variantId) return null;
              
              const variantName = variant.name || variant.Name || 'Unnamed Variant';
              const sku = variant.sku || variant.Sku || '';
              const colorName = variant.colorName || variant.ColorName;
              const colorHex = variant.colorHex || variant.ColorHex;
              const unitPrice = variant.unitPrice || variant.UnitPrice;
              const imageUrl = getVariantImage(productId, variantId);
              const overlayMeta = selectedProductMeta.productId
                ? selectedProductMeta
                : getProductMetadata(productId);

              return (
                <div key={variantId} className="product-gallery__card product-gallery__card--variant">
                  <div className="product-gallery__image-container">
                    {imageUrl ? (
                      <img 
                        src={imageUrl} 
                        alt={variantName}
                        className="product-gallery__image"
                        onError={(e) => {
                          e.target.style.display = 'none';
                          e.target.nextSibling.style.display = 'flex';
                        }}
                      />
                    ) : null}
                    <div 
                      className="product-gallery__placeholder" 
                      style={{ display: imageUrl ? 'none' : 'flex' }}
                    >
                      <HiOutlinePhotograph />
                      <span>No Image</span>
                    </div>
                    {renderBadgeOverlays(overlayMeta)}
                  </div>
                  <div className="product-gallery__info">
                    <h3 className="product-gallery__name">{variantName}</h3>
                    <p className="product-gallery__sku">SKU: {sku}</p>
                    {colorName && (
                      <div className="product-gallery__color">
                        {colorHex && (
                          <span 
                            className="product-gallery__color-swatch"
                            style={{ backgroundColor: colorHex }}
                          ></span>
                        )}
                        <span>{colorName}</span>
                      </div>
                    )}
                    {unitPrice && (
                      <p className="product-gallery__price">
                        ${Number(unitPrice).toFixed(2)}
                      </p>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </div>
    );
  }

  // Render all variants gallery (when accessed from product-variants section)
  if (showVariantsDirectly) {
    return (
      <div className="product-gallery">
        <div className="product-gallery__header">
          <h2>All Variants Gallery ({variants.length} Variants)</h2>
          <button className="product-gallery__close" onClick={onClose}>
            <HiOutlineX />
          </button>
        </div>

        {variants.length === 0 ? (
          <div className="product-gallery__empty">
            <HiOutlinePhotograph />
            <p>No variants found</p>
          </div>
        ) : (
          <div className="product-gallery__grid">
            {variants.map((variant) => {
              const variantId = variant.productVariantId || variant.ProductVariantId;
              const productId = variant.productId || variant.ProductId;
              
              // Skip if no valid variant ID
              if (!variantId) return null;
              
              const variantName = variant.name || variant.Name || 'Unnamed Variant';
              const productName = variant.productName || variant.ProductName || '';
              const sku = variant.sku || variant.Sku || '';
              const colorName = variant.colorName || variant.ColorName;
              const colorHex = variant.colorHex || variant.ColorHex;
              const unitPrice = variant.unitPrice || variant.UnitPrice;
              const imageUrl = getVariantImage(productId, variantId);
              const overlayMeta = getProductMetadata(productId);

              return (
                <div key={variantId} className="product-gallery__card product-gallery__card--variant">
                  <div className="product-gallery__image-container">
                    {imageUrl ? (
                      <img 
                        src={imageUrl} 
                        alt={variantName}
                        className="product-gallery__image"
                        onError={(e) => {
                          e.target.style.display = 'none';
                          e.target.nextSibling.style.display = 'flex';
                        }}
                      />
                    ) : null}
                    <div 
                      className="product-gallery__placeholder" 
                      style={{ display: imageUrl ? 'none' : 'flex' }}
                    >
                      <HiOutlinePhotograph />
                      <span>No Image</span>
                    </div>
                    {renderBadgeOverlays(overlayMeta, productName)}
                  </div>
                  <div className="product-gallery__info">
                    <h3 className="product-gallery__name">{variantName}</h3>
                    {productName && <p className="product-gallery__brand">{productName}</p>}
                    <p className="product-gallery__sku">SKU: {sku}</p>
                    {colorName && (
                      <div className="product-gallery__color">
                        {colorHex && (
                          <span 
                            className="product-gallery__color-swatch"
                            style={{ backgroundColor: colorHex }}
                          ></span>
                        )}
                        <span>{colorName}</span>
                      </div>
                    )}
                    {unitPrice && (
                      <p className="product-gallery__price">
                        ${Number(unitPrice).toFixed(2)}
                      </p>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </div>
    );
  }

  // Render product gallery
  return (
    <div className="product-gallery">
      <div className="product-gallery__header">
        <h2>Product Gallery ({products.length} Products)</h2>
        <button className="product-gallery__close" onClick={onClose}>
          <HiOutlineX />
        </button>
      </div>

      {products.length === 0 ? (
        <div className="product-gallery__empty">
          <HiOutlinePhotograph />
          <p>No products found</p>
        </div>
      ) : (
        <div className="product-gallery__grid">
          {products.map((product) => {
            const productId = product.productId || product.ProductId;
            
            // Skip if no valid product ID
            if (!productId) return null;
            
            const productMeta = extractProductMeta(product);
            const { productName } = productMeta;
            const imageUrl = getProductImage(productId);
            const variantCount = getProductVariants(productId).length;

            return (
              <div 
                key={productId} 
                className="product-gallery__card"
                onClick={() => handleProductClick(product)}
              >
                <div className="product-gallery__image-container">
                  {imageUrl ? (
                    <img 
                      src={imageUrl} 
                      alt={productName}
                      className="product-gallery__image"
                      onError={(e) => {
                        e.target.style.display = 'none';
                        e.target.nextSibling.style.display = 'flex';
                      }}
                    />
                  ) : null}
                  <div 
                    className="product-gallery__placeholder" 
                    style={{ display: imageUrl ? 'none' : 'flex' }}
                  >
                    <HiOutlinePhotograph />
                    <span>No Image</span>
                  </div>
                  {renderBadgeOverlays(productMeta)}
                  {variantCount > 0 && (
                    <span className="product-gallery__variant-badge">
                      {variantCount} variant{variantCount !== 1 ? 's' : ''}
                    </span>
                  )}
                </div>
                <div className="product-gallery__info">
                  <h3 className="product-gallery__name">{productName}</h3>
                </div>
              </div>
            );
          })}
        </div>
      )}
    </div>
  );
};

export default ProductGalleryView;
