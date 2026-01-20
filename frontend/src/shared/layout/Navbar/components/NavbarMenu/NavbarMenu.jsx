import React from "react";
import { Link } from "react-router-dom";
import "./NavbarMenu.css";

const NavbarMenu = ({
  items,
  menuOpen,
  activeDropdown,
  onMouseEnter,
  onMouseLeave,
}) => (
  <div className={`navbar-bottom ${menuOpen ? "open" : ""}`}>
    {items.map((item, index) => (
      <span
        key={`${item.name}-${index}`}
        className={`menu-item ${activeDropdown === item.dropdown ? "active" : ""}`}
        onMouseEnter={() => onMouseEnter(item.dropdown)}
        onMouseLeave={onMouseLeave}
      >
        <Link to={item.url}>{item.name}</Link>
      </span>
    ))}
  </div>
);

export default NavbarMenu;
