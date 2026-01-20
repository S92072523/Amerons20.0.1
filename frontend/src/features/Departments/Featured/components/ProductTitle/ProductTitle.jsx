import React from "react";
import "./ProductTitle.css";

export default function ProductTitle({ title = "Featured Collections" }) {
  return (
    <header className="tabletop-header">
      <h1 className="tabletop-heading">{title}</h1>
      <div className="tabletop-divider" />
    </header>
  );
}
