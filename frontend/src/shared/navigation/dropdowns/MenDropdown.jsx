import React from "react";
import "bootstrap/dist/css/bootstrap.min.css";
import DesignImage from "../../../images/designDropdown.jpg";
import useNavigationData from "../useNavigationData";
import "./MenDropdown.css";

function MenDropdown() {
  const { columns: deptCols = [] } = useNavigationData("men");

  return (
    <div className="bg-white py-5 men-dropdown-root">
      {/* Outer Wrapper */}
      <div className="men-dropdown-inner">
        {deptCols.map((col, idx) => (
            <div key={idx} className={"men-dropdown-col " + (idx === 0 ? 'first' : '')}>
              <h6 className="fw-bold text-uppercase mb-3 men-dropdown-title">
                {col.title}
              </h6>
              <ul className="list-unstyled lh-lg men-dropdown-list">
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
                                <a href={href} className="text-decoration-none" style={baseTextStyle}>{name}</a>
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
                      <a href={href} className="text-decoration-none men-dropdown-link">
                        {name}
                      </a>
                    </li>
                  );
                })}
              </ul>
            </div>
        ))}

        {/* ===== Image Section ===== */}
        <div className="men-dropdown-images">
          <div className="men-dropdown-image-container">
            <div className="rounded overflow-hidden mb-4 men-dropdown-image-box" style={{ width: '100%', maxWidth: '420px' }}>
              <img src={DesignImage} alt="Design Inspiration" className="img-fluid w-100 h-100" />
            </div>

            <a href="#" className="fw-semibold text-uppercase small text-decoration-none men-dropdown-link">
              Let's Create Something Together
            </a>
          </div>
        </div>
      </div>
    </div>
  );
}

export default MenDropdown;
