import React from "react";
import "bootstrap/dist/css/bootstrap.min.css";
import office1 from "../../../images/office1.jpg";
import office2 from "../../../images/office2.jpg";
import useNavigationData from "../useNavigationData";
import "./KidsDropdown.css";

function KidsDropdown() {
  const { columns: deptCols = [] } = useNavigationData("kids");

  return (
    <div className="bg-white py-5 kids-dropdown-root">
      {/* Outer Wrapper */}
      <div className="kids-dropdown-inner">
        {deptCols.map((col, idx) => (
            <div key={idx} className={"kids-dropdown-col " + (idx === 0 ? 'first' : '')}>
              <h6 className="fw-bold text-uppercase mb-3 kids-dropdown-title">
                {col.title}
              </h6>
              <ul className="list-unstyled lh-lg kids-dropdown-list">
                {col.items.map((it, i) => {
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
                                <a href={href} className="text-decoration-none kids-dropdown-link">{name}</a>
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
                      <a href={href} className="text-decoration-none kids-dropdown-link">
                        {name}
                      </a>
                    </li>
                  );
                })}
              </ul>
            </div>
        ))}

        {/* ===== Image Section ===== */}
        <div className="kids-dropdown-images">
          <div className="rounded overflow-hidden mb-4 kids-dropdown-image-box" style={{ height: 200, width: '100%', maxWidth: 420 }}>
            <img src={office1} alt="Office Design 1" className="img-fluid w-100 h-100" />
          </div>

          <div className="rounded overflow-hidden mb-4 kids-dropdown-image-box" style={{ height: 200, width: '100%', maxWidth: 420 }}>
            <img src={office2} alt="Office Design 2" className="img-fluid w-100 h-100" />
          </div>

          <a href="/office" className="fw-semibold text-uppercase small text-decoration-none kids-dropdown-link">Explore Modern Office</a>
        </div>
      </div>
    </div>
  );
}

export default KidsDropdown;
