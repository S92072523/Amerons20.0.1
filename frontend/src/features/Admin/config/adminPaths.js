const normalizePath = (value) => {
  if (!value) {
    return '';
  }
  const pathValue = value.startsWith('/') ? value : `/${value}`;
  return pathValue.endsWith('/') && pathValue.length > 1
    ? pathValue.slice(0, -1)
    : pathValue;
};

const rawBasePath = import.meta.env.VITE_SUPER_ADMIN_BASE_PATH || '/core-network/pulse';
export const ADMIN_BASE_PATH = normalizePath(rawBasePath) || '/core-network/pulse';
export const ADMIN_LOGIN_PATH = `${ADMIN_BASE_PATH}/identity-check`;
export const ADMIN_DASHBOARD_PATH = `${ADMIN_BASE_PATH}/workspace`;

export const isAdminRoute = (pathname) =>
  pathname?.startsWith?.(ADMIN_BASE_PATH) ?? false;
