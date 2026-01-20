// ImageUpload.jsx - Reusable image upload component with preview
import { useState, useRef, useCallback } from 'react';
import { HiOutlineUpload, HiOutlineX, HiOutlinePhotograph } from 'react-icons/hi';
import './ImageUpload.css';

// API base URL for uploading images
const API_BASE = import.meta.env.VITE_API_BASE_URL || '';

// Image server URL for displaying images - can be different from API server
// In future, set VITE_IMAGE_SERVER_URL in .env to point to your image hosting server
// Example: VITE_IMAGE_SERVER_URL=https://images.yourserver.com
const IMAGE_SERVER = import.meta.env.VITE_IMAGE_SERVER_URL || API_BASE;

/**
 * ImageUpload Component
 * 
 * Usage:
 * <ImageUpload 
 *   value="/uploads/products/image.jpg"
 *   onChange={(url) => setUrl(url)}
 *   folder="products"
 *   maxSize={5}
 *   accept="image/*"
 * />
 * 
 * Environment Variables:
 * - VITE_API_BASE_URL: Backend API URL for uploading (default: '')
 * - VITE_IMAGE_SERVER_URL: Image server URL for displaying (default: same as API)
 */
const ImageUpload = ({
  value,
  onChange,
  folder = null,
  maxSize = 10, // MB
  accept = "image/*",
  label = "Upload Image",
  placeholder = "Click to upload or drag and drop",
  disabled = false,
  showPreview = true,
  onError = null,
}) => {
  const [isUploading, setIsUploading] = useState(false);
  const [dragActive, setDragActive] = useState(false);
  const [error, setError] = useState(null);
  const [previewUrl, setPreviewUrl] = useState(null);
  const fileInputRef = useRef(null);

  // Get full URL for preview - uses IMAGE_SERVER for displaying images
  const getFullUrl = useCallback((url) => {
    if (!url) return null;
    if (url.startsWith('http://') || url.startsWith('https://')) return url;
    if (url.startsWith('/')) return `${IMAGE_SERVER}${url}`;
    return `${IMAGE_SERVER}/${url}`;
  }, []);

  // Upload file to server - uses API_BASE for uploading
  const uploadFile = async (file) => {
    // Validate file size
    const maxBytes = maxSize * 1024 * 1024;
    if (file.size > maxBytes) {
      const errorMsg = `File size exceeds ${maxSize}MB limit`;
      setError(errorMsg);
      if (onError) onError(errorMsg);
      return;
    }

    // Validate file type
    if (!file.type.startsWith('image/')) {
      const errorMsg = 'Please upload an image file';
      setError(errorMsg);
      if (onError) onError(errorMsg);
      return;
    }

    setIsUploading(true);
    setError(null);

    try {
      // Create preview immediately
      const reader = new FileReader();
      reader.onload = (e) => setPreviewUrl(e.target.result);
      reader.readAsDataURL(file);

      // Upload to server - always use API_BASE for uploads
      const formData = new FormData();
      formData.append('file', file);
      
      let url = `${API_BASE}/api/files/upload`;
      if (folder) {
        url += `?folder=${encodeURIComponent(folder)}`;
      }

      const response = await fetch(url, {
        method: 'POST',
        body: formData,
      });

      if (!response.ok) {
        const errorData = await response.json().catch(() => ({}));
        throw new Error(errorData.error || 'Upload failed');
      }

      const data = await response.json();
      onChange(data.url);
      setPreviewUrl(null); // Use server URL instead
    } catch (err) {
      const errorMsg = err.message || 'Failed to upload image';
      setError(errorMsg);
      setPreviewUrl(null);
      if (onError) onError(errorMsg);
    } finally {
      setIsUploading(false);
    }
  };

  // Handle file input change
  const handleFileChange = (e) => {
    const file = e.target.files?.[0];
    if (file) {
      uploadFile(file);
    }
  };

  // Handle drag events
  const handleDrag = (e) => {
    e.preventDefault();
    e.stopPropagation();
    if (e.type === 'dragenter' || e.type === 'dragover') {
      setDragActive(true);
    } else if (e.type === 'dragleave') {
      setDragActive(false);
    }
  };

  // Handle drop
  const handleDrop = (e) => {
    e.preventDefault();
    e.stopPropagation();
    setDragActive(false);

    if (disabled) return;

    const file = e.dataTransfer.files?.[0];
    if (file) {
      uploadFile(file);
    }
  };

  // Handle click to open file dialog
  const handleClick = () => {
    if (!disabled && !isUploading) {
      fileInputRef.current?.click();
    }
  };

  // Handle remove image
  const handleRemove = (e) => {
    e.stopPropagation();
    onChange('');
    setPreviewUrl(null);
    setError(null);
    if (fileInputRef.current) {
      fileInputRef.current.value = '';
    }
  };

  // Determine what to show in preview
  const displayUrl = previewUrl || (value ? getFullUrl(value) : null);

  return (
    <div className="image-upload">
      <div
        className={`image-upload__dropzone ${dragActive ? 'image-upload__dropzone--active' : ''} ${disabled ? 'image-upload__dropzone--disabled' : ''} ${isUploading ? 'image-upload__dropzone--uploading' : ''}`}
        onDragEnter={handleDrag}
        onDragLeave={handleDrag}
        onDragOver={handleDrag}
        onDrop={handleDrop}
        onClick={handleClick}
      >
        <input
          ref={fileInputRef}
          type="file"
          accept={accept}
          onChange={handleFileChange}
          disabled={disabled || isUploading}
          className="image-upload__input"
        />

        {showPreview && displayUrl ? (
          <div className="image-upload__preview">
            <img src={displayUrl} alt="Preview" className="image-upload__image" />
            {!disabled && (
              <button
                type="button"
                className="image-upload__remove"
                onClick={handleRemove}
                aria-label="Remove image"
              >
                <HiOutlineX />
              </button>
            )}
          </div>
        ) : (
          <div className="image-upload__placeholder">
            {isUploading ? (
              <>
                <div className="image-upload__spinner" />
                <span>Uploading...</span>
              </>
            ) : (
              <>
                <HiOutlinePhotograph className="image-upload__icon" />
                <span className="image-upload__label">{label}</span>
                <span className="image-upload__hint">{placeholder}</span>
                <span className="image-upload__size-hint">Max size: {maxSize}MB</span>
              </>
            )}
          </div>
        )}
      </div>

      {error && (
        <div className="image-upload__error">
          {error}
        </div>
      )}

      {value && !previewUrl && (
        <div className="image-upload__url">
          <span title={value}>{value}</span>
        </div>
      )}
    </div>
  );
};

export default ImageUpload;
