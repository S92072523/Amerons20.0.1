import { useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { useSuperAdminAuth } from '../auth/SuperAdminAuthContext';
import '../styles/admin.css';
import { ADMIN_DASHBOARD_PATH } from '../config/adminPaths';

const SuperAdminLogin = () => {
  const [form, setForm] = useState({ email: '', code: '' });
  const navigate = useNavigate();
  const location = useLocation();
  const { login, authError, clearError } = useSuperAdminAuth();

  const handleChange = (event) => {
    const { name, value } = event.target;
    setForm((prev) => ({ ...prev, [name]: value }));
    if (authError) {
      clearError();
    }
  };

  const handleSubmit = (event) => {
    event.preventDefault();
    const success = login(form);
    if (success) {
      const target = location.state?.from ?? ADMIN_DASHBOARD_PATH;
      navigate(target, { replace: true });
    }
  };

  return (
    <section className="super-admin-login">
      <div className="super-admin-login__card">
        <p className="super-admin-login__eyebrow">Super Admin Entry</p>
        <h1>Authenticate</h1>
        <p className="super-admin-login__summary">
          Access restricted. Use your least-privilege email and rotating access code issued over the secure channel.
        </p>

        <form className="super-admin-login__form" onSubmit={handleSubmit}>
          <label htmlFor="email">Email</label>
          <input
            id="email"
            name="email"
            type="email"
            placeholder="store.admin@demo.lk"
            value={form.email}
            onChange={handleChange}
            required
          />

          <label htmlFor="code">Access code</label>
          <input
            id="code"
            name="code"
            type="password"
            placeholder="Access code"
            value={form.code}
            onChange={handleChange}
            required
          />

          {authError ? <p className="super-admin-login__error">{authError}</p> : null}

          <button type="submit" className="super-admin-login__submit">
            Unlock mission control
          </button>
        </form>
      </div>
    </section>
  );
};

export default SuperAdminLogin;
