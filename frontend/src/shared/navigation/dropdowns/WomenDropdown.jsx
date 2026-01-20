import React from "react";
import "bootstrap/dist/css/bootstrap.min.css";
import chandelier from "../../../images/chandelier.webp";
import pendant from "../../../images/pendant.jpg";
import useNavigationData from "../useNavigationData";
import "./WomenDropdown.css";

function WomenDropdown() {
  // styles moved to WomenDropdown.css
  const { columns: deptCols = [] } = useNavigationData("women");

  return (
    <div className="bg-white py-5 women-dropdown-root">
      {/* Wrapper */}
      <div className="women-dropdown-inner">
        {deptCols.map((col, idx) => (
            <div key={idx} className={"women-dropdown-col " + (idx === 0 ? 'first' : '')}>
              <h6 className="fw-bold text-uppercase mb-3 women-dropdown-title">
                {col.title}
              </h6>
              <ul className="list-unstyled lh-lg small women-dropdown-list">
                {col.items.map((it, i) => {
                  const name = typeof it === 'string' ? it : (it.name || it.Name || '');
                  const slug = typeof it === 'string' ? null : (it.slug || it.Slug || null);
                  const href = slug ? `/categories/${slug}` : '#';
                  return (
                    <li key={i}>
                      <a href={href} className="text-decoration-none women-dropdown-link">
                        {name}
                      </a>
                    </li>
                  );
                })}
              </ul>
            </div>
        ))}

        {/* ===== Lighting Image Section ===== */}
        <div className="women-dropdown-images">
          {/* Image 1 */}
          <div className="women-dropdown-image-container">
            <div className="rounded overflow-hidden mb-3 women-dropdown-image-box">
              <img
                src={chandelier}
                alt="Modern Chandeliers"
                className="img-fluid w-100 h-100"
              />
            </div>
            <a
              href="#"
              className="fw-semibold text-uppercase small text-decoration-none women-dropdown-link"
            >
              Modern Chandeliers
            </a>
          </div>

          {/* Image 2 */}
          <div className="women-dropdown-image-container">
            <div className="rounded overflow-hidden mb-3 women-dropdown-image-box">
              <img
                src={pendant}
                alt="Sleek Pendants"
                className="img-fluid w-100 h-100"
              />
            </div>
            <a
              href="#"
              className="fw-semibold text-uppercase small text-decoration-none women-dropdown-link"
            >
              Sleek Pendants
            </a>
          </div>
        </div>
      </div>
    </div>
  );
}

export default WomenDropdown;
