import React from "react";
import { Search } from "react-bootstrap-icons";
import "./NavbarSearch.css";

const NavbarSearch = ({
  searchActive,
  searchTerm,
  onActivate,
  onChange,
  onDeactivate,
}) => {
  return (
    <div className="navbar-left">
      <div className="search-container">
        {/* Left space (non-clickable) */}
        <div className="search-left-space" />
        {/* Clickable area */}
        <div
          className={`search-inner ${searchActive ? "active" : ""}`}
          onClick={onActivate}
        >
          <Search size={18} className="search-icon" />
          {searchActive ? (
            <input
              type="text"
              className="search-input"
              placeholder=""
              value={searchTerm}
              onChange={(event) => onChange(event.target.value)}
              autoFocus
              onBlur={onDeactivate}
            />
          ) : (
            <span className="search-text">SEARCH</span>
          )}
        </div>
      </div>
    </div>
  );
};

export default NavbarSearch;