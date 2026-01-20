import React from "react";
import "bootstrap/dist/css/bootstrap.min.css";
import bathImage1 from "../../../images/bath1.jpg";
import bathImage2 from "../../../images/bath2.jpg";
import useNavigationData from "../useNavigationData";
import "./GroceryDropdown.css";

function GroceryDropdown() {
  const { columns: deptCols = [] } = useNavigationData("grocery");

  return (
    <div className="bg-white py-5 grocery-dropdown-root">
      {/* Main Wrapper */}
      <div className="grocery-dropdown-inner">
        {deptCols.map((col, idx) => (
            <div key={idx} className={"grocery-dropdown-col " + (idx === 0 ? 'first' : '')}>
              <h6 className="fw-bold text-uppercase mb-3 grocery-dropdown-title">
                {col.title}
              </h6>
              <ul className="list-unstyled lh-lg small grocery-dropdown-list">
                {col.items.map((it, i) => {
                  const name = typeof it === 'string' ? it : (it.name || it.Name || '');
                  const slug = typeof it === 'string' ? null : (it.slug || it.Slug || null);
                  const href = slug ? `/categories/${slug}` : '#';
                  return (
                    <li key={i}>
                      <a href={href} className="text-decoration-none grocery-dropdown-link">
                        {name}
                      </a>
                    </li>
                  );
                })}
              </ul>
            </div>
        ))}

        {/* Image Column */}
        <div className="grocery-dropdown-images">
          <div className="grocery-dropdown-image-container">
            <div className="rounded overflow-hidden mb-3 grocery-dropdown-image-box">
              <img src={bathImage1} alt="Bath Cabinets" className="img-fluid w-100 h-100" />
            </div>
            <a href="#" className="fw-semibold text-uppercase small text-decoration-none grocery-dropdown-link">Shop Bath Cabinets</a>
          </div>

          <div className="grocery-dropdown-image-container">
            <div className="rounded overflow-hidden mb-3 grocery-dropdown-image-box">
              <img src={bathImage2} alt="Bath Towels" className="img-fluid w-100 h-100" />
            </div>
            <a href="#" className="fw-semibold text-uppercase small text-decoration-none grocery-dropdown-link">Shop Towels & Linens</a>
          </div>
        </div>
      </div>
    </div>
  );
}

export default GroceryDropdown;
