import React from 'react';
import './LoadingSpinner.css';

/**
 * Loading spinner component for displaying loading states
 * @param {Object} props
 * @param {string} props.size - Size of the spinner: 'small', 'medium', 'large' (default: 'medium')
 * @param {string} props.message - Optional loading message
 * @param {boolean} props.fullPage - If true, centers the spinner in the viewport
 */
const LoadingSpinner = ({ size = 'medium', message = 'Loading...', fullPage = false }) => {
  const containerClass = fullPage ? 'loading-spinner-container loading-spinner-fullpage' : 'loading-spinner-container';
  
  return (
    <div className={containerClass}>
      <div className={`loading-spinner loading-spinner--${size}`}>
        <div className="loading-spinner__circle"></div>
      </div>
      {message && <p className="loading-spinner__message">{message}</p>}
    </div>
  );
};

export default LoadingSpinner;
