// config/formFieldConfigs.js
// Form configurations for entity creation/editing with inline create support

/**
 * Product Form Configuration
 */
export const productFormConfig = {
  sections: [
    {
      title: 'Basic Information',
      fields: [
        {
          name: 'name',
          label: 'Product Name',
          type: 'text',
          required: true,
          placeholder: 'Enter product name',
        },
        {
          name: 'sku',
          label: 'SKU',
          type: 'text',
          required: true,
          placeholder: 'e.g., PROD-001',
        },
        {
          name: 'slug',
          label: 'URL Slug',
          type: 'text',
          placeholder: 'auto-generated-from-name',
          hint: 'Leave empty to auto-generate from name',
        },
        {
          name: 'description',
          label: 'Description',
          type: 'textarea',
          fullWidth: true,
          rows: 4,
        },
      ],
    },
    {
      title: 'Organization',
      fields: [
        {
          name: 'organizationId',
          label: 'Organization',
          type: 'lookup',
          endpoint: '/api/organizations',
          inlineCreateEndpoint: '/api/organizations',
          displayField: 'displayName',
          valueField: 'organizationId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'displayName', label: 'Name', type: 'text', required: true },
            {
              name: 'organizationType',
              label: 'Type',
              type: 'select',
              options: ['Brand', 'Vendor', 'Supplier', '3PL'],
              required: true,
            },
            { name: 'countryCode', label: 'Country Code', type: 'text', placeholder: 'US' },
          ],
        },
      ],
    },
    {
      title: 'Classification',
      fields: [
        {
          name: 'departmentId',
          label: 'Department',
          type: 'lookup',
          endpoint: '/api/departments-catalog',
          inlineCreateEndpoint: '/api/departments-catalog',
          displayField: 'name',
          valueField: 'departmentId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'name', label: 'Name', type: 'text', required: true },
            { name: 'slug', label: 'Slug', type: 'text', required: true },
          ],
        },
        {
          name: 'categoryId',
          label: 'Category',
          type: 'lookup',
          endpoint: '/api/categories',
          inlineCreateEndpoint: '/api/categories',
          displayField: 'name',
          valueField: 'categoryId',
          dependsOn: 'departmentId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'name', label: 'Name', type: 'text', required: true },
            { name: 'slug', label: 'Slug', type: 'text', required: true },
          ],
        },
        {
          name: 'productTypeId',
          label: 'Product Type',
          type: 'lookup',
          endpoint: '/api/product-types',
          inlineCreateEndpoint: '/api/product-types',
          displayField: 'name',
          valueField: 'productTypeId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'name', label: 'Name', type: 'text', required: true },
            { name: 'code', label: 'Code', type: 'text', required: true },
          ],
        },
        {
          name: 'taxCategoryId',
          label: 'Tax Category',
          type: 'lookup',
          endpoint: '/api/tax-categories',
          inlineCreateEndpoint: '/api/tax-categories',
          displayField: 'name',
          valueField: 'taxCategoryId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'name', label: 'Name', type: 'text', required: true },
            { name: 'code', label: 'Code', type: 'text', required: true },
          ],
        },
      ],
    },
    {
      title: 'Pricing',
      fields: [
        {
          name: 'unitPrice',
          label: 'UnitPrice',
          type: 'currency',
          required: true,
        },
        {
          name: 'compareAtPrice',
          label: 'CompareAtPrice',
          type: 'currency',
          hint: 'Original price for showing discounts',
        },
        {
          name: 'currencyCode',
          label: 'Currency',
          type: 'select',
          options: [
            { value: 'USD', label: 'USD - US Dollar' },
            { value: 'EUR', label: 'EUR - Euro' },
            { value: 'GBP', label: 'GBP - British Pound' },
            { value: 'CAD', label: 'CAD - Canadian Dollar' },
          ],
        },
      ],
    },
    {
      title: 'Inventory',
      fields: [
        {
          name: 'trackInventory',
          label: 'Track Inventory',
          type: 'checkbox',
          checkboxLabel: 'Enable inventory tracking for this product',
        },
        {
          name: 'initialStock',
          label: 'Initial Stock',
          type: 'number',
          min: 0,
        },
      ],
    },
  ],
};

/**
 * Promotion Form Configuration
 */
export const promotionFormConfig = {
  sections: [
    {
      title: 'Promotion Details',
      fields: [
        {
          name: 'name',
          label: 'Promotion Name',
          type: 'text',
          required: true,
          placeholder: 'e.g., Summer Sale 2024',
        },
        {
          name: 'code',
          label: 'Promo Code',
          type: 'text',
          placeholder: 'e.g., SUMMER20',
          hint: 'Leave empty for automatic promotions',
        },
        {
          name: 'description',
          label: 'Description',
          type: 'textarea',
          fullWidth: true,
        },
      ],
    },
    {
      title: 'Discount',
      fields: [
        {
          name: 'discountType',
          label: 'Discount Type',
          type: 'select',
          required: true,
          options: [
            { value: 'percentage', label: 'Percentage Off' },
            { value: 'fixed', label: 'Fixed Amount Off' },
            { value: 'bogo', label: 'Buy One Get One' },
            { value: 'freeShipping', label: 'Free Shipping' },
          ],
        },
        {
          name: 'discountValue',
          label: 'Discount Value',
          type: 'number',
          required: true,
          min: 0,
          hint: 'Percentage (e.g., 20) or fixed amount',
        },
        {
          name: 'minPurchaseAmount',
          label: 'Minimum Purchase',
          type: 'currency',
          hint: 'Minimum cart value to apply promotion',
        },
        {
          name: 'maxDiscount',
          label: 'Maximum Discount',
          type: 'currency',
          hint: 'Cap the discount amount (for percentage discounts)',
        },
      ],
    },
    {
      title: 'Validity',
      fields: [
        {
          name: 'startDate',
          label: 'Start Date',
          type: 'datetime',
          required: true,
        },
        {
          name: 'endDate',
          label: 'End Date',
          type: 'datetime',
          required: true,
        },
        {
          name: 'usageLimit',
          label: 'Usage Limit',
          type: 'number',
          min: 0,
          hint: 'Leave empty for unlimited uses',
        },
      ],
    },
    {
      title: 'Targeting',
      fields: [
        {
          name: 'segmentId',
          label: 'Customer Segment',
          type: 'lookup',
          endpoint: '/api/customer-segments',
          inlineCreateEndpoint: '/api/customer-segments',
          displayField: 'name',
          valueField: 'customerSegmentId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'name', label: 'Segment Name', type: 'text', required: true },
            { name: 'code', label: 'Code', type: 'text', required: true },
          ],
          hint: 'Limit promotion to a specific customer segment',
        },
        {
          name: 'collectionId',
          label: 'Product Collection',
          type: 'lookup',
          endpoint: '/api/collections',
          inlineCreateEndpoint: '/api/collections',
          displayField: 'name',
          valueField: 'collectionId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'name', label: 'Collection Name', type: 'text', required: true },
            { name: 'slug', label: 'Slug', type: 'text', required: true },
          ],
          hint: 'Limit promotion to products in a collection',
        },
      ],
    },
  ],
};

/**
 * Customer Form Configuration
 */
export const customerFormConfig = {
  sections: [
    {
      title: 'Customer Information',
      fields: [
        {
          name: 'firstName',
          label: 'First Name',
          type: 'text',
          required: true,
        },
        {
          name: 'lastName',
          label: 'Last Name',
          type: 'text',
          required: true,
        },
        {
          name: 'email',
          label: 'Email',
          type: 'email',
          required: true,
          placeholder: 'customer@example.com',
        },
        {
          name: 'phone',
          label: 'Phone',
          type: 'phone',
          placeholder: '+1 (555) 123-4567',
        },
      ],
    },
    {
      title: 'Account Settings',
      fields: [
        {
          name: 'loyaltyTier',
          label: 'Loyalty Tier',
          type: 'select',
          options: [
            { value: 'bronze', label: 'Bronze' },
            { value: 'silver', label: 'Silver' },
            { value: 'gold', label: 'Gold' },
            { value: 'platinum', label: 'Platinum' },
          ],
        },
        {
          name: 'loyaltyPoints',
          label: 'Loyalty Points',
          type: 'number',
          min: 0,
        },
        {
          name: 'isB2B',
          label: 'B2B Customer',
          type: 'checkbox',
          checkboxLabel: 'This is a business/wholesale customer',
        },
        {
          name: 'organizationId',
          label: 'Company/Organization',
          type: 'lookup',
          endpoint: '/api/organizations',
          inlineCreateEndpoint: '/api/organizations',
          displayField: 'displayName',
          valueField: 'organizationId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'displayName', label: 'Company Name', type: 'text', required: true },
            { name: 'organizationType', label: 'Type', type: 'select', options: ['Brand', 'Vendor', 'Customer'] },
          ],
          hint: 'For B2B customers',
        },
      ],
    },
    {
      title: 'Default Address',
      fields: [
        {
          name: 'address.street',
          label: 'Street Address',
          type: 'text',
          fullWidth: true,
        },
        {
          name: 'address.city',
          label: 'City',
          type: 'text',
        },
        {
          name: 'address.state',
          label: 'State/Province',
          type: 'text',
        },
        {
          name: 'address.postalCode',
          label: 'Postal Code',
          type: 'text',
        },
        {
          name: 'address.country',
          label: 'Country',
          type: 'select',
          options: [
            { value: 'US', label: 'United States' },
            { value: 'CA', label: 'Canada' },
            { value: 'GB', label: 'United Kingdom' },
            { value: 'AU', label: 'Australia' },
            { value: 'DE', label: 'Germany' },
            { value: 'FR', label: 'France' },
          ],
        },
      ],
    },
    {
      title: 'Segmentation',
      fields: [
        {
          name: 'segmentId',
          label: 'Assign to Segment',
          type: 'lookup',
          endpoint: '/api/customer-segments',
          inlineCreateEndpoint: '/api/customer-segments',
          displayField: 'name',
          valueField: 'customerSegmentId',
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'name', label: 'Segment Name', type: 'text', required: true },
            { name: 'code', label: 'Code', type: 'text', required: true },
          ],
        },
      ],
    },
  ],
};

/**
 * Organization Form Configuration
 */
export const organizationFormConfig = {
  sections: [
    {
      title: 'Organization Details',
      fields: [
        {
          name: 'displayName',
          label: 'Display Name',
          type: 'text',
          required: true,
        },
        {
          name: 'legalName',
          label: 'Legal Name',
          type: 'text',
        },
        {
          name: 'organizationType',
          label: 'Type',
          type: 'select',
          required: true,
          options: [
            { value: 'Brand', label: 'Brand' },
            { value: 'Vendor', label: 'Vendor' },
            { value: 'Supplier', label: 'Supplier' },
            { value: '3PL', label: '3PL Provider' },
            { value: 'Customer', label: 'Customer Organization' },
          ],
        },
      ],
    },
    {
      title: 'Tax & Legal',
      fields: [
        {
          name: 'taxId',
          label: 'Tax ID',
          type: 'text',
          placeholder: 'e.g., EIN or VAT number',
        },
        {
          name: 'countryCode',
          label: 'Country',
          type: 'select',
          options: [
            { value: 'US', label: 'United States' },
            { value: 'CA', label: 'Canada' },
            { value: 'GB', label: 'United Kingdom' },
            { value: 'AU', label: 'Australia' },
            { value: 'DE', label: 'Germany' },
            { value: 'FR', label: 'France' },
          ],
        },
      ],
    },
  ],
};

/**
 * Category Form Configuration
 */
export const categoryFormConfig = {
  sections: [
    {
      title: 'Category Details',
      fields: [
        {
          name: 'name',
          label: 'Category Name',
          type: 'text',
          required: true,
        },
        {
          name: 'slug',
          label: 'URL Slug',
          type: 'text',
          required: true,
          placeholder: 'category-name',
        },
        {
          name: 'departmentId',
          label: 'Department',
          type: 'lookup',
          endpoint: '/api/departments-catalog',
          inlineCreateEndpoint: '/api/departments-catalog',
          displayField: 'name',
          valueField: 'departmentId',
          required: true,
          allowInlineCreate: true,
          inlineCreateFields: [
            { name: 'name', label: 'Name', type: 'text', required: true },
            { name: 'slug', label: 'Slug', type: 'text', required: true },
          ],
        },
        {
          name: 'parentCategoryId',
          label: 'Parent Category',
          type: 'lookup',
          endpoint: '/api/categories',
          displayField: 'name',
          valueField: 'categoryId',
          allowInlineCreate: false,
          hint: 'Leave empty for top-level category',
        },
      ],
    },
  ],
};

/**
 * Collection Form Configuration
 */
export const collectionFormConfig = {
  sections: [
    {
      title: 'Collection Details',
      fields: [
        {
          name: 'name',
          label: 'Collection Name',
          type: 'text',
          required: true,
        },
        {
          name: 'slug',
          label: 'URL Slug',
          type: 'text',
          required: true,
          placeholder: 'collection-name',
        },
        {
          name: 'description',
          label: 'Description',
          type: 'textarea',
          fullWidth: true,
        },
      ],
    },
  ],
};

/**
 * Price List Form Configuration
 */
export const priceListFormConfig = {
  sections: [
    {
      title: 'Price List Details',
      fields: [
        {
          name: 'name',
          label: 'Name',
          type: 'text',
          required: true,
        },
        {
          name: 'currencyCode',
          label: 'Currency',
          type: 'select',
          required: true,
          options: [
            { value: 'USD', label: 'USD - US Dollar' },
            { value: 'EUR', label: 'EUR - Euro' },
            { value: 'GBP', label: 'GBP - British Pound' },
            { value: 'CAD', label: 'CAD - Canadian Dollar' },
          ],
        },
        {
          name: 'countryCode',
          label: 'Country',
          type: 'select',
          options: [
            { value: 'US', label: 'United States' },
            { value: 'CA', label: 'Canada' },
            { value: 'GB', label: 'United Kingdom' },
            { value: 'EU', label: 'European Union' },
          ],
        },
        {
          name: 'isDefault',
          label: 'Default',
          type: 'checkbox',
          checkboxLabel: 'Set as default price list',
        },
      ],
    },
    {
      title: 'Validity',
      fields: [
        {
          name: 'effectiveFrom',
          label: 'Effective From',
          type: 'datetime',
        },
        {
          name: 'effectiveTo',
          label: 'Effective To',
          type: 'datetime',
        },
      ],
    },
  ],
};

/**
 * Segment Form Configuration
 */
export const segmentFormConfig = {
  sections: [
    {
      title: 'Segment Details',
      fields: [
        {
          name: 'name',
          label: 'Segment Name',
          type: 'text',
          required: true,
          placeholder: 'e.g., VIP Customers',
        },
        {
          name: 'code',
          label: 'Code',
          type: 'text',
          required: true,
          placeholder: 'e.g., VIP',
        },
        {
          name: 'description',
          label: 'Description',
          type: 'textarea',
          fullWidth: true,
        },
      ],
    },
  ],
};

/**
 * Map of form configs by entity type
 */
export const formConfigsByEntity = {
  product: productFormConfig,
  promotion: promotionFormConfig,
  customer: customerFormConfig,
  organization: organizationFormConfig,
  category: categoryFormConfig,
  collection: collectionFormConfig,
  priceList: priceListFormConfig,
  segment: segmentFormConfig,
};

/**
 * Map of form configs by sub-section ID
 */
export const formConfigsBySubSection = {
  'products-all': productFormConfig,
  'products-categories': categoryFormConfig,
  'products-collections': collectionFormConfig,
  'pricing-lists': priceListFormConfig,
  'pricing-promotions': promotionFormConfig,
  'customers-accounts': customerFormConfig,
  'marketing-segments': segmentFormConfig,
  'system-organizations': organizationFormConfig,
};

/**
 * Get form config for a sub-section
 * @param {string} subSectionId
 * @returns {Object | null}
 */
export const getFormConfig = (subSectionId) => {
  return formConfigsBySubSection[subSectionId] || null;
};
