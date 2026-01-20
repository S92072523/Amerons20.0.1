import React, { useEffect, useState, useRef } from "react";
import { FACEBOOK_APP_ID, authenticateWithFacebook } from "../../utils/auth";
import "./FacebookLoginButton.css";

const FacebookLoginButton = ({ onSuccess, onError, buttonText = "Continue with Facebook" }) => {
  const [isSdkReady, setIsSdkReady] = useState(false);
  const [isLoading, setIsLoading] = useState(false);

  useEffect(() => {
    const initFacebookSdk = () => {
      // Avoid re-initializing the SDK
      if (window.FB && window.__fbSdkInitialized) {
        setIsSdkReady(true);
        return;
      }

      const initFb = () => {
        if (!window.FB) return;
        window.FB.init({
          appId: FACEBOOK_APP_ID,
          cookie: true,
          xfbml: false,
          version: "v19.0",
        });
        window.__fbSdkInitialized = true;
        setIsSdkReady(true);
        // Resolve any queued waits
        resolveWaiters();
      };

      // If FB is present but not initialized yet, initialize immediately.
      if (window.FB && !window.__fbSdkInitialized) {
        initFb();
        return;
      }

      window.fbAsyncInit = initFb;

      const existingScript = document.getElementById("facebook-jssdk");
      if (existingScript) {
        existingScript.onload = initFb;
        if (existingScript.getAttribute("data-loaded") === "true") {
          initFb();
        }
        return;
      }

      const script = document.createElement("script");
      script.id = "facebook-jssdk";
      script.src = "https://connect.facebook.net/en_US/sdk.js";
      script.async = true;
      script.defer = true;
      script.onload = () => {
        script.setAttribute("data-loaded", "true");
        initFb();
      };
      script.onerror = () => {
        setIsSdkReady(false);
        if (onError) onError(new Error("Failed to load Facebook SDK."));
        rejectWaiters(new Error("Failed to load Facebook SDK."));
      };
      document.body.appendChild(script);
    };

    initFacebookSdk();
  }, [onError]);

  // Promise waiters to queue clicks until SDK ready
  const waitersRef = useRef([]);
  const resolveWaiters = () => {
    waitersRef.current.forEach((w) => w.resolve());
    waitersRef.current = [];
  };
  const rejectWaiters = (err) => {
    waitersRef.current.forEach((w) => w.reject(err));
    waitersRef.current = [];
  };

  const waitForSdkReady = () => {
    if (window.FB && window.__fbSdkInitialized) {
      setIsSdkReady(true);
      return Promise.resolve();
    }

    return new Promise((resolve, reject) => {
      const timeout = setTimeout(() => {
        reject(new Error("Facebook SDK is still loading. Please try again."));
      }, 8000);

      waitersRef.current.push({
        resolve: () => {
          clearTimeout(timeout);
          resolve();
        },
        reject: (err) => {
          clearTimeout(timeout);
          reject(err);
        },
      });
    });
  };

  const handleFacebookLogin = () => {
    setIsLoading(true);

    waitForSdkReady()
      .then(() => {
        window.FB.login(
          async (response) => {
            if (response.status !== "connected" || !response.authResponse?.accessToken) {
              setIsLoading(false);
              if (onError) onError(new Error("Facebook login was cancelled or failed."));
              return;
            }

            const accessToken = response.authResponse.accessToken;
            try {
              const authResponse = await authenticateWithFacebook(accessToken);
              if (onSuccess) onSuccess(authResponse);
            } catch (err) {
              if (onError) onError(err);
            } finally {
              setIsLoading(false);
            }
          },
          { scope: "email,public_profile" }
        );
      })
      .catch((err) => {
        setIsLoading(false);
        if (onError) onError(err);
      });
  };

  return (
    <div className="facebook-login-container">
      <button
        type="button"
        className="facebook-custom-btn"
        onClick={handleFacebookLogin}
        disabled={isLoading}
      >
        <span className="facebook-icon" aria-hidden="true">
          <img
            src="https://img.icons8.com/?size=100&id=118497&format=png&color=ffffff"
            alt="Facebook icon"
            width="18"
            height="18"
          />
        </span>
        <span className="facebook-btn-text">
          {isLoading ? "Connecting..." : buttonText}
        </span>
      </button>
    </div>
  );
};

export default FacebookLoginButton;
