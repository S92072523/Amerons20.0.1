import React from "react";
import { Link } from "react-router-dom";
import "./NavbarLogo.css";

const NavbarLogo = () => (
  <div className="navbar-center">
    <h1 className="logo">
      <Link to="/">AMERONS</Link>
    </h1>
  </div>
);

export default NavbarLogo;
