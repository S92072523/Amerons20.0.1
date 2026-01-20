import React, { useEffect, useRef } from "react";
import { GOOGLE_CLIENT_ID, authenticateWithGoogle } from "../../utils/auth";
import "./GoogleLoginButton.css";

/**
 * GoogleLoginButton Component
 *
 * Renders a Google Sign-In button using Google Identity Services.
 * On successful Google login, sends the ID token to the backend
 * for validation and JWT generation.
 *
 * @param {Object} props
 * @param {Function} props.onSuccess - Callback when login succeeds
 * @param {Function} props.onError - Callback when login fails
 * @param {string} props.buttonText - Optional custom button text
 */
const GoogleLoginButton = ({
  onSuccess,
  onError,
  buttonText = "Sign in with Google",
}) => {
  const buttonRef = useRef(null);
  const initialized = useRef(false);
  const hiddenContainerRef = useRef(null);

  useEffect(() => {
    // Prevent double initialization
    if (initialized.current) return;

    // Wait for Google Identity Services to load
    const initializeGoogleSignIn = () => {
      if (!window.google?.accounts?.id) {
        // Script not loaded yet, retry after a short delay
        setTimeout(initializeGoogleSignIn, 100);
        return;
      }

      // Initialize Google Identity Services
      window.google.accounts.id.initialize({
        client_id: GOOGLE_CLIENT_ID,
        callback: handleGoogleCallback,
        auto_select: false,
        cancel_on_tap_outside: true,
        locale: "en", // force English to avoid Sinhala text
      });

      // Render the Google Sign-In button into the hidden container. We'll trigger
      // it programmatically from our custom-styled button so we can control text.
      if (buttonRef.current) {
        window.google.accounts.id.renderButton(buttonRef.current, {
          type: "standard",
          theme: "outline",
          size: "large",
          text: "signin_with",
          shape: "rectangular",
          logo_alignment: "left",
          width: 320,
        });

        // Some locales force a non-English label. After render, normalize the text
        // to English to remove Sinhala or other localized labels.
        const normalizeButtonText = () => {
          try {
            const container = buttonRef.current;
            if (!container) return;
            // Find the rendered Google button element inside the container
            const btn = container.querySelector("div");
            if (!btn) return;
            // Set language & direction to English
            btn.setAttribute("lang", "en");
            btn.setAttribute("dir", "ltr");
            // Replace visible text nodes with English label
            const textSpans = btn.querySelectorAll("span");
            if (textSpans.length) {
              textSpans.forEach((sp) => {
                // Keep logo span alone, replace others
                if (sp.textContent && sp.textContent.trim().length > 0) {
                  sp.textContent = "Sign in with Google";
                }
              });
            } else {
              // Fallback: set the whole container text
              btn.textContent = "Sign in with Google";
            }
          } catch (e) {
            // silently ignore
            // console.warn('Could not normalize Google button text', e);
          }
        };

        // Give the render a short moment then normalize
        setTimeout(normalizeButtonText, 150);
      }

      initialized.current = true;
    };

    initializeGoogleSignIn();

    // Cleanup function
    return () => {
      if (window.google?.accounts?.id) {
        window.google.accounts.id.cancel();
      }
    };
  }, []);

  /**
   * Callback handler for Google Sign-In response.
   * Receives the credential (ID token) from Google.
   */
  const handleGoogleCallback = async (response) => {
    try {
      // response.credential contains the ID token
      const idToken = response.credential;

      if (!idToken) {
        throw new Error("No credential received from Google");
      }

      // Send ID token to backend for validation and JWT generation
      const authResponse = await authenticateWithGoogle(idToken);

      // Call success callback with the auth response
      if (onSuccess) {
        onSuccess(authResponse);
      }
    } catch (error) {
      console.error("Google sign-in error:", error);
      if (onError) {
        onError(error);
      }
    }
  };

  return (
    <div className="google-login-container">
      {/* Hidden Google's rendered button (kept for functionality) */}
      <div
        ref={buttonRef}
        id="google-signin-button-hidden"
        style={{
          width: 0,
          height: 0,
          overflow: "hidden",
          position: "absolute",
          left: "-9999px",
        }}
      />

      {/* Visible custom-styled button */}
      <button
        type="button"
        className="google-custom-btn"
        onClick={() => {
          // Try to trigger the hidden Google's button click to start the flow
          const container = buttonRef.current;
          if (container) {
            const innerBtn = container.querySelector(
              'button, div[role="button"]'
            );
            if (innerBtn) {
              innerBtn.click();
              return;
            }
          }

          // Fallback: call prompt if available
          if (window.google?.accounts?.id?.prompt) {
            window.google.accounts.id.prompt();
          }
        }}
      >
        <span className="google-icon" aria-hidden="true">
          <img
            src="https://img.icons8.com/?size=100&id=17949&format=png&color=000000"
            alt="Google icon"
            width="18"
            height="18"
          />
        </span>
        <span className="google-btn-text">Continue with Google</span>
      </button>
    </div>
  );
};

export default GoogleLoginButton;
