import { Navigate, useLocation } from 'react-router-dom';
import { useSuperAdminAuth } from '../auth/SuperAdminAuthContext';
import { ADMIN_LOGIN_PATH } from '../config/adminPaths';

const ProtectedRoute = ({ children }) => {
  const { isAuthenticated } = useSuperAdminAuth();
  const location = useLocation();

  if (!isAuthenticated) {
    return <Navigate to={ADMIN_LOGIN_PATH} replace state={{ from: location.pathname }} />;
  }
  return children;
};

export default ProtectedRoute;
