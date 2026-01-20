import React from "react";
import "./SharedFilterDropdown.css";

const ChevronDown = ({ size = 12 }) => (
  <svg
    xmlns="http://www.w3.org/2000/svg"
    width={size}
    height={size}
    viewBox="0 0 24 24"
    fill="none"
    stroke="currentColor"
    strokeWidth="1.5"
    strokeLinecap="round"
    strokeLinejoin="round"
    className="chevron"
  >
    <polyline points="6 9 12 15 18 9" />
  </svg>
);

export default function SharedFilterDropdown({ 
  filter, 
  openFilter, 
  toggleFilter, 
  options = [], 
  selectedValues = [], 
  onToggleValue 
}) {
  const isOpen = openFilter === filter;
  const normalizedFilter = filter.toLowerCase().replace(/\s+/g, "-");

  const handleCheckboxChange = (value) => {
    if (onToggleValue) {
      onToggleValue(filter, value);
    }
  };

  return (
    <div className="filter-dropdown-wrapper position-relative">
      <button
        className={`btn bg-transparent border-0 p-0 fw-semibold small filter-btn ${isOpen ? "active" : ""}`}
        onClick={() => toggleFilter(filter)}
        aria-expanded={isOpen}
        type="button"
      >
        {filter} <ChevronDown />
      </button>

      {isOpen && (
        <div className="filter-dropdown shadow-sm p-3 bg-white rounded-3">
          <p className="mb-2 small fw-semibold">Filter by {filter}</p>
          {options.length === 0 ? (
            <p className="small text-muted">No options available</p>
          ) : (
            options.map((option, idx) => {
              const optionId = `${normalizedFilter}-${idx}`;
              const isChecked = selectedValues.includes(option);
              
              return (
                <div className="form-check" key={optionId}>
                  <input 
                    className="form-check-input" 
                    type="checkbox" 
                    id={optionId}
                    checked={isChecked}
                    onChange={() => handleCheckboxChange(option)}
                  />
                  <label className="form-check-label small" htmlFor={optionId}>
                    {option}
                  </label>
                </div>
              );
            })
          )}
        </div>
      )}
    </div>
  );
}
