import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import './index.css';
import App from './App.jsx';
import { SuperAdminAuthProvider } from './features/Admin';

createRoot(document.getElementById('root')).render(
  <StrictMode>
    <SuperAdminAuthProvider>
      <App />
    </SuperAdminAuthProvider>
  </StrictMode>,
);

