import React from "react";
import "bootstrap/dist/css/bootstrap.min.css";
import decor1 from "../../../images/decor1.jpg";
import useNavigationData from "../useNavigationData";
import "./BeautyDropdown.css";

function BeautyDropdown() {
  const { columns: deptCols = [] } = useNavigationData("beauty");

  return (
    <div className="bg-white py-5 beauty-dropdown-root">
      {/* Outer Wrapper */}
      <div className="beauty-dropdown-inner">
        {deptCols.map((col, idx) => (
            <div key={idx} className={"beauty-dropdown-col " + (idx === 0 ? 'first' : '')}>
              <h6 className="fw-bold text-uppercase mb-3 beauty-dropdown-title">
                {col.title}
              </h6>
              <ul className="list-unstyled lh-lg beauty-dropdown-list">
                {col.items.map((it, i) => {
                  const name = typeof it === 'string' ? it : (it.name || it.Name || '');
                  const slug = typeof it === 'string' ? null : (it.slug || it.Slug || null);
                  const href = slug ? `/categories/${slug}` : '#';
                  return (
                    <li key={i}>
                      <a href={href} className="text-decoration-none beauty-dropdown-link">
                        {name}
                      </a>
                    </li>
                  );
                })}
              </ul>
            </div>
        ))}

        {/* ===== Image Section ===== */}
        <div className="beauty-dropdown-images">
          <div className="beauty-dropdown-image-container">
            <div className="rounded overflow-hidden mb-3 beauty-dropdown-image-box">
              <img src={decor1} alt="Home Decor" className="img-fluid w-100 h-100" />
            </div>
            <a href="/decor" className="fw-semibold text-uppercase small text-decoration-none beauty-dropdown-link">Shop Home Decor</a>
          </div>
        </div>
      </div>
    </div>
  );
}

export default BeautyDropdown;
