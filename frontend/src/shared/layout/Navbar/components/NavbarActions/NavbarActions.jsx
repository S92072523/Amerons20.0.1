import React, { useEffect, useRef, useState } from "react";
import { useNavigate, useLocation, Link } from "react-router-dom";
import { Bag, Heart, Person, Truck, List, X } from "react-bootstrap-icons"; // Added List, X
import { getUser, logout, USER_CHANGE_EVENT } from "../../../../../utils/auth";
import "./NavbarActions.css";

const NavbarActions = ({ menuOpen, onToggleMenu }) => { // Accept props
  const navigate = useNavigate();
  const location = useLocation();
  const [user, setUser] = useState(() => getUser());
  const [accountVisible, setAccountVisible] = useState(false);
  const accountActionRef = useRef(null);
  const dropdownId = "navbar-account-dropdown";

  useEffect(() => {
    setUser(getUser());
  }, [location.pathname]);

  useEffect(() => {
    const handleUserChange = () => {
      setUser(getUser());
    };

    window.addEventListener(USER_CHANGE_EVENT, handleUserChange);
    return () => {
      window.removeEventListener(USER_CHANGE_EVENT, handleUserChange);
    };
  }, []);


  const showAccountPanel = () => {
    if (user) {
      setAccountVisible(true);
    }
  };

  const hideAccountPanel = () => {
    setAccountVisible(false);
  };

  // Close dropdown when clicking outside of the account icon or pressing Escape.
  useEffect(() => {
    if (!accountVisible) return;

    const handleOutsideClick = (event) => {
      if (
        accountActionRef.current &&
        !accountActionRef.current.contains(event.target)
      ) {
        setAccountVisible(false);
      }
    };

    const handleKeyDown = (event) => {
      if (event.key === "Escape") {
        setAccountVisible(false);
      }
    };

    document.addEventListener("pointerdown", handleOutsideClick);
    document.addEventListener("keydown", handleKeyDown);

    return () => {
      document.removeEventListener("pointerdown", handleOutsideClick);
      document.removeEventListener("keydown", handleKeyDown);
    };
  }, [accountVisible]);

  const handleSignOut = () => {
    logout();
    setUser(null);
    hideAccountPanel();
    navigate("/");
  };

  const openWishlist = () => {
    const current = location.pathname + (location.search || "");
    const sep = current.includes("?") ? "&" : "?";
    navigate(`${location.pathname}${location.search || ""}${sep}wishlistOpen=true`);
  };

  return (
    <div className="navbar-right">
      <div
        ref={accountActionRef}
        className="nav-action account-action"
        onMouseEnter={showAccountPanel}
        onMouseLeave={hideAccountPanel}
        onFocus={showAccountPanel}
        onBlur={(event) => {
          if (!event.currentTarget.contains(event.relatedTarget)) {
            hideAccountPanel();
          }
        }}
      >
        <Link
          to="/account"
          className="account-icon"
          aria-label="Account menu"
          aria-haspopup="menu"
          aria-expanded={user ? accountVisible : false}
          aria-controls={user ? dropdownId : undefined}
          onClick={() => setAccountVisible(false)}
        >
          <Person size={20} />
        </Link>
        {user && accountVisible && (
          <div
            id={dropdownId}
            className="account-dropdown"
            role="menu"
            aria-label="Account options"
          >
            <p className="account-dropdown__greeting">
              Hi, {user.firstName ? user.firstName.toUpperCase() : "FRIEND"}
            </p>
            <button
              type="button"
              className="account-dropdown__item"
              role="menuitem"
              onClick={() => navigate("/account")}
            >
              My Account
            </button>
            <button
              type="button"
              className="account-dropdown__item"
              role="menuitem"
              onClick={() =>
                navigate("/account", {
                  state: { tab: "addresses" },
                })
              }
            >
              Addresses
            </button>
            <button
              type="button"
              className="account-dropdown__item account-dropdown__sign-out"
              role="menuitem"
              onClick={handleSignOut}
            >
              Sign Out
            </button>
          </div>
        )}
      </div>
      <span className="nav-action" onClick={() => navigate("/orders")}>
        <Truck size={20} />
      </span>
      <span className="nav-action" onClick={openWishlist}>
        <Heart size={20} />
      </span>
      <span className="nav-action" onClick={() => navigate("/cart")}>
        <Bag size={20} />
      </span>

      {/* Mobile Hamburger Menu */}
      <button
        className="hamburger-btn"
        onClick={onToggleMenu}
        aria-label="Toggle menu"
      >
        {menuOpen ? <X size={24} /> : <List size={24} />}
      </button>
    </div>
  );
};

export default NavbarActions;
