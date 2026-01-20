import React, { useState } from "react";
import { useLocation } from 'react-router-dom';
import "./Navbar.css";

import NavbarActions from "./components/NavbarActions/NavbarActions";
import NavbarDropdownPanel from "./components/NavbarDropdownPanel/NavbarDropdownPanel";
import NavbarLogo from "./components/NavbarLogo/NavbarLogo";
import NavbarMenu from "./components/NavbarMenu/NavbarMenu";
import NavbarSearch from "./components/NavbarSearch/NavbarSearch";

const menuItems = [
  { name: "FEATURED", dropdown: "featured", url: "/FeaturedCollection" },
  { name: "FRESH", dropdown: "fresh", url: "/FreshCollection" },
  { name: "HOME", dropdown: "home", url: "/HomeCollection" },
  { name: "GROCERY", dropdown: "grocery", url: "/GroceryCollection" },
  { name: "WOMEN", dropdown: "women", url: "/WomenCollection" },
  { name: "BEAUTY", dropdown: "beauty", url: "/BeautyCollection" },
  { name: "JEWELRY", dropdown: "jewelry", url: "/JewelryCollection" },
  { name: "STATIONERY", dropdown: "stationery", url: "/StationeryCollection" },
  { name: "KIDS", dropdown: "kids", url: "/KidsCollection" },
  { name: "PETS", dropdown: "pets", url: "/PetsCollection" },
  { name: "MEN", dropdown: "men", url: "/MenCollection" },
];

const Navbar = () => {
  const [menuOpen, setMenuOpen] = useState(false);
  const [activeDropdown, setActiveDropdown] = useState(null);
  const [searchActive, setSearchActive] = useState(false);
  const [searchTerm, setSearchTerm] = useState("");
  const location = useLocation();
  const showTopStrip = location && location.pathname === "/";

  const handleMouseEnter = (dropdown) => setActiveDropdown(dropdown);
  const handleMouseLeave = () => setActiveDropdown(null);

  return (
    <nav className="top-navbar">
      {showTopStrip && (
        <div className="navbar-strip d-flex justify-content-end align-items-center px-3">
          <div className="top-links">
            <span className="orders">Orders by: <a href="tel:+17163850538" className="phone">+1 716-385-0538</a></span>
            <span className="sep">|</span>
            <a href="https://wa.me/17163850538" target="_blank" rel="noreferrer" className="small-link">WhatsApp</a>
          </div>
        </div>
      )}

      <div className="navbar-top">
        <NavbarSearch
          searchActive={searchActive}
          searchTerm={searchTerm}
          onActivate={() => setSearchActive(true)}
          onChange={(value) => setSearchTerm(value)}
          onDeactivate={() => {
            if (searchTerm === "") {
              setSearchActive(false);
            }
          }}
        />
        <NavbarLogo />
        <NavbarActions
          menuOpen={menuOpen}
          onToggleMenu={() => setMenuOpen((prev) => !prev)}
        />
      </div>

      <NavbarMenu
        items={menuItems}
        menuOpen={menuOpen}
        activeDropdown={activeDropdown}
        onMouseEnter={handleMouseEnter}
        onMouseLeave={handleMouseLeave}
      />

      <NavbarDropdownPanel
        activeDropdown={activeDropdown}
        onMouseEnter={handleMouseEnter}
        onMouseLeave={handleMouseLeave}
      />
    </nav>
  );
};

export default Navbar;
