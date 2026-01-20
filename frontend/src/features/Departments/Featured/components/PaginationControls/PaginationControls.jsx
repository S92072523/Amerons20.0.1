import React from "react";
import "./PaginationControls.css";
import { FaArrowLeft, FaArrowRight } from "react-icons/fa";

export default function PaginationControls({ currentPage, totalPages, setCurrentPage }) {
  const goPrev = () => currentPage > 1 && setCurrentPage(currentPage - 1);
  const goNext = () => currentPage < totalPages && setCurrentPage(currentPage + 1);
  const pages = Array.from({ length: totalPages }, (_, i) => i + 1);

  return (
    <div className="pagination-controls">
      <button className="page-control" onClick={goPrev} disabled={currentPage === 1} aria-label="Previous page">
        <FaArrowLeft />
      </button>

      <div className="page-numbers">
        {pages.map((page) => (
          <button
            key={page}
            className={`page-number-btn ${page === currentPage ? "active" : ""}`}
            onClick={() => setCurrentPage(page)}
          >
            {page}
          </button>
        ))}
      </div>

      <button
        className="page-control"
        onClick={goNext}
        disabled={currentPage === totalPages}
        aria-label="Next page"
      >
        <FaArrowRight />
      </button>
    </div>
  );
}
