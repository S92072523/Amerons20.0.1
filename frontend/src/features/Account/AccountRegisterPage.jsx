import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import GoogleLoginButton from "../../shared/components/GoogleLoginButton";
import FacebookLoginButton from "../../shared/components/FacebookLoginButton";
import { API_BASE } from "../../utils/api";
import "./AccountRegisterPage.css";

const AccountRegisterPage = () => {
  const navigate = useNavigate();
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);

  const handleSubmit = async (event) => {
    event.preventDefault();
    const firstName = event.target.elements["first-name"]?.value?.trim() || "";
    const lastName = event.target.elements["last-name"]?.value?.trim() || "";
    const email = event.target.elements["register-email"]?.value?.trim() || "";
    const password = event.target.elements["register-password"]?.value || "";
    const confirmPassword = event.target.elements["register-confirm-password"]?.value || "";

    if (!firstName || !lastName || !email || !password || !confirmPassword) {
      alert("Please fill in all fields.");
      return;
    }

    if (password !== confirmPassword) {
      alert("Passwords do not match. Please enter the same password in both fields.");
      return;
    }

    if (password.length < 6) {
      alert("Password must be at least 6 characters long.");
      return;
    }

    try {
      const res = await fetch(`${API_BASE}/api/customer-accounts`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'X-PlainPassword': password },
        body: JSON.stringify({ firstName, lastName, email, marketingOptIn: false, isBusiness: false, isActive: true })
      });
      if (!res.ok) {
        const err = await res.json().catch(() => ({}));
        alert(err.message || 'Create account failed');
        return;
      }
      navigate('/account', { state: { infoMessage: `We have sent an email to ${email}, please click the link included to verify your email address.` } });
    } catch (err) {
      alert('Network error');
    }
  };

  /**
   * Handles successful Google authentication for registration.
   * Google accounts are auto-created on first sign-in.
   */
  const handleGoogleSuccess = (authResponse) => {
    navigate('/account', { 
      state: { 
        infoMessage: `Successfully signed up with Google for ${authResponse.email}.` 
      } 
    });
  };

  /**
   * Handles Google authentication error.
   */
  const handleGoogleError = (error) => {
    alert(error.message || 'Google sign-up failed');
  };

  const handleFacebookSuccess = (authResponse) => {
    navigate('/account', {
      state: {
        infoMessage: `Successfully signed up with Facebook for ${authResponse.email}.`
      }
    });
  };

  const handleFacebookError = (error) => {
    alert(error.message || 'Facebook sign-up failed');
  };

  return (
    <div className="account-page">
      <div className="account-container">
        <h1 className="account-title">CREATE ACCOUNT</h1>
        <form className="account-register-form" onSubmit={handleSubmit}>
          <div className="account-register-row">
            <div className="account-register-field">
              <label className="account-label" htmlFor="first-name">
                First Name
              </label>
              <input
                id="first-name"
                name="first-name"
                type="text"
                className="account-input"
                placeholder="First Name"
              />
            </div>
            <div className="account-register-field">
              <label className="account-label" htmlFor="last-name">
                Last Name
              </label>
              <input
                id="last-name"
                name="last-name"
                type="text"
                className="account-input"
                placeholder="Last Name"
              />
            </div>
          </div>

          <div className="account-register-field">
            <label className="account-label" htmlFor="register-email">
              Email Address
            </label>
            <input
              id="register-email"
              name="register-email"
              type="email"
              className="account-input"
              placeholder="Email Address"
            />
          </div>

          <div className="account-register-field">
            <label className="account-label" htmlFor="register-password">
              Password
            </label>
            <div className="password-input-wrapper">
              <input
                id="register-password"
                name="register-password"
                type={showPassword ? "text" : "password"}
                className="account-input"
                placeholder="Password"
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
          </div>

          <div className="account-register-field">
            <label className="account-label" htmlFor="register-confirm-password">
              Re-Enter Password
            </label>
            <div className="password-input-wrapper">
              <input
                id="register-confirm-password"
                name="register-confirm-password"
                type={showConfirmPassword ? "text" : "password"}
                className="account-input"
                placeholder="Re-Enter Password"
              />
              <button
                type="button"
                className="password-toggle-btn"
                onClick={() => setShowConfirmPassword(!showConfirmPassword)}
                aria-label={showConfirmPassword ? "Hide password" : "Show password"}
              >
                {showConfirmPassword ? "Hide" : "Show"}
              </button>
            </div>
          </div>

          <button type="submit" className="account-btn sign-in-btn">
            CREATE
          </button>
        </form>

        <button
          type="button"
          className="account-return-link"
          onClick={() => navigate("/")}
        >
          Return to Store
        </button>
        <div className="account-divider"><span>OR</span></div>
        <div className="social-buttons">
          {/* Google Sign-Up Button using Google Identity Services */}
          <GoogleLoginButton
            onSuccess={handleGoogleSuccess}
            onError={handleGoogleError}
          />
          <FacebookLoginButton
            onSuccess={handleFacebookSuccess}
            onError={handleFacebookError}
          />
        </div>
      </div>
    </div>
  );
};

export default AccountRegisterPage;
