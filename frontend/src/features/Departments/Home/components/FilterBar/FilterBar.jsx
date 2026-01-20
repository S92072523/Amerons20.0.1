import React, { useEffect, useRef } from "react";
import "./FilterBar.css";
import FilterDropdown from "./components/FilterDropdown/FilterDropdown";
import SortDropdown from "./components/SortDropdown/SortDropdown";

export default function FilterBar({
  filters,
  extraFilters,
  openFilter,
  setOpenFilter,
  openSort,
  setOpenSort,
  selectedSort,
  setSelectedSort,
  showExtraFilters,
  setShowExtraFilters,
  totalProducts,
  filterOptions = {},
  selectedFilters = {},
  onToggleFilterValue,
  filterCounts = {},
}) {
  const barRef = useRef(null);

  const toggleFilter = (filter) => {
    setOpenFilter(openFilter === filter ? null : filter);
    setOpenSort(false);
  };

  useEffect(() => {
    const handleClickOutside = (event) => {
      if (barRef.current && !barRef.current.contains(event.target)) {
        setOpenFilter(null);
        setOpenSort(false);
      }
    };

    document.addEventListener("mousedown", handleClickOutside);
    return () => document.removeEventListener("mousedown", handleClickOutside);
  }, [setOpenFilter, setOpenSort]);

  return (
    <div className="filter-bar" ref={barRef}>
      <div className="filter-actions">
        {filters.map((f) => (
          <FilterDropdown
            key={f}
            filter={f}
            openFilter={openFilter}
            toggleFilter={toggleFilter}
            options={filterOptions[f] || []}
            selectedValues={selectedFilters[f] || []}
            onToggleValue={onToggleFilterValue}
            optionCounts={filterCounts[f] || {}}
          />
        ))}

        {showExtraFilters &&
          extraFilters.map((f) => (
            <FilterDropdown
              key={f}
              filter={f}
              openFilter={openFilter}
              toggleFilter={toggleFilter}
              options={filterOptions[f] || []}
              selectedValues={selectedFilters[f] || []}
              onToggleValue={onToggleFilterValue}
              optionCounts={filterCounts[f] || {}}
            />
          ))}

        {showExtraFilters ? (
          <button
            className="btn btn-sm btn-outline-secondary pill-btn"
            onClick={() => setShowExtraFilters(false)}
          >
            Show Less
          </button>
        ) : (
          <button
            className="btn border-0 fw-semibold small more-filters-btn"
            onClick={() => setShowExtraFilters(true)}
          >
            More Filters +
          </button>
        )}
      </div>

      <div className="filter-meta">
        <span className="pieces-count">{totalProducts} pieces</span>
        <SortDropdown
          openSort={openSort}
          setOpenSort={setOpenSort}
          selectedSort={selectedSort}
          setSelectedSort={setSelectedSort}
        />
      </div>
    </div>
  );
}
