import React from "react";
import "bootstrap/dist/css/bootstrap.min.css";
import bedroomImage from "../../../images/bedroom.jpg";
import useNavigationData from "../useNavigationData";
import "./HomeDropdown.css";

function HomeDropdown() {
  // typography moved to HomeDropdown.css
  const { columns: deptCols = [] } = useNavigationData("home");

  return (
    <div className="bg-white py-5 home-dropdown-root">
      {/* Main Wrapper */}
      <div className="home-dropdown-inner">
        {deptCols.map((col, idx) => (
            <div key={idx} className={"home-dropdown-col " + (idx === 0 ? 'first' : '')}>
              <h6 className="fw-bold text-uppercase mb-3 home-dropdown-title">
                {col.title}
              </h6>
              <ul className="list-unstyled lh-lg small home-dropdown-list">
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
                                  <a href={href} className="text-decoration-none home-dropdown-link">{name}</a>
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
                          <a href={href} className="text-decoration-none home-dropdown-link">{name}</a>
                        </li>
                    );
                  })}
              </ul>
            </div>
        ))}

        {/* Image Column */}
        <div className="home-dropdown-images">
          <div className="home-dropdown-image-container">
            <div className="rounded overflow-hidden mb-3 home-dropdown-image-box">
              <img src={bedroomImage} alt="Bedroom" className="img-fluid w-100 h-100" />
            </div>
            <a href="#" className="fw-semibold text-uppercase small text-decoration-none home-dropdown-link">Shop Beds</a>
          </div>
        </div>
      </div>
    </div>
  );
}

export default HomeDropdown;
