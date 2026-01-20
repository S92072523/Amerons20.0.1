import React from "react";
import "./SortDropdown.css";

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

export default function SortDropdown({ openSort, setOpenSort, selectedSort, setSelectedSort }) {
  const sortOptions = [
    "Featured",
    "Name: A - Z",
    "Name: Z - A",
    "Price: Low to High",
    "Price: High to Low",
  ];

  return (
    <div className="sort-wrapper">
      <p className="sort-label">Sort by</p>

      <button
        type="button"
        className={`sort-btn ${openSort ? "active" : ""}`}
        onClick={() => setOpenSort(!openSort)}
      >
        {selectedSort} <ChevronDown />
      </button>

      {openSort && (
        <div className="sort-dropdown">
          {sortOptions.map((option) => {
            const isSelected = selectedSort === option;
            return (
              <button
                key={option}
                className={`sort-option ${isSelected ? "selected" : ""}`}
                onClick={() => {
                  setSelectedSort(option);
                  setOpenSort(false);
                }}
              >
                {option}
              </button>
            );
          })}
        </div>
      )}
    </div>
  );
}
