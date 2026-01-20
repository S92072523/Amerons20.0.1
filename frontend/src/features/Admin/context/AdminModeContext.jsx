// context/AdminModeContext.jsx
// Provides mode state (simple/advanced) for the Super Admin panel
import { createContext, useContext, useState, useEffect, useCallback } from 'react';

const STORAGE_KEY = 'adminMode';

/**
 * @typedef {'simple' | 'advanced'} AdminMode
 * @typedef {{ mode: AdminMode; toggleMode: () => void; setMode: (mode: AdminMode) => void; isAdvanced: boolean; isSimple: boolean; }} AdminModeContextValue
 */

/** @type {React.Context<AdminModeContextValue | undefined>} */
const AdminModeContext = createContext(undefined);

/**
 * Provider component for admin mode state
 * Persists mode preference to localStorage
 */
export const AdminModeProvider = ({ children, defaultMode = 'simple' }) => {
  const [mode, setModeState] = useState(() => {
    // Try to restore from localStorage
    try {
      const stored = localStorage.getItem(STORAGE_KEY);
      if (stored === 'simple' || stored === 'advanced') {
        return stored;
      }
    } catch {
      // localStorage may not be available
    }
    return defaultMode;
  });

  // Persist mode changes to localStorage
  useEffect(() => {
    try {
      localStorage.setItem(STORAGE_KEY, mode);
    } catch {
      // Ignore storage errors
    }
  }, [mode]);

  const toggleMode = useCallback(() => {
    setModeState((prev) => (prev === 'simple' ? 'advanced' : 'simple'));
  }, []);

  const setMode = useCallback((newMode) => {
    if (newMode === 'simple' || newMode === 'advanced') {
      setModeState(newMode);
    }
  }, []);

  const value = {
    mode,
    toggleMode,
    setMode,
    isAdvanced: mode === 'advanced',
    isSimple: mode === 'simple',
  };

  return (
    <AdminModeContext.Provider value={value}>
      {children}
    </AdminModeContext.Provider>
  );
};

/**
 * Hook to access admin mode context
 * @returns {AdminModeContextValue}
 */
export const useAdminMode = () => {
  const context = useContext(AdminModeContext);
  if (context === undefined) {
    throw new Error('useAdminMode must be used within an AdminModeProvider');
  }
  return context;
};

/**
 * HOC to provide admin mode to class components (if needed)
 */
export const withAdminMode = (WrappedComponent) => {
  const WithAdminMode = (props) => {
    const adminMode = useAdminMode();
    return <WrappedComponent {...props} adminMode={adminMode} />;
  };
  WithAdminMode.displayName = `WithAdminMode(${WrappedComponent.displayName || WrappedComponent.name || 'Component'})`;
  return WithAdminMode;
};

export default AdminModeContext;
