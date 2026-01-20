import React, { useEffect, useMemo, useState } from "react";
import "./Jewelry.css";
import { fetchDepartmentProducts } from "../api";
import { extractFilterOptions, filterProducts } from "../utils/filterUtils";
import LoadingSpinner from "../../../shared/components/LoadingSpinner";

import ProductTitle from "./components/ProductTitle/ProductTitle";
import FilterBar from "./components/FilterBar/FilterBar";
import ProductGrid from "./components/ProductGrid/ProductGrid";
import PaginationControls from "./components/PaginationControls/PaginationControls";

export default function TabletopPage() {
  const [products, setProducts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [openFilter, setOpenFilter] = useState(null);
  const [openSort, setOpenSort] = useState(false);
  const [selectedSort, setSelectedSort] = useState("Featured");
  const [showExtraFilters, setShowExtraFilters] = useState(false);
  const [currentPage, setCurrentPage] = useState(1);
  const [selectedFilters, setSelectedFilters] = useState({});

  const filters = ["Material", "Color", "Price", "Availability"];
  const extraFilters = ["Width", "Height", "Diameter", "Depth", "Shape"];

  useEffect(() => {
    const load = async () => {
      try {
        const json = await fetchDepartmentProducts("jewelry");
        setProducts(json);
      } catch (err) {
        setError(err.message);
      } finally {
        setLoading(false);
      }
    };
    load();
  }, []);

  // Extract filter options and counts
  const { filterOptions, filterCounts } = useMemo(() => 
    extractFilterOptions(products, filters, extraFilters),
    [products]
  );

  // Handle filter value toggle
  const handleToggleFilterValue = (filterName, value) => {
    setSelectedFilters(prev => {
      const currentValues = prev[filterName] || [];
      const newValues = currentValues.includes(value)
        ? currentValues.filter(v => v !== value)
        : [...currentValues, value];
      
      return {
        ...prev,
        [filterName]: newValues
      };
    });
    setCurrentPage(1);
  };

  // Apply filters
  const filteredProducts = useMemo(() => 
    filterProducts(products, selectedFilters),
    [products, selectedFilters]
  );

  const productsSorted = useMemo(
    () =>
      filteredProducts.slice().sort((a, b) =>
        a.rowNumber === b.rowNumber ? a.columnNumber - b.columnNumber : a.rowNumber - b.rowNumber
      ),
    [filteredProducts]
  );

  const productsPerPage = 18;
  const totalProducts = productsSorted.length;
  const totalPages = Math.ceil(totalProducts / productsPerPage);
  const startIndex = (currentPage - 1) * productsPerPage;
  const displayedProducts = productsSorted.slice(startIndex, startIndex + productsPerPage);

  if (loading) return <LoadingSpinner message="Loading products..." />;
  if (error) return <div className="text-danger">Collections error: {error}</div>;

  return (
    <div className="tabletop-page">
      <ProductTitle title="Jewelry Collections" />

      <FilterBar
        filters={filters}
        extraFilters={extraFilters}
        openFilter={openFilter}
        setOpenFilter={setOpenFilter}
        openSort={openSort}
        setOpenSort={setOpenSort}
        selectedSort={selectedSort}
        setSelectedSort={setSelectedSort}
        showExtraFilters={showExtraFilters}
        setShowExtraFilters={setShowExtraFilters}
        totalProducts={totalProducts}
        filterOptions={filterOptions}
        filterCounts={filterCounts}
        selectedFilters={selectedFilters}
        onToggleFilterValue={handleToggleFilterValue}
      />

      <ProductGrid products={displayedProducts} />

      <PaginationControls
        currentPage={currentPage}
        totalPages={totalPages}
        setCurrentPage={setCurrentPage}
      />
    </div>
  );
}
