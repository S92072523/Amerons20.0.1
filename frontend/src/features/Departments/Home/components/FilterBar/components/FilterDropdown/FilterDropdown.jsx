import React from "react";
import "./FilterDropdown.css";

const ChevronDown = ({ size = 12 }) => (
  <svg
    xmlns="http://www.w3.org/2000/svg"
    width={size}
    height={size}
    viewBox="0 0 24 24"
    fill="none"
    stroke="currentColor"
    strokeWidth="1.5"
    strokeLinecap="round"
    strokeLinejoin="round"
    className="chevron"
  >
    <polyline points="6 9 12 15 18 9" />
  </svg>
);

export default function FilterDropdown({ 
  filter, 
  openFilter, 
  toggleFilter, 
  options = [], 
  optionCounts = {},
  selectedValues = [], 
  onToggleValue 
}) {
  const isOpen = openFilter === filter;
  const normalizedFilter = filter.toLowerCase().replace(/\s+/g, "-");
  const isColorFilter = filter.toLowerCase() === "color";
  
  // Helper function to get color name from hex or color value
  const getColorName = (color) => {
    // If it's a hex value, try to convert to name
    if (color.startsWith('#')) {
      const hexToName = {
        // Basic colors
        '#000000': 'Black', '#000': 'Black',
        '#ffffff': 'White', '#fff': 'White',
        '#ff0000': 'Red', '#f00': 'Red',
        '#00ff00': 'Green', '#0f0': 'Green',
        '#0000ff': 'Blue', '#00f': 'Blue',
        '#ffff00': 'Yellow', '#ff0': 'Yellow',
        
        // Common colors
        '#ffa500': 'Orange',
        '#800080': 'Purple',
        '#ffc0cb': 'Pink',
        '#a52a2a': 'Brown',
        '#808080': 'Gray',
        '#c0c0c0': 'Silver',
        '#ffd700': 'Gold',
        '#4b0082': 'Indigo',
        '#ee82ee': 'Violet',
        '#f5f5dc': 'Beige',
        '#d2691e': 'Tan',
        '#008080': 'Teal',
        
        // Extended palette
        '#ff00ff': 'Magenta', '#f0f': 'Magenta',
        '#00ffff': 'Cyan', '#0ff': 'Cyan',
        '#8b4513': 'Saddle Brown',
        '#deb887': 'Burlywood',
        '#5f9ea0': 'Cadet Blue',
        '#7fff00': 'Chartreuse',
        '#d2b48c': 'Chocolate',
        '#ff7f50': 'Coral',
        '#6495ed': 'Cornflower Blue',
        '#dc143c': 'Crimson',
        '#00008b': 'Dark Blue',
        '#008b8b': 'Dark Cyan',
        '#b8860b': 'Dark Goldenrod',
        '#a9a9a9': 'Dark Gray',
        '#006400': 'Dark Green',
        '#bdb76b': 'Dark Khaki',
        '#8b008b': 'Dark Magenta',
        '#556b2f': 'Dark Olive Green',
        '#ff8c00': 'Dark Orange',
        '#9932cc': 'Dark Orchid',
        '#8b0000': 'Dark Red',
        '#e9967a': 'Dark Salmon',
        '#8fbc8f': 'Dark Sea Green',
        '#483d8b': 'Dark Slate Blue',
        '#2f4f4f': 'Dark Slate Gray',
        '#00ced1': 'Dark Turquoise',
        '#9400d3': 'Dark Violet',
        '#ff1493': 'Deep Pink',
        '#00bfff': 'Deep Sky Blue',
        '#696969': 'Dim Gray',
        '#1e90ff': 'Dodger Blue',
        '#b22222': 'Firebrick',
        '#228b22': 'Forest Green',
        '#dcdcdc': 'Gainsboro',
        '#adff2f': 'Green Yellow',
        '#f0fff0': 'Honeydew',
        '#ff69b4': 'Hot Pink',
        '#cd5c5c': 'Indian Red',
        '#f0e68c': 'Khaki',
        '#e6e6fa': 'Lavender',
        '#7cfc00': 'Lawn Green',
        '#fffacd': 'Lemon Chiffon',
        '#add8e6': 'Light Blue',
        '#f08080': 'Light Coral',
        '#e0ffff': 'Light Cyan',
        '#fafad2': 'Light Goldenrod',
        '#d3d3d3': 'Light Gray',
        '#90ee90': 'Light Green',
        '#ffb6c1': 'Light Pink',
        '#ffa07a': 'Light Salmon',
        '#20b2aa': 'Light Sea Green',
        '#87cefa': 'Light Sky Blue',
        '#778899': 'Light Slate Gray',
        '#b0c4de': 'Light Steel Blue',
        '#ffffe0': 'Light Yellow',
        '#32cd32': 'Lime Green',
        '#66cdaa': 'Medium Aquamarine',
        '#0000cd': 'Medium Blue',
        '#ba55d3': 'Medium Orchid',
        '#9370db': 'Medium Purple',
        '#3cb371': 'Medium Sea Green',
        '#7b68ee': 'Medium Slate Blue',
        '#00fa9a': 'Medium Spring Green',
        '#48d1cc': 'Medium Turquoise',
        '#c71585': 'Medium Violet Red',
        '#191970': 'Midnight Blue',
        '#ffe4e1': 'Misty Rose',
        '#ffe4b5': 'Moccasin',
        '#ffdead': 'Navajo White',
        '#000080': 'Navy',
        '#fdf5e6': 'Old Lace',
        '#808000': 'Olive',
        '#6b8e23': 'Olive Drab',
        '#ff4500': 'Orange Red',
        '#da70d6': 'Orchid',
        '#eee8aa': 'Pale Goldenrod',
        '#98fb98': 'Pale Green',
        '#afeeee': 'Pale Turquoise',
        '#db7093': 'Pale Violet Red',
        '#ffefd5': 'Papaya Whip',
        '#ffdab9': 'Peach Puff',
        '#cd853f': 'Peru',
        '#dda0dd': 'Plum',
        '#b0e0e6': 'Powder Blue',
        '#bc8f8f': 'Rosy Brown',
        '#4169e1': 'Royal Blue',
        '#fa8072': 'Salmon',
        '#f4a460': 'Sandy Brown',
        '#2e8b57': 'Sea Green',
        '#fff5ee': 'Seashell',
        '#a0522d': 'Sienna',
        '#87ceeb': 'Sky Blue',
        '#6a5acd': 'Slate Blue',
        '#708090': 'Slate Gray',
        '#fffafa': 'Snow',
        '#00ff7f': 'Spring Green',
        '#4682b4': 'Steel Blue',
        '#d8bfd8': 'Thistle',
        '#ff6347': 'Tomato',
        '#40e0d0': 'Turquoise',
        '#f5deb3': 'Wheat',
        '#f5f5f5': 'White Smoke',
        '#9acd32': 'Yellow Green',
      };
      return hexToName[color.toLowerCase()] || color;
    }
    return color;
  };

  const handleCheckboxChange = (value) => {
    if (onToggleValue) {
      onToggleValue(filter, value);
    }
  };

  return (
    <div className="filter-dropdown-wrapper position-relative">
      <button
        className={`btn bg-transparent border-0 p-0 fw-semibold small filter-btn ${isOpen ? "active" : ""}`}
        onClick={() => toggleFilter(filter)}
        aria-expanded={isOpen}
        type="button"
      >
        {filter} <ChevronDown />
      </button>

      {isOpen && (
        <div className="filter-dropdown">
          {options.length === 0 ? (
            <div className="standard-options">
              <p className="small text-muted">No options available</p>
            </div>
          ) : isColorFilter ? (
            <div className="color-options">
              {options.map((option, idx) => {
                const optionId = `${normalizedFilter}-${idx}`;
                const isChecked = selectedValues.includes(option);
                const count = optionCounts[option] || 0;
                
                return (
                  <div className="color-option" key={optionId}>
                    <input 
                      className="color-checkbox" 
                      type="checkbox" 
                      id={optionId}
                      checked={isChecked}
                      onChange={() => handleCheckboxChange(option)}
                    />
                    <label className="color-label" htmlFor={optionId}>
                      <span 
                        className="color-swatch" 
                        style={{ backgroundColor: option.toLowerCase() }}
                      />
                      <span className="color-name">{getColorName(option)}</span>
                      <span className="color-count">{count}</span>
                    </label>
                  </div>
                );
              })}
            </div>
          ) : (
            <div className="standard-options">
              {options.map((option, idx) => {
                const optionId = `${normalizedFilter}-${idx}`;
                const isChecked = selectedValues.includes(option);
                const count = optionCounts[option] || 0;
                
                return (
                  <div className="filter-option" key={optionId}>
                    <input 
                      className="filter-checkbox" 
                      type="checkbox" 
                      id={optionId}
                      checked={isChecked}
                      onChange={() => handleCheckboxChange(option)}
                    />
                    <label className="filter-label" htmlFor={optionId}>
                      <span className="option-text">{option}</span>
                      <span className="option-count">{count}</span>
                    </label>
                  </div>
                );
              })}
            </div>
          )}
        </div>
      )}
    </div>
  );
}
