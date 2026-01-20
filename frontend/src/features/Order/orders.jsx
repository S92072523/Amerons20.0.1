import React, { useState } from "react";
import { useNavigate } from 'react-router-dom';
import './orders.css';
import { API_BASE } from '../../utils/api';

const Orders = () => {
  const [email, setEmail] = useState('');
  const [zip, setZip] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const navigate = useNavigate();

  const handleSubmit = (e) => {
    e.preventDefault();
    setLoading(true);
    setError('');

    const base = API_BASE || '';
    const endpoint = `${base.replace(/\/$/, '')}/api/orders/lookup`;

    fetch(endpoint, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email, postalCode: zip })
    })
      .then(async (res) => {
        setLoading(false);
        if (!res.ok) {
          const err = await res.json().catch(() => ({ message: res.statusText }));
          setError(err.message || 'Lookup failed');
          return;
        }
        const data = await res.json();
        setLoading(false);
        navigate('/orders/history', {
          state: {
            email,
            zip,
            orders: Array.isArray(data) ? data : [],
          }
        });
      })
      .catch((err) => {
        setLoading(false);
        setError(err.message || 'Network error');
      });
  };

  return (
    <main className="orders-page orders-lookup">
      {/* header intentionally removed — main site navbar already displays brand */}

      <div className="orders-hero lookup-hero orders-hero--bg">
        <div className="lookup-panel">
          <div className="lookup-inner">
            <h2>Your Order Status Inquiry</h2>
            <p>Please enter the email address associated with your Amerons account and your delivery ZIP Code to view your order details.</p>

            <form className="lookup-form" onSubmit={handleSubmit}>
              <label htmlFor="lookup-email">Email Address:</label>
              <input id="lookup-email" type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />

              <label htmlFor="lookup-zip">Delivery ZIP Code:</label>
              <input id="lookup-zip" type="text" value={zip} onChange={(e) => setZip(e.target.value)} required />

              <button className="lookup-submit" type="submit">SUBMIT</button>
            </form>
            {loading && <p className="lookup-message">Searching…</p>}
            {error && <p className="lookup-message lookup-error">{error}</p>}
          </div>
        </div>
      </div>
    </main>
  );
};

export default Orders;