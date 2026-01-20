import React, { useEffect, useState } from "react";
import { Link } from 'react-router-dom';
import "bootstrap/dist/css/bootstrap.min.css";
import "bootstrap-icons/font/bootstrap-icons.css";
import "./Footer.css";

const Footer = () => {
  const [showScroll, setShowScroll] = useState(false);

  useEffect(() => {
    const handleScroll = () => {
      setShowScroll(window.scrollY > 200);
    };
    window.addEventListener("scroll", handleScroll);
    return () => window.removeEventListener("scroll", handleScroll);
  }, []);

  const scrollToTop = () => {
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  return (
    <footer className="footer-container">
      <div className="footer-top">
        <div className="footer-inner container">
          <div className="row gy-4">
            <div className="col-lg-3 col-md-6">
              <h6>OUR COMPANY</h6>
              <ul className="footer-list">
                <li><Link to="/about">About Us</Link></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Careers</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Sustainability</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Social Responsibility</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Press Inquiries</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Investor Relations</a></li>
                <li><Link to="/contact">Contact Us</Link></li>
              </ul>
            </div>

            <div className="col-lg-3 col-md-6">
              <h6>CUSTOMER CARE</h6>
              <ul className="footer-list">
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Order Status</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Worry-Free Protection Plan</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Limited Warranty</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Returns & Exchanges</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Delivery & Shipping</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Catalog Unsubscribe</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Privacy & Rights</a></li>
              </ul>
            </div>

            <div className="col-lg-2 col-md-6 resources-col">
              <h6>RESOURCES</h6>
              <ul className="footer-list">
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">FAQ</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Catalogs & Subscriptions</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Business & Trade</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Design Services</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Care Guide</a></li>
                <li><a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Warranty</a></li>
              </ul>
            </div>

            <div className="col-lg-4 col-md-6 store-and-news">
              <div className="newsletter-block">
                <h6>NEWSLETTER</h6> 
                <p className="newsletter-text">Sign up for promotions, tips and product launches.</p>
                <form className="newsletter-form" onSubmit={(e) => e.preventDefault()}>
                  <input type="email" placeholder="email address" className="newsletter-input" />
                  <button className="newsletter-btn" aria-label="subscribe" type="submit"><i className="bi bi-arrow-right"></i></button>
                </form>

                <div className="social-icons mt-3">
                  <a href="#" aria-label="facebook" onClick={(e) => e.preventDefault()} aria-disabled="true"><i className="bi bi-facebook"></i></a>
                  <a href="#" aria-label="x" onClick={(e) => e.preventDefault()} aria-disabled="true"><i className="bi bi-twitter-x"></i></a>
                  <a href="#" aria-label="instagram" onClick={(e) => e.preventDefault()} aria-disabled="true"><i className="bi bi-instagram"></i></a>
                  <a href="#" aria-label="pinterest" onClick={(e) => e.preventDefault()} aria-disabled="true"><i className="bi bi-pinterest"></i></a>
                  <a href="#" aria-label="youtube" onClick={(e) => e.preventDefault()} aria-disabled="true"><i className="bi bi-youtube"></i></a>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div className="footer-bottom">
        <div className="container d-flex flex-column flex-md-row justify-content-between align-items-center">
          <div className="footer-brand">
            <p className="mb-0">&copy; {new Date().getFullYear()} Amerons</p>
          </div>
          <div className="footer-links d-flex gap-3 flex-wrap">
            <a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Terms & Conditions</a>
            <a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Privacy Policy</a>
            <a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Accessibility</a>
            <a href="#" onClick={(e) => e.preventDefault()} aria-disabled="true">Promotions</a>
          </div>
        </div>
      </div>

      {showScroll && (
        <button className="scroll-top" onClick={scrollToTop} aria-label="scroll to top">
          <i className="bi bi-arrow-up-short"></i>
        </button>
      )}
    </footer>
  );
};

export default Footer;
