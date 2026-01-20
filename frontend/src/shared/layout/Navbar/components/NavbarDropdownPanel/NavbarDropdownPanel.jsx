import React from "react";
import "./NavbarDropdownPanel.css";

import GroceryDropdown from "../../../../navigation/dropdowns/GroceryDropdown";
import HomeDropdown from "../../../../navigation/dropdowns/HomeDropdown";
import BeautyDropdown from "../../../../navigation/dropdowns/BeautyDropdown";
import MenDropdown from "../../../../navigation/dropdowns/MenDropdown";
import FreshDropdown from "../../../../navigation/dropdowns/FreshDropdown";
import WomenDropdown from "../../../../navigation/dropdowns/WomenDropdown";
import FeaturedDropdown from "../../../../navigation/dropdowns/FeaturedDropdown";
import KidsDropdown from "../../../../navigation/dropdowns/KidsDropdown";
import StationeryDropdown from "../../../../navigation/dropdowns/StationeryDropdown";
import JewelryDropdown from "../../../../navigation/dropdowns/JewelryDropdown";
import PetsDropdown from "../../../../navigation/dropdowns/PetsDropdown";

const dropdownMap = {
  featured: FeaturedDropdown,
  fresh: FreshDropdown,
  home: HomeDropdown,
  grocery: GroceryDropdown,
  women: WomenDropdown,
  beauty: BeautyDropdown,
  jewelry: JewelryDropdown,
  stationery: StationeryDropdown,
  kids: KidsDropdown,
  pets: PetsDropdown,
  men: MenDropdown, 
  
};

const NavbarDropdownPanel = ({ activeDropdown, onMouseEnter, onMouseLeave }) => {
  if (!activeDropdown) {
    return null;
  }

  const DropdownComponent = dropdownMap[activeDropdown];
  if (!DropdownComponent) {
    return null;
  }

  return (
    <div
      className="dropdown-content"
      onMouseEnter={() => onMouseEnter(activeDropdown)}
      onMouseLeave={onMouseLeave}
    >
      <DropdownComponent />
    </div>
  );
};

export default NavbarDropdownPanel;
