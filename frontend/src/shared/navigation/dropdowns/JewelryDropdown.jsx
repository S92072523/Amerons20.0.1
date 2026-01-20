import React from "react";
import "bootstrap/dist/css/bootstrap.min.css";
import rugImage from "../../../images/popup1.jpg";
import useNavigationData from "../useNavigationData";
import "./JewelryDropdown.css";

function JewelryDropdown() {
  const { columns: deptCols = [] } = useNavigationData("jewelry");

  return (
    <div className="bg-white py-5 jewelry-dropdown-root">
      {/* Outer Wrapper */}
      <div className="jewelry-dropdown-inner">
        {deptCols.map((col, idx) => (
            <div key={idx} className={"jewelry-dropdown-col " + (idx === 0 ? 'first' : '')}>
              <h6 className="fw-bold text-uppercase mb-3 jewelry-dropdown-title">
                {col.title}
              </h6>
              <ul className="list-unstyled lh-lg jewelry-dropdown-list">
                {col.items.map((it, i) => {
                  // If this item is a grouped block (preserve titles), render group header + items
                  if (it && typeof it === 'object' && Array.isArray(it.items)) {
                    return (
                      <li key={`group-${i}`}>
                        <div className="fw-bold mb-1">{it.groupTitle}</div>
                        <ul className="list-unstyled mb-2">
                          {it.items.map((sub, si) => {
                            const name = typeof sub === 'string' ? sub : (sub.name || sub.Name || '');
                            const slug = typeof sub === 'string' ? null : (sub.slug || sub.Slug || null);
                            const href = slug ? `/categories/${slug}` : '#';
                            return (
                              <li key={`g-${i}-${si}`}>
                                <a href={href} className="text-decoration-none jewelry-dropdown-link">{name}</a>
                              </li>
                            );
                          })}
                        </ul>
                      </li>
                    );
                  }

                  const name = typeof it === 'string' ? it : (it.name || it.Name || '');
                  const slug = typeof it === 'string' ? null : (it.slug || it.Slug || null);
                  const href = slug ? `/categories/${slug}` : '#';
                  return (
                    <li key={i}>
                      <a href={href} className="text-decoration-none jewelry-dropdown-link">
                        {name}
                      </a>
                    </li>
                  );
                })}
              </ul>
            </div>
        ))}

        {/* ===== Image Section ===== */}
        <div className="jewelry-dropdown-images">
          <div className="rounded overflow-hidden jewelry-dropdown-image-box">
            <img src={rugImage} alt="Rug Display" className="img-fluid w-100 h-100" />
          </div>
          <a href="/rugs" className="fw-semibold text-uppercase small text-decoration-none jewelry-dropdown-link">Shop Area Rugs</a>
        </div>
      </div>
    </div>
  );
}

export default JewelryDropdown;
