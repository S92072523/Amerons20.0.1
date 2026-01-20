/**
 * Authentication utility functions.
 * Handles JWT token storage and authenticated API calls.
 */

import { API_BASE } from './api';

// Base API URL for backend - uses environment variable via api.js
const API_BASE_URL = `${API_BASE}/api`;

// Google Client ID - from environment variable
export const GOOGLE_CLIENT_ID = import.meta.env.VITE_GOOGLE_CLIENT_ID || '1054907378282-584s6sota0sdmuc6t5mmbbc0b89v6tdd.apps.googleusercontent.com';

// Facebook App ID - from environment variable
export const FACEBOOK_APP_ID = import.meta.env.VITE_FACEBOOK_APP_ID || '1381187783470809';

/**
 * Stores the JWT token in localStorage.
 * @param {string} token - The JWT token to store.
 */
export const setAuthToken = (token) => {
  localStorage.setItem('authToken', token);
};

/**
 * Retrieves the JWT token from localStorage.
 * @returns {string|null} The stored JWT token or null.
 */
export const getAuthToken = () => {
  return localStorage.getItem('authToken');
};

/**
 * Removes the JWT token from localStorage.
 */
export const removeAuthToken = () => {
  localStorage.removeItem('authToken');
};

export const USER_CHANGE_EVENT = "userChanged";

const notifyUserChanged = () => {
  if (typeof window === "undefined") return;
  window.dispatchEvent(new Event(USER_CHANGE_EVENT));
};

/**
 * Stores user information in localStorage.
 * @param {Object} user - User object containing profile info.
 */
export const setUser = (user) => {
  localStorage.setItem("user", JSON.stringify(user));
  notifyUserChanged();
};

/**
 * Retrieves user information from localStorage.
 * @returns {Object|null} The stored user object or null.
 */
export const getUser = () => {
  const user = localStorage.getItem('user');
  return user ? JSON.parse(user) : null;
};

/**
 * Removes user information from localStorage.
 */
export const removeUser = () => {
  localStorage.removeItem("user");
  notifyUserChanged();
};

/**
 * Checks if user is authenticated (has a valid token).
 * @returns {boolean} True if user has a stored token.
 */
export const isAuthenticated = () => {
  return !!getAuthToken();
};

/**
 * Logs out the user by removing token and user info.
 */
export const logout = () => {
  removeAuthToken();
  removeUser();
};

/**
 * Sends the Google ID token to the backend for validation and JWT generation.
 * @param {string} idToken - The Google ID token from Google Sign-In.
 * @returns {Promise<Object>} The authentication response with JWT token.
 */
export const authenticateWithGoogle = async (idToken) => {
  const response = await fetch(`${API_BASE_URL}/auth/google`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ idToken }),
  });

  if (!response.ok) {
    const error = await response.json().catch(() => ({}));
    throw new Error(error.message || 'Google authentication failed');
  }

  const data = await response.json();
  
  // Store the JWT token and user info
  setAuthToken(data.token);
  setUser({
    customerId: data.customerId,
    email: data.email,
    firstName: data.firstName,
    lastName: data.lastName,
  });

  // Merge guest cart after successful login
  if (data.customerId) {
    try {
      const { mergeGuestCartOnLogin } = await import('../services/cartService.js');
      await mergeGuestCartOnLogin(data.customerId);
    } catch (e) {
      console.error('Failed to merge guest cart:', e);
    }
  }

  return data;
};

/**
 * Sends the Facebook access token to the backend for validation and JWT generation.
 * @param {string} accessToken - The Facebook access token from Facebook Login.
 * @returns {Promise<Object>} The authentication response with JWT token.
 */
export const authenticateWithFacebook = async (accessToken) => {
  const response = await fetch(`${API_BASE_URL}/auth/facebook`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ accessToken }),
  });

  if (!response.ok) {
    const error = await response.json().catch(() => ({}));
    throw new Error(error.message || 'Facebook authentication failed');
  }

  const data = await response.json();

  setAuthToken(data.token);
  setUser({
    customerId: data.customerId,
    email: data.email,
    firstName: data.firstName,
    lastName: data.lastName,
  });

  // Merge guest cart after successful login
  if (data.customerId) {
    try {
      const { mergeGuestCartOnLogin } = await import('../services/cartService.js');
      await mergeGuestCartOnLogin(data.customerId);
    } catch (e) {
      console.error('Failed to merge guest cart:', e);
    }
  }

  return data;
};

/**
 * Requests a password reset (temporary password will be emailed).
 * @param {string} email - The user's email address.
 */
export const requestPasswordReset = async (email) => {
  const response = await fetch(`${API_BASE_URL}/customer-accounts/forgot-password`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ email }),
  });

  if (!response.ok) {
    const error = await response.json().catch(() => ({}));
    throw new Error(error.message || 'Password reset failed');
  }

  return response.json();
};

/**
 * Makes an authenticated API call with the JWT token.
 * @param {string} endpoint - The API endpoint (without base URL).
 * @param {Object} options - Fetch options (method, body, etc.).
 * @returns {Promise<Response>} The fetch response.
 */
export const authenticatedFetch = async (endpoint, options = {}) => {
  const token = getAuthToken();
  
  const headers = {
    'Content-Type': 'application/json',
    ...options.headers,
  };

  // Add Authorization header if token exists
  if (token) {
    headers['Authorization'] = `Bearer ${token}`;
  }

  return fetch(`${API_BASE_URL}${endpoint}`, {
    ...options,
    headers,
  });
};

/**
 * Example: Fetches the current user's profile from protected endpoint.
 * @returns {Promise<Object>} The user profile data.
 */
export const getCurrentUser = async () => {
  const response = await authenticatedFetch('/auth/me');
  
  if (!response.ok) {
    if (response.status === 401) {
      logout(); // Token expired or invalid
      throw new Error('Session expired. Please log in again.');
    }
    throw new Error('Failed to fetch user profile');
  }

  return response.json();
};

/**
 * Example: Fetches protected data from the API.
 * @returns {Promise<Object>} The protected data.
 */
export const getProtectedData = async () => {
  const response = await authenticatedFetch('/auth/protected');
  
  if (!response.ok) {
    if (response.status === 401) {
      logout();
      throw new Error('Session expired. Please log in again.');
    }
    throw new Error('Failed to fetch protected data');
  }

  return response.json();
};
