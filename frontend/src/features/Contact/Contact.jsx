import React, { useState } from 'react';
import './Contact.css';
import { Link } from 'react-router-dom';

// Keep the Arhaus-style channel structure but point channels to your central email
const contactChannels = [
  {
    title: 'Client Services',
    phone: '',
    email: 'info@amerons.com',
    hours: 'Mon - Fri: 9 AM - 8 PM ET • Sat: 9 AM - 5:30 PM ET • Sun: Closed'
  },
  {
    title: 'Sales',
    phone: '',
    email: 'info@amerons.com',
    hours: 'Mon - Fri: 9 AM - 6 PM ET • Sat: 9 AM - 6 PM ET • Sun: 9 AM - 5 PM ET'
  },
  {
    title: 'Trade Sales',
    phone: '',
    email: 'info@amerons.com',
    hours: 'Mon - Fri: 9 AM - 5:30 PM ET • Sat: Closed • Sun: Closed'
  },
  {
    title: 'Delivery Scheduling',
    phone: '',
    email: 'info@amerons.com',
    hours: 'Mon - Fri: 8 AM - 8 PM ET • Sat: 9 AM - 5:30 PM ET • Sun: Closed'
  },
  {
    title: 'Contract',
    phone: '',
    email: 'info@amerons.com',
    hours: ''
  },
  {
    title: 'Press Inquiries',
    phone: '',
    email: 'info@amerons.com',
    hours: ''
  }
];

// Your two primary contacts (US first)
const keyContacts = [
  { role: 'United States', phone: '+1 716-385-0538', email: 'info@amerons.com' },
  { role: 'Sri Lanka', phone: '+94 77-875-4911', email: 'info@amerons.com' }
];

const Contact = () => {
  const [newsletterEmail, setNewsletterEmail] = useState('');

  const handleNewsletterSubmit = (e) => {
    e.preventDefault();
    // No backend wired here — just a friendly confirmation for now
    alert(`Thanks — we'll use ${newsletterEmail || 'the provided email'} to send updates.`);
    setNewsletterEmail('');
  };

  return (
    <main className="contact-page">
      <section className="contact-hero contact-hero--bg">
        <div className="contact-hero__overlay" />
        <div className="contact-hero__content">
          <h1>Contact Us</h1>
          <p>We’re here to help. Use the channels below to reach client services, sales, trade, delivery scheduling, or press.</p>
        </div>
      </section>

      <section className="contact-channels container">
        <div className="channels-list">
          {contactChannels.map((c, i) => (
            <div className="channel-row" key={i}>
              <div className="channel-left">
                <h3>{c.title}</h3>
              </div>
              <div className="channel-right">
                {c.phone && <p className="channel-line"><strong>Phone:</strong> <a href={`tel:${c.phone.replace(/ /g, '')}`}>{c.phone}</a></p>}
                {c.email && <p className="channel-line"><strong>Email:</strong> <a href={`mailto:${c.email}`}>{c.email}</a></p>}
                {c.hours && <p className="channel-line channel-hours">{c.hours}</p>}
              </div>
            </div>
          ))}
        </div>
      </section>

      <section className="key-contacts container">
        <h2 className="section-title">Key Contacts</h2>
        <div className="contacts-grid">
          {keyContacts.map((k, idx) => (
            <div className="contact-card" key={idx}>
              <h4>{k.role}</h4>
              {k.phone ? <p><a href={`tel:${k.phone.replace(/ /g, '')}`}>{k.phone}</a></p> : <p className="muted">Phone not available</p>}
              <p><a href={`mailto:${k.email}`}>{k.email}</a></p>
            </div>
          ))}
        </div>
      </section>

      <section className="newsletter-band">
        <div className="newsletter-inner container">
          <div className="newsletter-copy">
            <h3>Newsletter</h3>
            <p>Sign up for promotions, sourcing updates and industry tips from our team.</p>
          </div>
          <form className="newsletter-form" onSubmit={handleNewsletterSubmit}>
            <input
              type="email"
              placeholder="Enter your email"
              value={newsletterEmail}
              onChange={(e) => setNewsletterEmail(e.target.value)}
              aria-label="Email for newsletter"
            />
            <button type="submit">Subscribe</button>
          </form>
        </div>
      </section>

      {/* Local store section removed per request */}

    </main>
  );
};

export default Contact;
