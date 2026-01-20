export const API_BASE = import.meta.env.VITE_API_BASE_URL ?? "";

// Keep image/static asset host configurable and separate from the API host.
const ASSET_BASE =
  import.meta.env.VITE_ASSET_BASE_URL ??
  import.meta.env.BASE_URL ??
  (typeof window !== "undefined" ? window.location.origin : "");

export const resolveImageUrl = (path) => {
  if (!path) return "";
  if (/^https?:\/\//i.test(path)) return path;

  const normalizedBase = ASSET_BASE.replace(/\/$/, "");
  const normalizedPath = path.replace(/^\//, "");

  return normalizedBase ? `${normalizedBase}/${normalizedPath}` : `/${normalizedPath}`;
};

/**
 * Reusable fetch helper that automatically prepends the API base URL.
 * @param {string} url - The API endpoint (e.g., '/api/products').
 * @param {RequestInit} options - Fetch options (method, body, headers, etc.).
 * @returns {Promise<Response>} The fetch response.
 * 
 * @example
 * // GET request
 * const response = await apiFetch('/api/products');
 * const data = await response.json();
 * 
 * @example
 * // POST request with body
 * const response = await apiFetch('/api/products', {
 *   method: 'POST',
 *   headers: { 'Content-Type': 'application/json' },
 *   body: JSON.stringify({ name: 'Product' })
 * });
 */
export const apiFetch = (url, options) => {
  return fetch(`${API_BASE}${url}`, options);
};
