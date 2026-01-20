import React from "react";
import "./ProductGrid.css";
import ProductCard from "./components/ProductCard/ProductCard";

export default function ProductGrid({ products }) {
  return (
    <div className="row g-4">
      {products.map((product) => (
        <div className="col-lg-4 col-md-6 col-sm-6" key={product.id}>
          <ProductCard product={product} />
        </div>
      ))}
    </div>
  );
}
