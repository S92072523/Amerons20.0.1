import React from "react";
import "bootstrap/dist/css/bootstrap.min.css";
import categories from "../categories.json";

function BusinessDropdown() {
  const baseTextStyle = {
    fontFamily: '"GT America", sans-serif',
    fontStyle: "normal",
    fontWeight: 400,
    import useNavigationData from "../useNavigationData";
    lineHeight: "14px",
    color: "#1e372f",
    textAlign: "left",
  };

  return (
    <div
      className="bg-white py-5"
      style={{
        width: "100vw",
        margin: 0,
      const { columns: deptCols = [] } = useNavigationData("business");
        padding: 0,
      }}
    >
      <div
        className="d-flex justify-content-between align-items-start flex-wrap"
        style={{
          width: "100%",
          padding: "0 50px",
          boxSizing: "border-box",
        }}
      >
        {(() => {
          const dept = categories.business || { columns: [] };
          return dept.columns.map((col, idx) => (
            <div key={idx} style={{ flex: 1, minWidth: "300px" }}>
              <h6 className="fw-bold text-uppercase mb-3" style={baseTextStyle}>
                {col.title}
              </h6>
            {deptCols.map((col, idx) => (
                <div key={idx} style={{ flex: 1, minWidth: idx === 0 ? "350px" : "250px" }}>
                  <h6 className="fw-bold text-uppercase mb-3" style={baseTextStyle}>
                    {col.title}
                  </h6>
                  <ul className="list-unstyled lh-lg small" style={baseTextStyle}>
                    {col.items.map((it, i) => {
                      const name = typeof it === 'string' ? it : (it.name || it.Name || '');
                      const slug = typeof it === 'string' ? null : (it.slug || it.Slug || null);
                      const href = slug ? `/categories/${slug}` : '#';
                      return (
                        <li key={i}>
                          <a href={href} className="text-decoration-none" style={baseTextStyle}>
                            {name}
                          </a>
                        </li>
                      );
                    })}
                  </ul>
                </div>
            ))}
