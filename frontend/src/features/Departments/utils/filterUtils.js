/**
 * Shared utility functions for department product filtering
 */

/**
 * Extract unique filter options and counts from products
 * @param {Array} products - Array of product objects
 * @param {Array} filters - Array of filter names
 * @param {Array} extraFilters - Array of extra filter names
 * @returns {Object} Object with filterOptions and filterCounts
 */
export const extractFilterOptions = (products, filters, extraFilters) => {
  const options = {};
  const counts = {};
  
  filters.concat(extraFilters).forEach(filterName => {
    const values = new Set();
    const valueCounts = {};
    
    products.forEach(product => {
      let value;
      
      switch(filterName) {
        case "Material": {
          value = product.material;
          break;
        }
        case "Color": {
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
        }
        case "Price": {
          const price = parseFloat(product.price?.replace(/[^0-9.]/g, ''));
          if (!isNaN(price)) {
            let range;
            if (price < 50) range = "Under $50";
            else if (price < 100) range = "$50 - $100";
            else if (price < 200) range = "$100 - $200";
            else range = "$200+";
            values.add(range);
            valueCounts[range] = (valueCounts[range] || 0) + 1;
          }
          break;
        }
        case "Availability": {
          value = product.quantity > 0 ? "In Stock" : "Out of Stock";
          break;
        }
        case "Width": {
          value = product.width;
          break;
        }
        case "Height": {
          value = product.height;
          break;
        }
        case "Diameter": {
          value = product.diameter;
          break;
        }
        case "Depth": {
          value = product.depth;
          break;
        }
        case "Shape": {
          value = product.shape;
          break;
        }
        default: {
          value = product[filterName.toLowerCase()];
        }
      }
      
      if (value && filterName !== "Color") {
        values.add(value);
        valueCounts[value] = (valueCounts[value] || 0) + 1;
      }
    });
    
    options[filterName] = Array.from(values).sort();
    counts[filterName] = valueCounts;
  });
  
  return { filterOptions: options, filterCounts: counts };
};

/**
 * Filter products based on selected filter values
 * @param {Array} products - Array of product objects
 * @param {Object} selectedFilters - Object with filter names as keys and arrays of selected values
 * @returns {Array} Filtered array of products
 */
export const filterProducts = (products, selectedFilters) => {
  return products.filter(product => {
    for (const [filterName, selectedValues] of Object.entries(selectedFilters)) {
      if (!selectedValues || selectedValues.length === 0) continue;
      
      let matches = false;
      
      switch(filterName) {
        case "Material": {
          matches = selectedValues.includes(product.material);
          break;
        }
        case "Color": {
          const productColors = typeof product.swatches === 'string'
            ? product.swatches.split(',').map(s => s.trim())
            : product.swatches || [];
          matches = selectedValues.some(color => productColors.includes(color));
          break;
        }
        case "Price": {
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
        }
        case "Availability": {
          const availability = product.quantity > 0 ? "In Stock" : "Out of Stock";
          matches = selectedValues.includes(availability);
          break;
        }
        case "Width": {
          matches = selectedValues.includes(product.width);
          break;
        }
        case "Height": {
          matches = selectedValues.includes(product.height);
          break;
        }
        case "Diameter": {
          matches = selectedValues.includes(product.diameter);
          break;
        }
        case "Depth": {
          matches = selectedValues.includes(product.depth);
          break;
        }
        case "Shape": {
          matches = selectedValues.includes(product.shape);
          break;
        }
        default: {
          matches = selectedValues.includes(product[filterName.toLowerCase()]);
        }
      }
      
      if (!matches) return false;
    }
    
    return true;
  });
};
