import { API_BASE } from "../../utils/api";

const toSlug = (value) => (value ? value.trim().toLowerCase() : "");

export async function fetchDepartmentProducts(department) {
  const slug = toSlug(department);
  const url = `${API_BASE}/api/departments${slug ? `?department=${encodeURIComponent(slug)}` : ""}`;
  const res = await fetch(url);
  if (!res.ok) {
    throw new Error(`Failed to load department products (${department || "all"}): ${res.status}`);
  }
  const json = await res.json();
  return json ?? [];
}
