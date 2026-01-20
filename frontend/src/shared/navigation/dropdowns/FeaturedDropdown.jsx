import React from "react";
import "bootstrap/dist/css/bootstrap.min.css";
import livingImage from "../../../images/living.png";
import useNavigationData from "../useNavigationData";
import "./FeaturedDropdown.css";

function FeaturedDropdown() {
  const { columns: deptCols = [] } = useNavigationData("featured");

  return (
    <div className="bg-white py-5 featured-dropdown-root">
      {/* Main Wrapper */}
      <div className="featured-dropdown-inner">
        {deptCols.map((col, idx) => (
            <div key={idx} className={"featured-dropdown-col " + (idx === 0 ? 'first' : '')}>
              <h6 className="fw-bold text-uppercase mb-3 featured-dropdown-title">
                {col.title}
              </h6>
              <ul className="list-unstyled lh-lg small featured-dropdown-list">
                {col.items.map((it, i) => {
                  const name = typeof it === 'string' ? it : (it.name || it.Name || '');
                  const slug = typeof it === 'string' ? null : (it.slug || it.Slug || null);
                  const href = slug ? `/categories/${slug}` : '#';
                  return (
                    <li key={i}>
                      <a href={href} className="text-decoration-none featured-dropdown-link">
                        {name}
                      </a>
                    </li>
                  );
                })}
              </ul>
            </div>
        ))}

        {/* Image Column */}
        <div className="featured-dropdown-images">
          <div className="featured-dropdown-image-container">
            <div className="rounded overflow-hidden mb-3 featured-dropdown-image-box">
              <img src={livingImage} alt="Living Room" className="img-fluid w-100 h-100" />
            </div>
            <a href="#" className="fw-semibold text-uppercase small text-decoration-none featured-dropdown-link">Shop Living Room</a>
          </div>
        </div>
      </div>
    </div>
  );
}

export default FeaturedDropdown;
