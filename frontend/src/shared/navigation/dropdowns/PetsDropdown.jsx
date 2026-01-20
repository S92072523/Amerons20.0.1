import React from "react";
import "bootstrap/dist/css/bootstrap.min.css";
import sale1 from "../../../images/sale1.jpg";
import sale2 from "../../../images/sale2.jpg";
import useNavigationData from "../useNavigationData";
import "./PetsDropdown.css";

function PetsDropdown() {
  const { columns: deptCols = [] } = useNavigationData("pets");

  return (
    <div className="bg-white py-5 pets-dropdown-root">
      {/* Outer Wrapper */}
      <div className="pets-dropdown-inner">
        {deptCols.map((col, idx) => (
            <div key={idx} className={"pets-dropdown-col " + (idx === 0 ? 'first' : '')}>
              <h6 className="fw-bold text-uppercase mb-3 pets-dropdown-title">
                {col.title}
              </h6>
              <ul className="list-unstyled lh-lg pets-dropdown-list">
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
                                <a href={href} className="text-decoration-none pets-dropdown-link">{name}</a>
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
                      <a href={href} className="text-decoration-none pets-dropdown-link">
                        {name}
                      </a>
                    </li>
                  );
                })}
              </ul>
            </div>
        ))}

        {/* ===== Image Section ===== */}
        <div className="pets-dropdown-images">
          <div className="rounded overflow-hidden mb-4 pets-dropdown-image-box">
            <img src={sale1} alt="Sale Item 1" className="img-fluid w-100 h-100" />
          </div>

          <div className="rounded overflow-hidden mb-4 pets-dropdown-image-box">
            <img src={sale2} alt="Sale Item 2" className="img-fluid w-100 h-100" />
          </div>

          <a href="/sale" className="fw-semibold text-uppercase small text-decoration-none pets-dropdown-link">Explore Ongoing Sales</a>
        </div>
      </div>
    </div>
  );
}

export default PetsDropdown;
