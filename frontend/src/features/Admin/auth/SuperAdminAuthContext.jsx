import { createContext, useCallback, useContext, useMemo, useState } from 'react';

const STORAGE_KEY = 'lf-super-admin-session';
const ACCESS_CODE = import.meta.env.VITE_SUPER_ADMIN_ACCESS_CODE ?? '';
const ALLOWED_USERS = (import.meta.env.VITE_SUPER_ADMIN_ALLOWED_USERS || '')
  .split(',')
  .map((value) => value.trim().toLowerCase())
  .filter(Boolean);

const SuperAdminAuthContext = createContext(null);

const readInitialState = () => {
  try {
    const stored = localStorage.getItem(STORAGE_KEY);
    if (!stored) {
      return { isAuthenticated: false, user: null };
    }
    return JSON.parse(stored);
  } catch (error) {
    console.warn('Unable to read admin auth session', error);
    return { isAuthenticated: false, user: null };
  }
};

export const SuperAdminAuthProvider = ({ children }) => {
  const [session, setSession] = useState(() => readInitialState());
  const [authError, setAuthError] = useState('');

  const persistSession = useCallback((nextSession) => {
    setSession(nextSession);
    localStorage.setItem(STORAGE_KEY, JSON.stringify(nextSession));
  }, []);

  const login = useCallback(
    ({ email, code }) => {
      const normalizedEmail = email.trim().toLowerCase();
      if (!normalizedEmail || !code) {
        setAuthError('Credentials required');
        return false;
      }
      if (ALLOWED_USERS.length > 0 && !ALLOWED_USERS.includes(normalizedEmail)) {
        setAuthError('Not on the super admin allow-list');
        return false;
      }
      if (code !== ACCESS_CODE) {
        setAuthError('Access code mismatch');
        return false;
      }
      const nextSession = {
        isAuthenticated: true,
        user: {
          email: normalizedEmail,
          loggedInAt: new Date().toISOString(),
        },
      };
      persistSession(nextSession);
      setAuthError('');
      return true;
    },
    [persistSession],
  );

  const logout = useCallback(() => {
    const nextSession = { isAuthenticated: false, user: null };
    persistSession(nextSession);
  }, [persistSession]);

  const value = useMemo(
    () => ({
      ...session,
      authError,
      login,
      logout,
      clearError: () => setAuthError(''),
    }),
    [session, authError, login, logout],
  );

  return <SuperAdminAuthContext.Provider value={value}>{children}</SuperAdminAuthContext.Provider>;
};

export const useSuperAdminAuth = () => {
  const context = useContext(SuperAdminAuthContext);
  if (!context) {
    throw new Error('useSuperAdminAuth must be used inside SuperAdminAuthProvider');
  }
  return context;
};
