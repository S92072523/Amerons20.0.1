import React, { useMemo, useState } from "react";
import { Link } from "react-router-dom";
import "./ProductCard.css";
import { resolveImageUrl } from "../../../../../../../utils/api";

export default function ProductCard({ product }) {
  const optionsLabel = product.options === 1 ? "1 OPTION" : `${product.options} OPTIONS`;
  const swatches = useMemo(
    () => (typeof product.swatches === "string" ? product.swatches.split(",").map((s) => s.trim()).filter(Boolean) : product.swatches || []),
    [product.swatches]
  );
  const swatchImages = useMemo(() => {
    if (!product.swatchImages) return {};
    if (typeof product.swatchImages === "string") {
      try {
        const parsed = JSON.parse(product.swatchImages);
        return parsed && typeof parsed === "object" ? parsed : {};
      } catch {
        return {};
      }
    }
    if (Array.isArray(product.swatchImages)) {
      // If an array is provided, map by index alongside swatches.
      return swatches.reduce((acc, color, idx) => {
        acc[color] = product.swatchImages[idx];
        return acc;
      }, {});
    }
    return product.swatchImages;
  }, [product.swatchImages, swatches]);

  const swatchHoverImages = useMemo(() => {
    if (!product.swatchHoverImages) return {};
    if (typeof product.swatchHoverImages === "string") {
      try {
        const parsed = JSON.parse(product.swatchHoverImages);
        return parsed && typeof parsed === "object" ? parsed : {};
      } catch {
        return {};
      }
    }
    if (Array.isArray(product.swatchHoverImages)) {
      return swatches.reduce((acc, color, idx) => {
        acc[color] = product.swatchHoverImages[idx];
        return acc;
      }, {});
    }
    return product.swatchHoverImages;
  }, [product.swatchHoverImages, swatches]);

  const [selectedSwatch, setSelectedSwatch] = useState(swatches[0] || null);
  const [isHovered, setIsHovered] = useState(false);
  const productUrl = `/product/${product.productId || product.id}`;
  const baseImage = product.img || resolveImageUrl(product.imageUrl);

  const mainImage = (selectedSwatch && swatchImages[selectedSwatch]) || baseImage;
  const hoverImage = selectedSwatch && swatchHoverImages[selectedSwatch];
  const displayedImage = isHovered && hoverImage ? hoverImage : mainImage;
  const resolvedImage = resolveImageUrl(displayedImage) || "";
  const badge = product.badge || (product.tags ? product.tags.split(",").map((t) => t.trim()).filter(Boolean)[0] : null);

  return (
    <div className="card product-card border-0">
      <Link to={productUrl} className="text-decoration-none">
        <div
          className="product-image overflow-hidden position-relative"
          onMouseEnter={() => setIsHovered(true)}
          onMouseLeave={() => setIsHovered(false)}
        >
          {badge && <span className="card-badge">{badge}</span>}
          <img src={resolvedImage} className="card-img-top rounded-0" alt={product.title || product.name} />
        </div>
      </Link>

      <div className="d-flex align-items-center product-meta">
        <div className="product-swatches">
          {swatches.map((color, i) => (
            <button
              key={`${product.id}-swatch-${i}`}
              type="button"
              className={`swatch ${selectedSwatch === color ? "active" : ""}`}
              style={{ backgroundColor: color }}
              onClick={() => setSelectedSwatch(color)}
              aria-label={`Select color ${color}`}
            />
          ))}
        </div>
        <span className="options-label">{optionsLabel}</span>
      </div>

      <div className="card-body px-0 pt-2 text-start">
        <h6 className="product-title mb-1">
          <Link to={productUrl} className="text-decoration-none product-title-link">
            {product.title || product.name}
          </Link>
        </h6>
        <p className="product-price mb-0">
          {product.fromPrice ? "From: " : ""}
          <span className="price-strong">{product.price}</span>
          {(product.compareAt || product.compareat || product.compareat) && (
            <span className="compare-at">{product.compareAt || product.compareat}</span>
          )}
        </p>
      </div>
    </div>
  );
}
