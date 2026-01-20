import React from "react";
import "bootstrap/dist/css/bootstrap.min.css";
import diningImage from "../../../images/dining.jpg";
import useNavigationData from "../useNavigationData";
import "./FreshDropdown.css";

function FreshDropdown() {
  const { columns: deptCols = [] } = useNavigationData("fresh");

  return (
    <div className="bg-white py-5 fresh-dropdown-root">
      {/* Main Wrapper */}
      <div className="fresh-dropdown-inner">
        {deptCols.map((col, idx) => (
            <div key={idx} className={"fresh-dropdown-col " + (idx === 0 ? 'first' : '')}>
              <h6 className="fw-bold text-uppercase mb-3 fresh-dropdown-title">
                {col.title}
              </h6>
              <ul className="list-unstyled lh-lg small fresh-dropdown-list">
                {col.items.map((it, i) => {
                  const name = typeof it === 'string' ? it : (it.name || it.Name || '');
                  const slug = typeof it === 'string' ? null : (it.slug || it.Slug || null);
                  const href = slug ? `/categories/${slug}` : '#';
                  return (
                    <li key={i}>
                      <a href={href} className="text-decoration-none fresh-dropdown-link">
                        {name}
                      </a>
                    </li>
                  );
                })}
              </ul>
            </div>
        ))}

        {/* ===== Image Column ===== */}
        <div className="fresh-dropdown-images">
          <div className="fresh-dropdown-image-container">
            <div className="rounded overflow-hidden mb-3 fresh-dropdown-image-box">
              <img src={diningImage} alt="Dining Room" className="img-fluid w-100 h-100" />
            </div>
            <a href="#" className="fw-semibold text-uppercase small text-decoration-none fresh-dropdown-link">Shop Dining Tables</a>
          </div>
        </div>
      </div>
    </div>
  );
}

export default FreshDropdown;
