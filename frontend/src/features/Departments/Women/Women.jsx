import React, { useEffect, useMemo, useState } from "react";
import "./Women.css";
import { fetchDepartmentProducts } from "../api";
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
        const json = await fetchDepartmentProducts("women");
        setProducts(json);
      } catch (err) {
        setError(err.message);
      } finally {
        setLoading(false);
      }
    };
    load();
  }, []);

  // Extract unique filter options and counts from products
  const { filterOptions, filterCounts } = useMemo(() => {
    const options = {};
    const counts = {};
    
    filters.concat(extraFilters).forEach(filterName => {
      const values = new Set();
      const valueCounts = {};
      
      products.forEach(product => {
        let value;
        
        switch(filterName) {
          case "Material":
            value = product.material;
            break;
          case "Color":
            if (product.swatches) {
              const colors = typeof product.swatches === 'string' 
                ? product.swatches.split(',').map(s => s.trim()) 
                : product.swatches;
              colors.forEach(c => {
                if (c) {
                  values.add(c);
                  valueCounts[c] = (valueCounts[c] || 0) + 1;
                }
              });
            }
            break;
          case "Price":
            const price = parseFloat(product.price?.replace(/[^0-9.]/g, ''));
            if (!isNaN(price)) {
              if (price < 50) {
                values.add("Under $50");
                valueCounts["Under $50"] = (valueCounts["Under $50"] || 0) + 1;
              } else if (price < 100) {
                values.add("$50 - $100");
                valueCounts["$50 - $100"] = (valueCounts["$50 - $100"] || 0) + 1;
              } else if (price < 200) {
                values.add("$100 - $200");
                valueCounts["$100 - $200"] = (valueCounts["$100 - $200"] || 0) + 1;
              } else {
                values.add("$200+");
                valueCounts["$200+"] = (valueCounts["$200+"] || 0) + 1;
              }
            }
            break;
          case "Availability":
            value = product.quantity > 0 ? "In Stock" : "Out of Stock";
            break;
          case "Width":
            value = product.width;
            break;
          case "Height":
            value = product.height;
            break;
          case "Diameter":
            value = product.diameter;
            break;
          case "Depth":
            value = product.depth;
            break;
          case "Shape":
            value = product.shape;
            break;
          default:
            value = product[filterName.toLowerCase()];
        }
        
        if (value && filterName !== "Color" && filterName !== "Price") {
          values.add(value);
          valueCounts[value] = (valueCounts[value] || 0) + 1;
        }
      });
      
      options[filterName] = Array.from(values).sort();
      counts[filterName] = valueCounts;
    });
    
    return { filterOptions: options, filterCounts: counts };
  }, [products, filters, extraFilters]);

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

  // Filter products based on selected filters
  const filteredProducts = useMemo(() => {
    return products.filter(product => {
      for (const [filterName, selectedValues] of Object.entries(selectedFilters)) {
        if (!selectedValues || selectedValues.length === 0) continue;
        
        let matches = false;
        
        switch(filterName) {
          case "Material":
            matches = selectedValues.includes(product.material);
            break;
          case "Color":
            const productColors = typeof product.swatches === 'string'
              ? product.swatches.split(',').map(s => s.trim())
              : product.swatches || [];
            matches = selectedValues.some(color => productColors.includes(color));
            break;
          case "Price":
            const price = parseFloat(product.price?.replace(/[^0-9.]/g, ''));
            if (!isNaN(price)) {
              matches = selectedValues.some(range => {
                if (range === "Under $50") return price < 50;
                if (range === "$50 - $100") return price >= 50 && price < 100;
                if (range === "$100 - $200") return price >= 100 && price < 200;
                if (range === "$200+") return price >= 200;
                return false;
              });
            }
            break;
          case "Availability":
            const availability = product.quantity > 0 ? "In Stock" : "Out of Stock";
            matches = selectedValues.includes(availability);
            break;
          case "Width":
            matches = selectedValues.includes(product.width);
            break;
          case "Height":
            matches = selectedValues.includes(product.height);
            break;
          case "Diameter":
            matches = selectedValues.includes(product.diameter);
            break;
          case "Depth":
            matches = selectedValues.includes(product.depth);
            break;
          case "Shape":
            matches = selectedValues.includes(product.shape);
            break;
          default:
            matches = selectedValues.includes(product[filterName.toLowerCase()]);
        }
        
        if (!matches) return false;
      }
      
      return true;
    });
  }, [products, selectedFilters]);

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
      <ProductTitle title="Women Collections" />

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
