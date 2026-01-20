import React, { useEffect, useMemo, useState } from "react";
import { useLocation, useNavigate } from "react-router-dom";
import GoogleLoginButton from "../../shared/components/GoogleLoginButton";
import FacebookLoginButton from "../../shared/components/FacebookLoginButton";
import { API_BASE } from "../../utils/api";
import {
  getUser,
  logout,
  requestPasswordReset,
  setAuthToken,
  setUser,
  USER_CHANGE_EVENT,
} from "../../utils/auth";
import { mergeGuestCartOnLogin } from "../../services/cartService";
import "./AccountPage.css";

const AccountPage = () => {
  const navigate = useNavigate();
  const location = useLocation();
  const infoMessage = location.state?.infoMessage;
  const [user, setUserState] = useState(
    () => getUser() || location.state?.user || null
  );
  const [addressCount, setAddressCount] = useState(0);
  const [primaryAddress, setPrimaryAddress] = useState(null);
  const [addressStatus, setAddressStatus] = useState("idle");
  const [showPassword, setShowPassword] = useState(false);
  const [showResetModal, setShowResetModal] = useState(false);
  const [resetEmail, setResetEmail] = useState("");
  const [resetMessage, setResetMessage] = useState("");
  const [editingDetails, setEditingDetails] = useState(false);
  const [editForm, setEditForm] = useState({
    firstName: "",
    lastName: "",
    email: "",
    phoneE164: "",
  });
  const [updateMessage, setUpdateMessage] = useState("");
  const [editingAddress, setEditingAddress] = useState(false);
  const [addressForm, setAddressForm] = useState({
    line1: "",
    line2: "",
    city: "",
    region: "",
    postalCode: "",
    countryCode: "",
    isBusiness: false,
    isActive: true,
  });
  const [addressMessage, setAddressMessage] = useState("");
  // Customer account fetched from backend (ensures ID comes from database)
  const [customerAccount, setCustomerAccount] = useState(null);

  const fetchCustomerAccount = async () => {
    if (!user?.customerId) {
      setCustomerAccount(null);
      return;
    }

    try {
      const res = await fetch(`${API_BASE}/api/customer-accounts/${user.customerId}`);
      if (!res.ok) {
        console.warn('Failed to fetch customer account:', res.status);
        setCustomerAccount(null);
        return;
      }
      const data = await res.json();
      setCustomerAccount(data);
    } catch (err) {
      console.error('Error fetching customer account:', err);
      setCustomerAccount(null);
    }
  };

  // Fetch when user changes
  React.useEffect(() => {
    fetchCustomerAccount();
  }, [user?.customerId]);

  useEffect(() => {
    setUserState(getUser() || location.state?.user || null);
  }, [location.state]);

  useEffect(() => {
    const handleUserChange = () => {
      setUserState(getUser());
    };

    window.addEventListener(USER_CHANGE_EVENT, handleUserChange);
    return () => {
      window.removeEventListener(USER_CHANGE_EVENT, handleUserChange);
    };
  }, []);

  useEffect(() => {
    if (!user?.customerId) {
      setAddressCount(0);
      setPrimaryAddress(null);
      return;
    }

    const controller = new AbortController();
    setAddressStatus("loading");

    const fetchAddresses = async () => {
      try {
        const res = await fetch(
          `${API_BASE}/api/customer-addresses`,
          {
            signal: controller.signal,
          }
        );
        if (!res.ok) throw new Error("Failed to load addresses");
        const data = await res.json();
        const rows = Array.isArray(data) ? data : data?.rows || [];
        const normalized = rows
          .map((row) => ({
            addressId: row.addressId ?? row.AddressId,
            customerId: row.customerId ?? row.CustomerId,
            line1: row.line1 ?? row.Line1,
            city: row.city ?? row.City,
            region: row.region ?? row.Region,
            postalCode: row.postalCode ?? row.PostalCode,
            countryCode: row.countryCode ?? row.CountryCode,
          }))
          .filter((addr) => addr.customerId);

        const userId = String(user.customerId).toLowerCase();
        const addresses = normalized.filter(
          (addr) => String(addr.customerId).toLowerCase() === userId
        );

        setAddressCount(addresses.length);

        const defaultAddressId = user.defaultAddressId || user.DefaultAddressId;
        const preferred =
          addresses.find(
            (addr) =>
              defaultAddressId &&
              String(addr.addressId).toLowerCase() ===
                String(defaultAddressId).toLowerCase()
          ) || addresses[0] || null;

        setPrimaryAddress(preferred);
      } catch (err) {
        if (err.name === "AbortError") return;
        setAddressStatus("error");
      } finally {
        setAddressStatus("idle");
      }
    };

    fetchAddresses();

    return () => controller.abort();
  }, [user?.customerId, user?.defaultAddressId, user?.DefaultAddressId]);

  const displayName = useMemo(() => {
    if (!user) return "";
    const fullName = [user.firstName, user.lastName]
      .filter(Boolean)
      .join(" ")
      .trim();
    return fullName || user.email || "My Account";
  }, [user]);

  const locationLabel = useMemo(() => {
    if (primaryAddress) {
      const cityRegion = [primaryAddress.city, primaryAddress.region]
        .filter(Boolean)
        .join(", ");
      return [
        primaryAddress.line1,
        cityRegion,
        primaryAddress.countryCode,
      ]
        .filter(Boolean)
        .join(" | ");
    }
    if (user?.defaultAddress) return user.defaultAddress;
    return "Add your address to personalize delivery options.";
  }, [primaryAddress, user?.defaultAddress]);

  const handleLogout = () => {
    logout();
    setUserState(null);
    setAddressCount(0);
    setPrimaryAddress(null);
    navigate("/account");
  };

  const handleCredentialsLogin = async (e) => {
    e.preventDefault();
    const email = e.currentTarget.querySelector("#account-email")?.value?.trim();
    const password = e.currentTarget.querySelector("#account-password")?.value;
    
    if (!email || !password) {
      alert("Please enter both email and password.");
      return;
    }
    
    try {
      const res = await fetch(
        `${API_BASE}/api/customer-accounts/sign-in`,
        {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ email, password }),
        }
      );
      if (!res.ok) {
        const err = await res.json().catch(() => ({}));
        alert(err.message || "Sign-in failed");
        return;
      }
      const data = await res.json();
      if (data.token) {
        setAuthToken(data.token);
      }
      setUser(data);
      setUserState(data);

      // Merge guest cart after successful login
      if (data.customerId) {
        try {
          await mergeGuestCartOnLogin(data.customerId);
        } catch (cartErr) {
          console.error('Failed to merge guest cart:', cartErr);
        }
      }

      navigate("/account");
    } catch (err) {
      alert("Network error");
    }
  };

  /**
   * Handles successful Google authentication.
   * Stores the JWT token and navigates to the account page.
   */
  const handleGoogleSuccess = (authResponse) => {
    setUser(authResponse);
    setUserState(authResponse);
    navigate("/account", {
      state: {
        user: {
          customerId: authResponse.customerId,
          email: authResponse.email,
          firstName: authResponse.firstName,
          lastName: authResponse.lastName,
        },
      },
    });
  };

  /**
   * Handles Google authentication error.
   */
  const handleGoogleError = (error) => {
    alert(error.message || 'Google sign-in failed');
  };

  const handleFacebookSuccess = (authResponse) => {
    setUser(authResponse);
    setUserState(authResponse);
    navigate("/account", {
      state: {
        user: {
          customerId: authResponse.customerId,
          email: authResponse.email,
          firstName: authResponse.firstName,
          lastName: authResponse.lastName,
        },
      },
    });
  };

  const handleFacebookError = (error) => {
    alert(error.message || 'Facebook sign-in failed');
  };

  const handleEditDetails = () => {
    setEditForm({
      firstName: user?.firstName || "",
      lastName: user?.lastName || "",
      email: user?.email || "",
      phoneE164: user?.phoneE164 || "",
    });
    setEditingDetails(true);
    setUpdateMessage("");
  };

  const handleCancelEdit = () => {
    setEditingDetails(false);
    setUpdateMessage("");
  };

  const handleUpdateDetails = async (e) => {
    e.preventDefault();
    
    if (!user?.customerId) return;
    
    try {
      const response = await fetch(
        `${API_BASE}/api/customer-accounts/${user.customerId}`,
        {
          method: "PUT",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({
            customerId: user.customerId,
            firstName: editForm.firstName,
            lastName: editForm.lastName,
            email: editForm.email,
            phoneE164: editForm.phoneE164,
            defaultAddressId: user.defaultAddressId,
            loyaltyTier: user.loyaltyTier,
            points: user.points || 0,
            marketingOptIn: user.marketingOptIn || false,
            isBusiness: user.isBusiness || false,
            businessName: user.businessName,
            taxRegistrationNumber: user.taxRegistrationNumber,
            createdAt: user.createdAt,
            updatedAt: new Date().toISOString(),
            isActive: user.isActive !== false,
            emailVerified: user.emailVerified || false,
            googleSubjectId: user.googleSubjectId,
            facebookUserId: user.facebookUserId,
            lastLoginAt: user.lastLoginAt,
            failedLoginCount: user.failedLoginCount || 0,
            lockoutUntil: user.lockoutUntil,
          }),
        }
      );

      if (!response.ok) {
        throw new Error("Failed to update account details");
      }

      const updatedData = await response.json();
      
      // Update local state
      const updatedUser = {
        ...user,
        firstName: updatedData.firstName,
        lastName: updatedData.lastName,
        email: updatedData.email,
        phoneE164: updatedData.phoneE164,
      };
      
      setUser(updatedUser);
      setUserState(updatedUser);
      setEditingDetails(false);
      setUpdateMessage("Account details updated successfully!");
      // Refresh the persisted account info from the database
      fetchCustomerAccount();
      
      setTimeout(() => setUpdateMessage(""), 3000);
    } catch (error) {
      console.error("Error updating account:", error);
      setUpdateMessage("Failed to update account details. Please try again.");
    }
  };

  const handleEditAddress = () => {
    if (primaryAddress) {
      setAddressForm({
        line1: primaryAddress.line1 || "",
        line2: primaryAddress.line2 || "",
        city: primaryAddress.city || "",
        region: primaryAddress.region || "",
        postalCode: primaryAddress.postalCode || "",
        countryCode: primaryAddress.countryCode || "",
        isBusiness: primaryAddress.isBusiness || false,
        isActive: primaryAddress.isActive !== false,
      });
    } else {
      setAddressForm({
        line1: "",
        line2: "",
        city: "",
        region: "",
        postalCode: "",
        countryCode: "US",
        isBusiness: false,
        isActive: true,
      });
    }
    setEditingAddress(true);
    setAddressMessage("");
  };

  const handleCancelAddressEdit = () => {
    setEditingAddress(false);
    setAddressMessage("");
  };

  const handleUpdateAddress = async (e) => {
    e.preventDefault();
    
    if (!user?.customerId) return;
    
    try {
      const payload = {
        customerId: user.customerId,
        line1: addressForm.line1,
        line2: addressForm.line2 || null,
        city: addressForm.city,
        region: addressForm.region || null,
        postalCode: addressForm.postalCode,
        countryCode: addressForm.countryCode,
        isBusiness: addressForm.isBusiness,
        isActive: true,
      };

      let response;
      if (primaryAddress?.addressId) {
        // Update existing address
        response = await fetch(
          `${API_BASE}/api/customer-addresses/${primaryAddress.addressId}`,
          {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
              ...payload,
              addressId: primaryAddress.addressId,
            }),
          }
        );
      } else {
        // Create new address
        response = await fetch(
          `${API_BASE}/api/customer-addresses`,
          {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(payload),
          }
        );
      }

      if (!response.ok) {
        const errorData = await response.json().catch(() => ({}));
        console.error("Address save failed:", response.status, errorData);
        throw new Error(errorData.message || `Failed to save address (${response.status})`);
      }

      const savedAddress = await response.json();
      setPrimaryAddress(savedAddress);
      setEditingAddress(false);
      setAddressMessage("Address saved successfully!");
      
      // Refresh address count
      setAddressCount(prev => primaryAddress?.addressId ? prev : prev + 1);
      
      setTimeout(() => setAddressMessage(""), 3000);
    } catch (error) {
      console.error("Error saving address:", error);
      setAddressMessage(error.message || "Failed to save address. Please try again.");
    }
  };

  const renderDashboard = () => (
    <div className="account-dashboard">
      <div className="account-hero-card">
        <div className="account-hero-content">
          <p className="account-hero-label">MY ACCOUNT</p>
          <h1 className="account-hero-title">{displayName}</h1>
          {infoMessage && (
            <p className="account-info-banner">{infoMessage}</p>
          )}
          <button
            type="button"
            className="account-logout-link"
            onClick={handleLogout}
          >
            Log out
          </button>
        </div>
      </div>

      <div className="account-sections">
        <section className="account-card" id="account-details">
          <div className="account-card__header">
            <h2>ACCOUNT DETAILS</h2>
            {customerAccount?.customerId && (
              <span className="account-card__status">#{String(customerAccount.customerId).slice(0,8)}</span>
            )}
          </div>
          
          {updateMessage && (
            <p className={`account-update-message ${updateMessage.includes("success") ? "success" : "error"}`}>
              {updateMessage}
            </p>
          )}
          
          {!editingDetails ? (
            <>
              {!editingAddress ? (
                <div className="account-details-view">
                  <div className="detail-row">
                    <span className="detail-label">Name:</span>
                    <span className="detail-value">{displayName}</span>
                  </div>
                  <div className="detail-row">
                    <span className="detail-label">Email:</span>
                    <span className="detail-value">{user.email}</span>
                  </div>
                  {user.phoneE164 && (
                    <div className="detail-row">
                      <span className="detail-label">Phone:</span>
                      <span className="detail-value">{user.phoneE164}</span>
                    </div>
                  )}
                  <div className="detail-row">
                    <span className="detail-label">Address:</span>
                    <span className="detail-value">{locationLabel}</span>
                  </div>
                </div>
              ) : (
                <form className="account-details-form address-inline-form" onSubmit={handleUpdateAddress}>
                  <div className="form-group">
                    <label htmlFor="line1">Address Line 1 *</label>
                    <input
                      type="text"
                      id="line1"
                      value={addressForm.line1}
                      onChange={(e) => setAddressForm({ ...addressForm, line1: e.target.value })}
                      placeholder="Street address, P.O. box"
                      required
                    />
                  </div>

                  <div className="form-group">
                    <label htmlFor="line2">Address Line 2</label>
                    <input
                      type="text"
                      id="line2"
                      value={addressForm.line2}
                      onChange={(e) => setAddressForm({ ...addressForm, line2: e.target.value })}
                      placeholder="Apartment, suite, unit, building, floor, etc."
                    />
                  </div>

                  <div className="form-row">
                    <div className="form-group">
                      <label htmlFor="city">City *</label>
                      <input
                        type="text"
                        id="city"
                        value={addressForm.city}
                        onChange={(e) => setAddressForm({ ...addressForm, city: e.target.value })}
                        required
                      />
                    </div>

                    <div className="form-group">
                      <label htmlFor="region">State/Region</label>
                      <input
                        type="text"
                        id="region"
                        value={addressForm.region}
                        onChange={(e) => setAddressForm({ ...addressForm, region: e.target.value })}
                        placeholder="e.g., CA"
                      />
                    </div>
                  </div>

                  <div className="form-row">
                    <div className="form-group">
                      <label htmlFor="postalCode">Postal Code *</label>
                      <input
                        type="text"
                        id="postalCode"
                        value={addressForm.postalCode}
                        onChange={(e) => setAddressForm({ ...addressForm, postalCode: e.target.value })}
                        required
                      />
                    </div>

                    <div className="form-group">
                      <label htmlFor="countryCode">Country Code *</label>
                      <input
                        type="text"
                        id="countryCode"
                        value={addressForm.countryCode}
                        onChange={(e) => setAddressForm({ ...addressForm, countryCode: e.target.value })}
                        placeholder="e.g., US"
                        maxLength={2}
                        required
                      />
                    </div>
                  </div>

                  <div className="form-group checkbox-group">
                    <label>
                      <input
                        type="checkbox"
                        checked={addressForm.isBusiness}
                        onChange={(e) => setAddressForm({ ...addressForm, isBusiness: e.target.checked })}
                      />
                      <span>This is a business address</span>
                    </label>
                  </div>

                  <div className="form-actions">
                    <button type="submit" className="btn-primary">Save Address</button>
                    <button type="button" className="btn-secondary" onClick={handleCancelAddressEdit}>Cancel</button>
                  </div>
                </form>
              )}
              
              {!editingAddress && (
                <div className="account-card-actions">
                  <button
                    type="button"
                    className="account-link-button"
                    onClick={handleEditDetails}
                  >
                    Edit details
                  </button>
                  <button
                    type="button"
                    className="account-link-button"
                    onClick={handleEditAddress}
                  >
                    Edit Address
                  </button>
                </div>
              )}
            </>
          ) : (
            <form className="account-details-form" onSubmit={handleUpdateDetails}>
              <div className="form-group">
                <label htmlFor="firstName">First Name</label>
                <input
                  type="text"
                  id="firstName"
                  value={editForm.firstName}
                  onChange={(e) => setEditForm({ ...editForm, firstName: e.target.value })}
                  required
                />
              </div>
              
              <div className="form-group">
                <label htmlFor="lastName">Last Name</label>
                <input
                  type="text"
                  id="lastName"
                  value={editForm.lastName}
                  onChange={(e) => setEditForm({ ...editForm, lastName: e.target.value })}
                  required
                />
              </div>
              
              <div className="form-group">
                <label htmlFor="email">Email</label>
                <input
                  type="email"
                  id="email"
                  value={editForm.email}
                  onChange={(e) => setEditForm({ ...editForm, email: e.target.value })}
                  required
                />
              </div>
              
              <div className="form-group">
                <label htmlFor="phoneE164">Phone (E.164 format, e.g., +1234567890)</label>
                <input
                  type="tel"
                  id="phoneE164"
                  value={editForm.phoneE164}
                  onChange={(e) => setEditForm({ ...editForm, phoneE164: e.target.value })}
                  placeholder="+1234567890"
                />
              </div>
              
              <div className="form-actions">
                <button type="submit" className="btn-primary">
                  Save Changes
                </button>
                <button type="button" className="btn-secondary" onClick={handleCancelEdit}>
                  Cancel
                </button>
              </div>
            </form>
          )}
        </section>

        <section className="account-card account-card--orders">
          <div className="account-card__header">
            <h2>ORDER HISTORY</h2>
            <span className="account-card__status">Orders</span>
          </div>
          <p className="account-card__primary">You haven't placed any orders yet.</p>
          <p className="account-card__copy">
            Explore the latest arrivals and curated collections to start your
            first order.
          </p>
          <button
            type="button"
            className="account-link-button"
            onClick={() => navigate("/FeaturedCollection")}
          >
            Shop chairs
          </button>
        </section>
      </div>


    </div>
  );

  if (user) {
    return (
      <div className="account-page account-page--dashboard">
        {renderDashboard()}
      </div>
    );
  }

  return (
    <div className="account-page">
      <div className="account-container">
        <h1 className="account-title">MY ACCOUNT</h1>

        <button
          className="account-btn create-btn"
          type="button"
          onClick={() => navigate("/account/register")}
        >
          CREATE ACCOUNT
        </button>

        <div className="account-divider">
          <span>OR</span>
        </div>

        {infoMessage && (
          <p className="account-info-message">{infoMessage}</p>
        )}

        <form className="account-form" onSubmit={handleCredentialsLogin}>
          <label className="account-label" htmlFor="account-email">
            Email
          </label>
          <input
            id="account-email"
            name="account-email"
            type="email"
            className="account-input"
            placeholder="Enter your email"
          />

          <label className="account-label" htmlFor="account-password">
            Password
          </label>
          <div className="password-input-wrapper">
            <input
              id="account-password"
              name="account-password"
              type={showPassword ? "text" : "password"}
              className="account-input"
              placeholder="Enter your password"
            />
            <button
              type="button"
              className="password-toggle-btn"
              onClick={() => setShowPassword(!showPassword)}
              aria-label={showPassword ? "Hide password" : "Show password"}
            >
              {showPassword ? "Hide" : "Show"}
            </button>
          </div>

            <button
              type="button"
              className="account-link"
              onClick={() => {
                setResetEmail(document.getElementById("account-email")?.value || "");
                setResetMessage("");
                setShowResetModal(true);
              }}
            >
              Forgot your password?
            </button>

          <button type="submit" className="account-btn sign-in-btn">
            SIGN IN
          </button>
          <div className="account-divider"><span>OR</span></div>
          <div className="social-buttons">
            {/* Google Sign-In Button using Google Identity Services */}
            <GoogleLoginButton
              onSuccess={handleGoogleSuccess}
              onError={handleGoogleError}
            />
            <FacebookLoginButton
              onSuccess={handleFacebookSuccess}
              onError={handleFacebookError}
            />
          </div>
        </form>

        <a className="account-trade-link" href="#">
          Click here to access the Trade and Contract Dashboard
        </a>

        {showResetModal && (
          <div className="reset-modal-overlay" onClick={() => setShowResetModal(false)}>
            <div className="reset-modal" onClick={(e) => e.stopPropagation()}>
              <div className="reset-modal-header">
                <h2 className="reset-modal-title">Reset Password</h2>
                <button
                  type="button"
                  className="reset-modal-close"
                  onClick={() => setShowResetModal(false)}
                  aria-label="Close"
                >
                  ×
                </button>
              </div>

              <div className="reset-modal-body">
                <p className="reset-modal-text">
                  Enter your email address and we'll send you a link to reset your password.
                </p>

                <input
                  type="email"
                  className="reset-modal-input"
                  placeholder="Enter your email"
                  value={resetEmail}
                  onChange={(e) => setResetEmail(e.target.value)}
                  onKeyPress={(e) => {
                    if (e.key === "Enter") {
                      handleResetPassword();
                    }
                  }}
                />

                {resetMessage && (
                  <p className="reset-modal-message">{resetMessage}</p>
                )}
              </div>

              <div className="reset-modal-footer">
                <button
                  type="button"
                  className="reset-modal-btn cancel-btn"
                  onClick={() => setShowResetModal(false)}
                >
                  Cancel
                </button>
                <button
                  type="button"
                  className="reset-modal-btn submit-btn"
                  onClick={handleResetPassword}
                >
                  Send Reset Link
                </button>
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );

  async function handleResetPassword() {
    if (!resetEmail.trim()) {
      setResetMessage("Please enter your email address.");
      return;
    }

    try {
      const res = await requestPasswordReset(resetEmail);
      setResetMessage(res?.message || "If the email exists, a reset link has been sent.");
      setTimeout(() => {
        setShowResetModal(false);
      }, 2000);
    } catch (err) {
      setResetMessage(err.message || "Password reset failed. Please try again.");
    }
  }
};

export default AccountPage;
