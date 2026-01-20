IF SCHEMA_ID('Core') IS NULL      EXEC('CREATE SCHEMA Core');
IF SCHEMA_ID('Security') IS NULL  EXEC('CREATE SCHEMA Security');
IF SCHEMA_ID('Customers') IS NULL EXEC('CREATE SCHEMA Customers');
IF SCHEMA_ID('Catalog') IS NULL   EXEC('CREATE SCHEMA Catalog');
IF SCHEMA_ID('Content') IS NULL   EXEC('CREATE SCHEMA Content');
IF SCHEMA_ID('Pricing') IS NULL   EXEC('CREATE SCHEMA Pricing');
IF SCHEMA_ID('Inventory') IS NULL EXEC('CREATE SCHEMA Inventory');
IF SCHEMA_ID('Stores') IS NULL    EXEC('CREATE SCHEMA Stores');
IF SCHEMA_ID('Sales') IS NULL     EXEC('CREATE SCHEMA Sales');
IF SCHEMA_ID('Shipping') IS NULL  EXEC('CREATE SCHEMA Shipping');
IF SCHEMA_ID('Payments') IS NULL  EXEC('CREATE SCHEMA Payments');
IF SCHEMA_ID('Returns') IS NULL   EXEC('CREATE SCHEMA Returns');
IF SCHEMA_ID('Marketing') IS NULL EXEC('CREATE SCHEMA Marketing');
IF SCHEMA_ID('Operations') IS NULL EXEC('CREATE SCHEMA Operations');
IF SCHEMA_ID('Analytics') IS NULL EXEC('CREATE SCHEMA Analytics');


/* ============================================
   CORE & SECURITY
   ============================================ */

CREATE TABLE Core.Organizations (
    OrganizationId        UNIQUEIDENTIFIER PRIMARY KEY,
    OrganizationType      VARCHAR(30) NOT NULL, -- 'RETAIL_BRAND','MARKETPLACE','VENDOR','3PL'
    LegalName             VARCHAR(256) NOT NULL,
    DisplayName           VARCHAR(256) NOT NULL,
    CountryCode           CHAR(2) NOT NULL,
    CreatedAt             DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt             DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_Organizations_DisplayName
    ON Core.Organizations (DisplayName);


CREATE TABLE Core.Users (
    UserId               UNIQUEIDENTIFIER PRIMARY KEY,
    OrganizationId       UNIQUEIDENTIFIER NULL,
    Email                VARCHAR(320) NOT NULL,
    PhonePrimaryE164     VARCHAR(32),
    PhoneSecondaryE164   VARCHAR(32),
    GivenName            VARCHAR(128) NOT NULL,
    FamilyName           VARCHAR(128) NOT NULL,
    CreatedAt            DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt            DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsActive             BIT NOT NULL DEFAULT 1
);


CREATE UNIQUE INDEX IX_Users_Email
    ON Core.Users (Email);


CREATE TABLE Security.Roles (
    RoleId              UNIQUEIDENTIFIER PRIMARY KEY,
    OrganizationScopeId UNIQUEIDENTIFIER, -- NULL = global
    Name                VARCHAR(100) NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
    CONSTRAINT UQ_Roles_OrgScope_Name UNIQUE (OrganizationScopeId, Name)
);

CREATE TABLE Security.Permissions (
    PermissionId UNIQUEIDENTIFIER PRIMARY KEY,
    Code         VARCHAR(120) NOT NULL UNIQUE,
    Description  VARCHAR(256),
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Security.RolePermissions (
    RoleId       UNIQUEIDENTIFIER NOT NULL,
    PermissionId UNIQUEIDENTIFIER NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (RoleId, PermissionId)
);


/* ============================================
   CUSTOMERS
   ============================================ */

CREATE TABLE Customers.CustomerAccounts (
    CustomerId            UNIQUEIDENTIFIER PRIMARY KEY,
    Email                 VARCHAR(320) NOT NULL,
    PhoneE164             VARCHAR(32),
    FirstName             VARCHAR(128) NOT NULL,
    LastName            VARCHAR(128) NOT NULL,
    DefaultAddressId      UNIQUEIDENTIFIER,
    LoyaltyTier           VARCHAR(30),
    Points                INTEGER NOT NULL DEFAULT 0,
    MarketingOptIn        BIT NOT NULL DEFAULT 0,
    IsBusiness            BIT NOT NULL DEFAULT 0,
    BusinessName          VARCHAR(256),
    TaxRegistrationNumber VARCHAR(64),
    CreatedAt             DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt             DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
    PasswordHash          VARBINARY(512) NULL,        -- NEVER store plain password
    PasswordSalt          VARBINARY(256) NULL,
    PasswordHashAlgorithm VARCHAR(50) NULL,           -- e.g. 'PBKDF2', 'Argon2'
    EmailVerified         BIT NOT NULL DEFAULT 0,     -- 0 = not verified, 1 = verified
    GoogleSubjectId       VARCHAR(128) NULL,          -- Google "sub" claim
    FacebookUserId        VARCHAR(128) NULL,
    LastLoginAt           DATETIME2(3) NULL,
    FailedLoginCount      INT NOT NULL DEFAULT 0,
    LockoutUntil          DATETIME2(3) NULL,          -- if you implement lockout    
);

CREATE UNIQUE INDEX IX_CustomerAccounts_Email
    ON Customers.CustomerAccounts (Email);


CREATE TABLE Customers.CustomerAddresses (
    AddressId    UNIQUEIDENTIFIER PRIMARY KEY,
    CustomerId   UNIQUEIDENTIFIER, -- NULL for generic addresses (orders, stores)
    Line1        VARCHAR(200) NOT NULL,
    Line2        VARCHAR(200),
    City         VARCHAR(100) NOT NULL,
    Region       VARCHAR(100),
    PostalCode   VARCHAR(20) NOT NULL,
    CountryCode  CHAR(2) NOT NULL,
    IsBusiness   BIT NOT NULL DEFAULT 0,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Customers.CustomerLists (
    ListId      UNIQUEIDENTIFIER PRIMARY KEY,
    CustomerId  UNIQUEIDENTIFIER NOT NULL,
    ListType    VARCHAR(20) NOT NULL, -- 'WISHLIST','REGISTRY'
    Name        VARCHAR(150) NOT NULL,
    CreatedAt   DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Customers.CustomerListItems (
    ListId           UNIQUEIDENTIFIER NOT NULL,
    ProductVariantId UNIQUEIDENTIFIER NOT NULL,
    Quantity         INTEGER NOT NULL DEFAULT 1,
    Note             VARCHAR(400),
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (ListId, ProductVariantId)
);


/* ============================================
   CATALOG
   ============================================ */

-- Level 1: Departments (Home, Food, Textile, Women, Men, Pets, Jewelry, etc.)
CREATE TABLE Catalog.Departments (
    DepartmentId UNIQUEIDENTIFIER PRIMARY KEY,
    Name         VARCHAR(200) NOT NULL,
    Slug         VARCHAR(200) NOT NULL,
    DisplayOrder INTEGER NOT NULL DEFAULT 0,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_Departments_Slug
    ON Catalog.Departments (Slug);


CREATE TABLE Catalog.ProductTypes (
    ProductTypeId UNIQUEIDENTIFIER PRIMARY KEY,
    Code          VARCHAR(50) NOT NULL,
    Name          VARCHAR(200) NOT NULL,
    Description   VARCHAR(400),
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_ProductTypes_Code
    ON Catalog.ProductTypes (Code);


-- Product = main item
CREATE TABLE Catalog.Products (
    ProductId               UNIQUEIDENTIFIER PRIMARY KEY,
    SkuRoot                 VARCHAR(50) NOT NULL,
    Slug                    VARCHAR(200) NOT NULL,
    Name                    VARCHAR(300) NOT NULL,
    Description             TEXT,
    CollectionName          VARCHAR(150),
    WarrantyDescription     TEXT,          -- product-level warranty text
    TaxCategoryId           UNIQUEIDENTIFIER,
    FreightClass            VARCHAR(30),   -- 'PARCEL','LTL','WHITE_GLOVE'
    Status                  VARCHAR(30) NOT NULL DEFAULT 'ACTIVE',
    HsCode                  VARCHAR(20),
    CountryOfOriginCode     CHAR(2) NOT NULL DEFAULT 'LK',
    UnitOfMeasure           VARCHAR(16) NOT NULL DEFAULT 'EA',
    ProductTypeId           UNIQUEIDENTIFIER,
    IsHazardousMaterial     BIT NOT NULL DEFAULT 0,
    IsPerishable            BIT NOT NULL DEFAULT 0,
    IsTemperatureControlled BIT NOT NULL DEFAULT 0,
    IsFragile               BIT NOT NULL DEFAULT 0,
    CreatedAt               DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt               DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_Products_Slug
    ON Catalog.Products (Slug);


-- Variant = specific SKU
CREATE TABLE Catalog.ProductVariants (
    ProductVariantId UNIQUEIDENTIFIER PRIMARY KEY,
    ProductId        UNIQUEIDENTIFIER NOT NULL,
    Sku              VARCHAR(64) NOT NULL,
    Barcode          VARCHAR(64),
    ColorName        VARCHAR(100),  -- e.g. 'Ocean Blue'
    ColorHex         CHAR(7),       -- e.g. '#1A73E8'
    FinishOptions    VARCHAR(200),  -- e.g. 'Matte', 'Glossy', 'Brushed'
    OptionJson       TEXT,          -- remaining JSON options
    WidthIn          DECIMAL(10,2),
    DepthIn          DECIMAL(10,2),
    HeightIn         DECIMAL(10,2),
    WeightLb         DECIMAL(10,2),
    MadeToOrder      BIT NOT NULL DEFAULT 0,
    LeadTimeDays     INTEGER,
    Status           VARCHAR(30) NOT NULL DEFAULT 'ACTIVE',
    CreatedAt        DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt        DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_ProductVariants_Sku
    ON Catalog.ProductVariants (Sku);


CREATE TABLE Catalog.ProductSuppliers (
    ProductSupplierId      UNIQUEIDENTIFIER PRIMARY KEY,
    ProductVariantId       UNIQUEIDENTIFIER NOT NULL,
    OrganizationId         UNIQUEIDENTIFIER NOT NULL,
    SupplierSku            VARCHAR(64),
    CostPrice              DECIMAL(19,4),
    MinimumOrderQuantity   INT NOT NULL DEFAULT 1,
    LeadTimeDays           INT,
    IsPreferred            BIT NOT NULL DEFAULT 0,
    Status                 VARCHAR(30) NOT NULL DEFAULT 'ACTIVE', -- for admin enable/disable
    CreatedAt              DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt              DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,

    CONSTRAINT UQ_ProductSuppliers_Variant_Org
        UNIQUE (ProductVariantId, OrganizationId)
);


CREATE TABLE Catalog.ProductAttributeDefinitions (
    ProductAttributeDefinitionId UNIQUEIDENTIFIER PRIMARY KEY,
    Code          VARCHAR(100) NOT NULL UNIQUE,
    Name          VARCHAR(200) NOT NULL,
    DataType      VARCHAR(20) NOT NULL ,-- 'TEXT','NUMBER','BIT','DATE',
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Catalog.ProductAttributeValues (
    ProductAttributeValueId       UNIQUEIDENTIFIER PRIMARY KEY,
    ProductAttributeDefinitionId  UNIQUEIDENTIFIER NOT NULL,
    ProductId                     UNIQUEIDENTIFIER,
    ProductVariantId              UNIQUEIDENTIFIER,
    ValueText                     TEXT,
    ValueNumber                   DECIMAL(38,10),
    ValueBIT                      BIT,
    ValueDate                     DATE,
	IsActive              BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_ProductAttributeValues_Target CHECK (
        (ProductId IS NOT NULL AND ProductVariantId IS NULL) OR
        (ProductId IS NULL AND ProductVariantId IS NOT NULL)
    )
);

-- Level 2+: Categories / Subcategories within a Department
CREATE TABLE Catalog.Categories (
    CategoryId       UNIQUEIDENTIFIER PRIMARY KEY,
    DepartmentId     UNIQUEIDENTIFIER NOT NULL,
    ParentCategoryId UNIQUEIDENTIFIER,
    Name             VARCHAR(200) NOT NULL,
    Slug             VARCHAR(200) NOT NULL,
    DisplayOrder     INTEGER NOT NULL DEFAULT 0,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_Categories_Slug
    ON Catalog.Categories (Slug);



    ALTER TABLE Catalog.Categories
ADD Title VARCHAR(200) NULL;


CREATE TABLE Catalog.ProductCategories (
    ProductId      UNIQUEIDENTIFIER NOT NULL,
    CategoryId     UNIQUEIDENTIFIER NOT NULL,
    IsPrimary      BIT NOT NULL DEFAULT 0,
    RowNumber      INT NULL,      -- layout helper for homepage/sections
    ColumnNumber   INT NULL,
    DisplayOrder   INT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (ProductId, CategoryId)
);

CREATE TABLE Catalog.ProductBundles (
    ProductBundleId UNIQUEIDENTIFIER PRIMARY KEY,
    ProductId       UNIQUEIDENTIFIER NOT NULL,
    Name            VARCHAR(200) NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Catalog.ProductBundleItems (
    ProductBundleId   UNIQUEIDENTIFIER NOT NULL,
    ProductVariantId  UNIQUEIDENTIFIER NOT NULL,
    Quantity          INTEGER NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (ProductBundleId, ProductVariantId)
);

CREATE TABLE Catalog.ProductMedia (
    ProductMediaId   UNIQUEIDENTIFIER PRIMARY KEY,
    ProductId        UNIQUEIDENTIFIER,
    ProductVariantId UNIQUEIDENTIFIER,
    MediaType        VARCHAR(30) NOT NULL, -- 'IMAGE','AR_MODEL','MANUAL','SWATCH'
    Url              VARCHAR(600) NOT NULL,
    AltText          VARCHAR(300),
    SortOrder        INTEGER NOT NULL DEFAULT 0,
	IsActive              BIT NOT NULL DEFAULT 1,
);

-- Product tags (for NEW, LIMITED, ONLINE_ONLY, etc.)
CREATE TABLE Catalog.ProductTags (
    ProductTagId UNIQUEIDENTIFIER PRIMARY KEY,
    ProductId    UNIQUEIDENTIFIER NOT NULL,
    TagCode      VARCHAR(50) NOT NULL,   -- e.g. 'NEW','LIMITED_EDITION'
    TagLabel     VARCHAR(100) NOT NULL,  -- human-readable label
    DisplayOrder INT NOT NULL DEFAULT 0,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_ProductTags_Product_TagCode
    ON Catalog.ProductTags (ProductId, TagCode);


/* ============================================
   CONTENT  (Collections only � Rooms removed)
   ============================================ */

CREATE TABLE Content.Collections (
    CollectionId UNIQUEIDENTIFIER PRIMARY KEY,
    Slug         VARCHAR(150) NOT NULL,
    Name         VARCHAR(200) NOT NULL,
    Description  TEXT,
    CreatedAt    DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_Collections_Slug
    ON Content.Collections (Slug);

CREATE TABLE Content.CollectionProducts (
    CollectionId UNIQUEIDENTIFIER NOT NULL,
    ProductId    UNIQUEIDENTIFIER NOT NULL,
    SortOrder    INTEGER NOT NULL DEFAULT 0,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (CollectionId, ProductId)
);


/* ============================================
   PRICING
   ============================================ */

CREATE TABLE Pricing.PriceLists (
    PriceListId   UNIQUEIDENTIFIER PRIMARY KEY,
    Name          VARCHAR(200) NOT NULL,
    CurrencyCode  CHAR(3) NOT NULL,
    CountryCode   CHAR(2),
    Channel       VARCHAR(20),
    ValidFrom     DATETIME2(3) NOT NULL,
    ValidTo       DATETIME2(3),
    IsDefault     BIT NOT NULL DEFAULT 0,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Pricing.PriceListItems (
    PriceListId      UNIQUEIDENTIFIER NOT NULL,
    ProductVariantId UNIQUEIDENTIFIER NOT NULL,
    UnitPrice        DECIMAL(19,4) NOT NULL,
    CompareAtPrice   DECIMAL(19,4),
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (PriceListId, ProductVariantId)
);

CREATE TABLE Pricing.Promotions (
    PromotionId   UNIQUEIDENTIFIER PRIMARY KEY,
    Code          VARCHAR(40) NOT NULL UNIQUE,
    Name          VARCHAR(200) NOT NULL,
    PromotionType VARCHAR(30) NOT NULL, -- 'PERCENT','AMOUNT','SHIPPING'
    Value         DECIMAL(19,4) NOT NULL,
    StartsAt      DATETIME2(3) NOT NULL,
    EndsAt        DATETIME2(3),
    Stackable     BIT NOT NULL DEFAULT 0,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Pricing.PromotionScopes (
    PromotionScopeId UNIQUEIDENTIFIER PRIMARY KEY,
    PromotionId      UNIQUEIDENTIFIER NOT NULL,
    ScopeType        VARCHAR(30) NOT NULL, -- 'PRODUCT','CATEGORY','COLLECTION','CUSTOMER_SEGMENT'
    ScopeReferenceId UNIQUEIDENTIFIER,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE INDEX IX_PromotionScopes_Promotion
    ON Pricing.PromotionScopes (PromotionId, ScopeType, ScopeReferenceId);

CREATE TABLE Pricing.TaxCategories (
    TaxCategoryId UNIQUEIDENTIFIER PRIMARY KEY,
    Code          VARCHAR(50) NOT NULL UNIQUE,
    Description   VARCHAR(200),
	IsActive              BIT NOT NULL DEFAULT 1,
);


/* ============================================
   INVENTORY & STORES
   ============================================ */

CREATE TABLE Inventory.Warehouses (
    WarehouseId UNIQUEIDENTIFIER PRIMARY KEY,
    Code        VARCHAR(50) NOT NULL,
    Name        VARCHAR(200) NOT NULL,
    CountryCode CHAR(2) NOT NULL,
    IsStore     BIT NOT NULL DEFAULT 0,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_Warehouses_Code
    ON Inventory.Warehouses (Code);


CREATE TABLE Stores.StoreLocations (
    StoreLocationId UNIQUEIDENTIFIER PRIMARY KEY,
    Code            VARCHAR(20) NOT NULL,
    Name            VARCHAR(150) NOT NULL,
    WarehouseId     UNIQUEIDENTIFIER NOT NULL,
    AddressId       UNIQUEIDENTIFIER,
    PhoneE164       VARCHAR(32),
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_StoreLocations_Code
    ON Stores.StoreLocations (Code);


CREATE TABLE Stores.StoreHours (
    StoreLocationId UNIQUEIDENTIFIER NOT NULL,
    DayOfWeek       SMALLINT NOT NULL, -- 0..6
    OpenTime        TIME NOT NULL,
    CloseTime       TIME NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (StoreLocationId, DayOfWeek)
);


CREATE TABLE Inventory.StockItems (
    WarehouseId         UNIQUEIDENTIFIER NOT NULL,
    ProductVariantId    UNIQUEIDENTIFIER NOT NULL,
    OnHandQuantity      INTEGER NOT NULL DEFAULT 0,
    ReservedQuantity    INTEGER NOT NULL DEFAULT 0,
    SafetyStockQuantity INTEGER NOT NULL DEFAULT 0,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (WarehouseId, ProductVariantId)

);

CREATE TABLE Inventory.InventoryReservations (
    InventoryReservationId UNIQUEIDENTIFIER PRIMARY KEY,
    WarehouseId            UNIQUEIDENTIFIER NOT NULL,
    ProductVariantId       UNIQUEIDENTIFIER NOT NULL,
    OrderId                UNIQUEIDENTIFIER,
    Quantity               INTEGER NOT NULL,
    Purpose                VARCHAR(20) NOT NULL, -- 'CART','ORDER','BOPIS'
    ExpiresAt              DATETIME2(3) NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
);

-- Lot / batch tracking
CREATE TABLE Inventory.Lots (
    LotId           UNIQUEIDENTIFIER PRIMARY KEY,
    ProductVariantId UNIQUEIDENTIFIER NOT NULL,
    LotNumber       VARCHAR(50) NOT NULL,
    ManufactureDate DATE,
    ExpirationDate  DATE,
    Notes           VARCHAR(400),
	IsActive              BIT NOT NULL DEFAULT 1,
    CONSTRAINT UQ_Lots_ProductVariant_LotNumber UNIQUE (ProductVariantId, LotNumber)
);

CREATE TABLE Inventory.LotStockItems (
    WarehouseId      UNIQUEIDENTIFIER NOT NULL,
    LotId            UNIQUEIDENTIFIER NOT NULL,
    OnHandQuantity   INTEGER NOT NULL DEFAULT 0,
    ReservedQuantity INTEGER NOT NULL DEFAULT 0,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (WarehouseId, LotId)
);


/* ============================================
   SALES (CART & ORDERS)
   ============================================ */

CREATE TABLE Sales.Carts (
    CartId        UNIQUEIDENTIFIER PRIMARY KEY,
    CustomerId    UNIQUEIDENTIFIER,
    SessionId     VARCHAR(64),
    CurrencyCode  CHAR(3) NOT NULL,
    CreatedAt     DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt     DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Sales.CartItems (
    CartId            UNIQUEIDENTIFIER NOT NULL,
    LineNumber        INTEGER NOT NULL,
    ProductVariantId  UNIQUEIDENTIFIER NOT NULL,
    Quantity          INTEGER NOT NULL,
    UnitPrice         DECIMAL(19,4) NOT NULL,
    ConfigurationJson TEXT,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (CartId, LineNumber)
);


CREATE TABLE Sales.Orders (
    OrderId           UNIQUEIDENTIFIER PRIMARY KEY,
    OrderNumber       VARCHAR(30) NOT NULL,
    CustomerId        UNIQUEIDENTIFIER,
    BillingAddressId  UNIQUEIDENTIFIER NOT NULL,
    ShippingAddressId UNIQUEIDENTIFIER NOT NULL,
    CurrencyCode      CHAR(3) NOT NULL,
    SubtotalAmount    DECIMAL(19,4) NOT NULL,
    ShippingAmount    DECIMAL(19,4) NOT NULL DEFAULT 0,
    TaxAmount         DECIMAL(19,4) NOT NULL DEFAULT 0,
    DiscountAmount    DECIMAL(19,4) NOT NULL DEFAULT 0,
    TotalAmount       DECIMAL(19,4),
    Channel           VARCHAR(20) NOT NULL DEFAULT 'WEB',
    FulfillmentType   VARCHAR(20) NOT NULL, -- 'SHIP','BOPIS','SFS'
    Status            VARCHAR(30) NOT NULL DEFAULT 'PENDING',
    PlacedAt          DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt         DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_Orders_OrderNumber
    ON Sales.Orders (OrderNumber);


CREATE TABLE Sales.OrderItems (
    OrderId          UNIQUEIDENTIFIER NOT NULL,
    LineNumber       INTEGER NOT NULL,
    ProductVariantId UNIQUEIDENTIFIER NOT NULL,
    Quantity         INTEGER NOT NULL,
    UnitPrice        DECIMAL(19,4) NOT NULL,
    LineDiscount     DECIMAL(19,4) NOT NULL DEFAULT 0,
    LineTotal        DECIMAL(19,4),
    Notes            VARCHAR(400),
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (OrderId, LineNumber)
);

CREATE TABLE Sales.OrderStatusHistory (
    OrderId         UNIQUEIDENTIFIER NOT NULL,
    SequenceNumber  INTEGER NOT NULL,
    Status          VARCHAR(30) NOT NULL,
    ChangedAt       DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ChangedByUserId UNIQUEIDENTIFIER,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (OrderId, SequenceNumber)
);

-- Promotions actually used on an order
CREATE TABLE Sales.OrderPromotions (
    OrderId        UNIQUEIDENTIFIER NOT NULL,
    PromotionId    UNIQUEIDENTIFIER NOT NULL,
    Code           VARCHAR(40) NOT NULL,
    DiscountAmount DECIMAL(19,4) NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (OrderId, PromotionId)
);

CREATE INDEX IX_OrderPromotions_Code
    ON Sales.OrderPromotions (Code);


/* ============================================
   SHIPPING
   ============================================ */

CREATE TABLE Shipping.ShippingCarriers (
    ShippingCarrierId UNIQUEIDENTIFIER PRIMARY KEY,
    Code              VARCHAR(40) NOT NULL,
    Name              VARCHAR(150) NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_ShippingCarriers_Code
    ON Shipping.ShippingCarriers (Code);


CREATE TABLE Shipping.ShippingChargeTypes (
    ShippingChargeTypeId UNIQUEIDENTIFIER PRIMARY KEY,
    Code                 VARCHAR(50) NOT NULL,
    Name                 VARCHAR(200) NOT NULL,
    Description          VARCHAR(400),
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_ShippingChargeTypes_Code
    ON Shipping.ShippingChargeTypes (Code);


CREATE TABLE Shipping.ShippingRateQuotes (
    ShippingRateQuoteId UNIQUEIDENTIFIER PRIMARY KEY,
    OrderId             UNIQUEIDENTIFIER NOT NULL,
    ServiceLevel        VARCHAR(40) NOT NULL,
    ShippingCarrierId   UNIQUEIDENTIFIER NOT NULL,
    Amount              DECIMAL(19,4) NOT NULL,
    CurrencyCode        CHAR(3) NOT NULL,
    ExpiresAt           DATETIME2(3) NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Shipping.ShippingRateQuoteCharges (
    ShippingRateQuoteChargeId UNIQUEIDENTIFIER PRIMARY KEY,
    ShippingRateQuoteId       UNIQUEIDENTIFIER NOT NULL,
    ShippingChargeTypeId      UNIQUEIDENTIFIER NOT NULL,
    Amount                    DECIMAL(19,4) NOT NULL,
    CurrencyCode              CHAR(3) NOT NULL,
    Description               VARCHAR(400),
	IsActive              BIT NOT NULL DEFAULT 1,
);


CREATE TABLE Shipping.DeliveryWindows (
    DeliveryWindowId UNIQUEIDENTIFIER PRIMARY KEY,
    OrderId          UNIQUEIDENTIFIER NOT NULL,
    StartAt          DATETIME2(3) NOT NULL,
    EndAt            DATETIME2(3) NOT NULL,
    Type             VARCHAR(20) NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
);


CREATE TABLE Shipping.Shipments (
    ShipmentId           UNIQUEIDENTIFIER PRIMARY KEY,
    OrderId              UNIQUEIDENTIFIER NOT NULL,
    WarehouseId          UNIQUEIDENTIFIER NOT NULL,
    ShippingCarrierId    UNIQUEIDENTIFIER NOT NULL,
    ServiceLevel         VARCHAR(40) NOT NULL,
    TrackingNumber       VARCHAR(100),
    Status               VARCHAR(30) NOT NULL DEFAULT 'CREATED',
    CreatedAt            DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    DeliveredAt          DATETIME2(3),
    Incoterm             VARCHAR(10) NOT NULL DEFAULT 'DAP',
    DeclaredValue        DECIMAL(19,4),
    DeclaredCurrencyCode CHAR(3),
    TransportMode        VARCHAR(10) NOT NULL DEFAULT 'SEA', -- 'AIR','SEA','LAND'
    PortOfLoadingCode    VARCHAR(10),
    PortOfLoadingName    VARCHAR(200),
    PortOfDischargeCode  VARCHAR(10),
    PortOfDischargeName  VARCHAR(200),
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Shipping.ShipmentItems (
    ShipmentId      UNIQUEIDENTIFIER NOT NULL,
    OrderId         UNIQUEIDENTIFIER NOT NULL,
    OrderLineNumber INTEGER NOT NULL,
    Quantity        INTEGER NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (ShipmentId, OrderId, OrderLineNumber)
);

CREATE TABLE Shipping.ShipmentItemLots (
    ShipmentId      UNIQUEIDENTIFIER NOT NULL,
    OrderId         UNIQUEIDENTIFIER NOT NULL,
    OrderLineNumber INTEGER NOT NULL,
    LotId           UNIQUEIDENTIFIER NOT NULL,
    Quantity        INTEGER NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (ShipmentId, OrderId, OrderLineNumber, LotId)
);

CREATE TABLE Shipping.ShipmentExportDocuments (
    ShipmentExportDocumentId UNIQUEIDENTIFIER PRIMARY KEY,
    ShipmentId               UNIQUEIDENTIFIER NOT NULL,
    DocumentType             VARCHAR(50) NOT NULL,
    DocumentUrl              VARCHAR(600) NOT NULL,
    CreatedAt                DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Shipping.ShipmentCharges (
    ShipmentChargeId     UNIQUEIDENTIFIER PRIMARY KEY,
    ShipmentId           UNIQUEIDENTIFIER NOT NULL,
    ShippingChargeTypeId UNIQUEIDENTIFIER NOT NULL,
    Amount               DECIMAL(19,4) NOT NULL,
    CurrencyCode         CHAR(3) NOT NULL,
    Description          VARCHAR(400),
    IsCustomerCharge     BIT NOT NULL DEFAULT 1,
	IsActive              BIT NOT NULL DEFAULT 1,
);


/* ============================================
   PAYMENTS
   ============================================ */

CREATE TABLE Payments.GiftCards (
    GiftCardId    UNIQUEIDENTIFIER PRIMARY KEY,
    Code          VARCHAR(32) NOT NULL,
    Balance       DECIMAL(19,4) NOT NULL,
    CurrencyCode  CHAR(3) NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_GiftCards_Code
    ON Payments.GiftCards (Code);


CREATE TABLE Payments.PaymentTransactions (
    PaymentTransactionId UNIQUEIDENTIFIER PRIMARY KEY,
    OrderId              UNIQUEIDENTIFIER NOT NULL,
    Method               VARCHAR(30) NOT NULL,
    Amount               DECIMAL(19,4) NOT NULL,
    CurrencyCode         CHAR(3) NOT NULL,
    Status               VARCHAR(30) NOT NULL DEFAULT 'AUTHORIZED',
    ProcessorReference   VARCHAR(200),
    OccurredAt           DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);


/* ============================================
   RETURNS / WARRANTY
   ============================================ */

CREATE TABLE Returns.ReturnRequests (
    ReturnRequestId UNIQUEIDENTIFIER PRIMARY KEY,
    OrderId         UNIQUEIDENTIFIER NOT NULL,
    ReasonCode      VARCHAR(40) NOT NULL,
    Status          VARCHAR(20) NOT NULL DEFAULT 'REQUESTED',
    CreatedAt       DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Returns.ReturnRequestItems (
    ReturnRequestId UNIQUEIDENTIFIER NOT NULL,
    OrderId         UNIQUEIDENTIFIER NOT NULL,
    OrderLineNumber INTEGER NOT NULL,
    Quantity        INTEGER NOT NULL,
    Action          VARCHAR(20) NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (ReturnRequestId, OrderId, OrderLineNumber)
);

CREATE TABLE Returns.Warranties (
    WarrantyId      UNIQUEIDENTIFIER PRIMARY KEY,
    OrderId         UNIQUEIDENTIFIER NOT NULL,
    OrderLineNumber INTEGER NOT NULL,
    TermMonths      INTEGER NOT NULL,
    StartedAt       DATETIME2(3) NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
);


/* ============================================
   MARKETING
   ============================================ */

CREATE TABLE Marketing.Subscriptions (
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    Channel    VARCHAR(20) NOT NULL,
    Status     VARCHAR(20) NOT NULL DEFAULT 'OPT_IN',
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (CustomerId, Channel)
);

CREATE TABLE Marketing.CustomerSegments (
    CustomerSegmentId UNIQUEIDENTIFIER PRIMARY KEY,
    Code              VARCHAR(60) NOT NULL,
    Name              VARCHAR(150) NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE UNIQUE INDEX IX_CustomerSegments_Code
    ON Marketing.CustomerSegments (Code);

CREATE TABLE Marketing.SegmentMembers (
    CustomerSegmentId UNIQUEIDENTIFIER NOT NULL,
    CustomerId        UNIQUEIDENTIFIER NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (CustomerSegmentId, CustomerId)
);


/* ============================================
   OPERATIONS (OUTBOX, AUDIT, DOCUMENTS, RECALLS)
   ============================================ */

CREATE TABLE Operations.OutboxEvents (
    OutboxEventId BIGINT IDENTITY(1,1) PRIMARY KEY,
    AggregateType VARCHAR(50) NOT NULL,
    AggregateId   UNIQUEIDENTIFIER NOT NULL,
    EventType     VARCHAR(100) NOT NULL,
    PayloadJson   TEXT NOT NULL,
    OccurredAt    DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ProcessedAt   DATETIME2(3),
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE INDEX IX_OutboxEvents_Unprocessed
    ON Operations.OutboxEvents (ProcessedAt);


CREATE TABLE Operations.AuditLogs (
    AuditLogId  BIGINT IDENTITY(1,1) PRIMARY KEY,
    UserId      UNIQUEIDENTIFIER,
    EntityType  VARCHAR(50) NOT NULL,
    EntityId    UNIQUEIDENTIFIER NOT NULL,
    Action      VARCHAR(30) NOT NULL,
    ChangesJson TEXT,
    CreatedAt   DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Operations.DocumentLinks (
    DocumentLinkId UNIQUEIDENTIFIER PRIMARY KEY,
    OwnerType      VARCHAR(30) NOT NULL,
    OwnerId        UNIQUEIDENTIFIER NOT NULL,
    Kind           VARCHAR(30) NOT NULL,
    Url            VARCHAR(600) NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE TABLE Operations.ProductRecalls (
    ProductRecallId UNIQUEIDENTIFIER PRIMARY KEY,
    RecallCode      VARCHAR(50) NOT NULL,
    Title           VARCHAR(200) NOT NULL,
    Description     TEXT,
    ProductVariantId UNIQUEIDENTIFIER,
    LotId           UNIQUEIDENTIFIER,
    Status          VARCHAR(20) NOT NULL DEFAULT 'OPEN',
    InitiatedBy     VARCHAR(200),
    InitiatedAt     DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ClosedAt        DATETIME2(3),
	IsActive              BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_ProductRecalls_Target CHECK (
        ProductVariantId IS NOT NULL OR LotId IS NOT NULL
    )
);


/* ============================================
   ANALYTICS
   ============================================ */

-- Sessions (with UTM, geo, device)
CREATE TABLE Analytics.Sessions (
    SessionId        VARCHAR(64) PRIMARY KEY,
    CustomerId       UNIQUEIDENTIFIER NULL,
    FirstSeenAt      DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    LastSeenAt       DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsNewVisitor     BIT NOT NULL DEFAULT 1,

    DeviceType       VARCHAR(20),
    CountryCode      CHAR(2),
    Region           VARCHAR(100),
    City             VARCHAR(100),

    LandingPageUrl   VARCHAR(600),
    LandingPageType  VARCHAR(50),

    UtmSource        VARCHAR(100),
    UtmMedium        VARCHAR(100),
    UtmCampaign      VARCHAR(150),
    UtmContent       VARCHAR(150),
    UtmTerm          VARCHAR(150),

    CreatedAt        DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE INDEX IX_Sessions_Customer
    ON Analytics.Sessions (CustomerId);

CREATE INDEX IX_Sessions_FirstSeen
    ON Analytics.Sessions (FirstSeenAt);


-- Search events
CREATE TABLE Analytics.SearchEvents (
    SearchEventId      BIGINT IDENTITY(1,1) PRIMARY KEY,
    SessionId          VARCHAR(64) NOT NULL,
    CustomerId         UNIQUEIDENTIFIER NULL,
    QueryText          VARCHAR(400) NOT NULL,
    FiltersJson        TEXT NULL,
    ResultsCount       INT NOT NULL,
    SelectedProductId  UNIQUEIDENTIFIER NULL,
    CreatedAt          DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE INDEX IX_SearchEvents_Session
    ON Analytics.SearchEvents (SessionId);

CREATE INDEX IX_SearchEvents_Query
    ON Analytics.SearchEvents (QueryText);


-- Visit events (page views, product views, cart, checkout)
CREATE TABLE Analytics.VisitEvents (
    VisitEventId     BIGINT IDENTITY(1,1) PRIMARY KEY,
    SessionId        VARCHAR(64) NOT NULL,
    CustomerId       UNIQUEIDENTIFIER NULL,

    EventType        VARCHAR(50) NOT NULL,
    PageType         VARCHAR(50) NULL,
    Url              VARCHAR(600) NOT NULL,
    ReferrerUrl      VARCHAR(600) NULL,

    ProductId        UNIQUEIDENTIFIER NULL,
    ProductVariantId UNIQUEIDENTIFIER NULL,
    OrderId          UNIQUEIDENTIFIER NULL,
    SearchEventId    BIGINT NULL,

    UserAgent        VARCHAR(300) NULL,
    IpAddress        VARCHAR(50) NULL,

    CreatedAt        DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE INDEX IX_VisitEvents_Session
    ON Analytics.VisitEvents (SessionId, CreatedAt);

CREATE INDEX IX_VisitEvents_Product
    ON Analytics.VisitEvents (ProductId);

CREATE INDEX IX_VisitEvents_EventType
    ON Analytics.VisitEvents (EventType, CreatedAt);


-- Experiments / A/B tests
CREATE TABLE Analytics.Experiments (
    ExperimentId  UNIQUEIDENTIFIER PRIMARY KEY,
    Code          VARCHAR(100) NOT NULL,
    Name          VARCHAR(200) NOT NULL,
    Description   VARCHAR(400),
    StartsAt      DATETIME2(3) NOT NULL,
    EndsAt        DATETIME2(3),
    IsActive      BIT NOT NULL DEFAULT 1
);

CREATE UNIQUE INDEX IX_Experiments_Code
    ON Analytics.Experiments (Code);


CREATE TABLE Analytics.ExperimentVariants (
    ExperimentVariantId UNIQUEIDENTIFIER PRIMARY KEY,
    ExperimentId        UNIQUEIDENTIFIER NOT NULL,
    Code                VARCHAR(50) NOT NULL,
    Name                VARCHAR(200) NOT NULL,
    AllocationPercent   DECIMAL(5,2),
	IsActive              BIT NOT NULL DEFAULT 1,
    CONSTRAINT UQ_ExperimentVariants_Experiment_Code
        UNIQUE (ExperimentId, Code)
);


CREATE TABLE Analytics.ExperimentExposures (
    ExperimentExposureId BIGINT IDENTITY(1,1) PRIMARY KEY,
    ExperimentVariantId  UNIQUEIDENTIFIER NOT NULL,
    SessionId            VARCHAR(64) NOT NULL,
    CustomerId           UNIQUEIDENTIFIER NULL,
    AssignedAt           DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE INDEX IX_ExperimentExposures_Variant
    ON Analytics.ExperimentExposures (ExperimentVariantId);

CREATE INDEX IX_ExperimentExposures_Session
    ON Analytics.ExperimentExposures (SessionId);


-- Recommendation tracking
CREATE TABLE Analytics.RecommendationImpressions (
    RecommendationImpressionId BIGINT IDENTITY(1,1) PRIMARY KEY,
    SessionId        VARCHAR(64) NOT NULL,
    CustomerId       UNIQUEIDENTIFIER NULL,
    AlgorithmCode    VARCHAR(100) NOT NULL,
    ContextType      VARCHAR(50) NOT NULL,
    ContextId        UNIQUEIDENTIFIER NULL,
    ProductId        UNIQUEIDENTIFIER NOT NULL,
    Position         INT NOT NULL,
    ShownAt          DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE INDEX IX_RecommendationImpressions_Session
    ON Analytics.RecommendationImpressions (SessionId);

CREATE INDEX IX_RecommendationImpressions_Product
    ON Analytics.RecommendationImpressions (ProductId);


CREATE TABLE Analytics.RecommendationClicks (
    RecommendationClickId      BIGINT IDENTITY(1,1) PRIMARY KEY,
    RecommendationImpressionId BIGINT NOT NULL,
    ClickedAt                  DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE INDEX IX_RecommendationClicks_Impression
    ON Analytics.RecommendationClicks (RecommendationImpressionId);


-- Error & performance
CREATE TABLE Analytics.ErrorEvents (
    ErrorEventId BIGINT IDENTITY(1,1) PRIMARY KEY,
    SessionId    VARCHAR(64) NULL,
    CustomerId   UNIQUEIDENTIFIER NULL,
    Severity     VARCHAR(20) NOT NULL,
    Source       VARCHAR(30) NOT NULL,
    ErrorCode    VARCHAR(100),
    Message      TEXT,
    Url          VARCHAR(600),
    UserAgent    VARCHAR(300),
    OccurredAt   DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE INDEX IX_ErrorEvents_Severity
    ON Analytics.ErrorEvents (Severity, OccurredAt);


CREATE TABLE Analytics.PerformanceEvents (
    PerformanceEventId        BIGINT IDENTITY(1,1) PRIMARY KEY,
    SessionId                 VARCHAR(64) NULL,
    PageType                  VARCHAR(50),
    Url                       VARCHAR(600) NOT NULL,
    LoadTimeMs                INT NOT NULL,
    FirstContentfulPaintMs    INT NULL,
    LargestContentfulPaintMs  INT NULL,
    CreatedAt                 DATETIME2(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IsActive              BIT NOT NULL DEFAULT 1,
);

CREATE INDEX IX_PerformanceEvents_Url
    ON Analytics.PerformanceEvents (Url);

CREATE INDEX IX_PerformanceEvents_LoadTime
    ON Analytics.PerformanceEvents (PageType, LoadTimeMs);


-- Daily KPI snapshots
CREATE TABLE Analytics.DailyKpiSnapshots (
    SnapshotDate      DATE NOT NULL,
    Channel           VARCHAR(20),
    CountryCode       CHAR(2),
    SessionsCount     INT NOT NULL,
    VisitorsCount     INT NOT NULL,
    OrdersCount       INT NOT NULL,
    RevenueAmount     DECIMAL(19,4) NOT NULL,
    CurrencyCode      CHAR(3) NOT NULL,
    NewCustomersCount INT NOT NULL,
	IsActive              BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (SnapshotDate, Channel, CountryCode)
);


/* ============================================
   FOREIGN KEYS
   ============================================ */

-- Security
ALTER TABLE Security.Roles
    ADD CONSTRAINT FK_Roles_OrganizationScope
        FOREIGN KEY (OrganizationScopeId) REFERENCES Core.Organizations (OrganizationId);

ALTER TABLE Security.RolePermissions
    ADD CONSTRAINT FK_RolePermissions_Role
        FOREIGN KEY (RoleId) REFERENCES Security.Roles (RoleId);

ALTER TABLE Security.RolePermissions
    ADD CONSTRAINT FK_RolePermissions_Permission
        FOREIGN KEY (PermissionId) REFERENCES Security.Permissions (PermissionId);


-- Customers
ALTER TABLE Customers.CustomerAddresses
    ADD CONSTRAINT FK_CustomerAddresses_CustomerAccounts
        FOREIGN KEY (CustomerId) REFERENCES Customers.CustomerAccounts (CustomerId);

ALTER TABLE Customers.CustomerAccounts
    ADD CONSTRAINT FK_CustomerAccounts_DefaultAddress
        FOREIGN KEY (DefaultAddressId) REFERENCES Customers.CustomerAddresses (AddressId);

ALTER TABLE Customers.CustomerLists
    ADD CONSTRAINT FK_CustomerLists_CustomerAccounts
        FOREIGN KEY (CustomerId) REFERENCES Customers.CustomerAccounts (CustomerId);

ALTER TABLE Customers.CustomerListItems
    ADD CONSTRAINT FK_CustomerListItems_CustomerLists
        FOREIGN KEY (ListId) REFERENCES Customers.CustomerLists (ListId);

ALTER TABLE Customers.CustomerListItems
    ADD CONSTRAINT FK_CustomerListItems_ProductVariants
        FOREIGN KEY (ProductVariantId) REFERENCES Catalog.ProductVariants (ProductVariantId);


-- Catalog
ALTER TABLE Catalog.Products
    ADD CONSTRAINT FK_Products_TaxCategories
        FOREIGN KEY (TaxCategoryId) REFERENCES Pricing.TaxCategories (TaxCategoryId);

ALTER TABLE Catalog.Products
    ADD CONSTRAINT FK_Products_ProductTypes
        FOREIGN KEY (ProductTypeId) REFERENCES Catalog.ProductTypes (ProductTypeId);

ALTER TABLE Catalog.ProductVariants
    ADD CONSTRAINT FK_ProductVariants_Products
        FOREIGN KEY (ProductId) REFERENCES Catalog.Products (ProductId);

ALTER TABLE Catalog.ProductAttributeValues
    ADD CONSTRAINT FK_ProductAttributeValues_Definition
        FOREIGN KEY (ProductAttributeDefinitionId)
        REFERENCES Catalog.ProductAttributeDefinitions (ProductAttributeDefinitionId);

ALTER TABLE Catalog.ProductAttributeValues
    ADD CONSTRAINT FK_ProductAttributeValues_Products
        FOREIGN KEY (ProductId) REFERENCES Catalog.Products (ProductId);

ALTER TABLE Catalog.ProductAttributeValues
    ADD CONSTRAINT FK_ProductAttributeValues_ProductVariants
        FOREIGN KEY (ProductVariantId) REFERENCES Catalog.ProductVariants (ProductVariantId);

ALTER TABLE Catalog.Categories
    ADD CONSTRAINT FK_Categories_Departments
        FOREIGN KEY (DepartmentId) REFERENCES Catalog.Departments (DepartmentId);

ALTER TABLE Catalog.Categories
    ADD CONSTRAINT FK_Categories_ParentCategory
        FOREIGN KEY (ParentCategoryId) REFERENCES Catalog.Categories (CategoryId);

ALTER TABLE Catalog.ProductCategories
    ADD CONSTRAINT FK_ProductCategories_Products
        FOREIGN KEY (ProductId) REFERENCES Catalog.Products (ProductId);

ALTER TABLE Catalog.ProductCategories
    ADD CONSTRAINT FK_ProductCategories_Categories
        FOREIGN KEY (CategoryId) REFERENCES Catalog.Categories (CategoryId);

ALTER TABLE Catalog.ProductBundles
    ADD CONSTRAINT FK_ProductBundles_Products
        FOREIGN KEY (ProductId) REFERENCES Catalog.Products (ProductId);

ALTER TABLE Catalog.ProductBundleItems
    ADD CONSTRAINT FK_ProductBundleItems_ProductBundles
        FOREIGN KEY (ProductBundleId) REFERENCES Catalog.ProductBundles (ProductBundleId);

ALTER TABLE Catalog.ProductBundleItems
    ADD CONSTRAINT FK_ProductBundleItems_ProductVariants
        FOREIGN KEY (ProductVariantId) REFERENCES Catalog.ProductVariants (ProductVariantId);

ALTER TABLE Catalog.ProductMedia
    ADD CONSTRAINT FK_ProductMedia_Products
        FOREIGN KEY (ProductId) REFERENCES Catalog.Products (ProductId);

ALTER TABLE Catalog.ProductMedia
    ADD CONSTRAINT FK_ProductMedia_ProductVariants
        FOREIGN KEY (ProductVariantId) REFERENCES Catalog.ProductVariants (ProductVariantId);

ALTER TABLE Catalog.ProductTags
    ADD CONSTRAINT FK_ProductTags_Products
        FOREIGN KEY (ProductId) REFERENCES Catalog.Products (ProductId);


-- Content
ALTER TABLE Content.CollectionProducts
    ADD CONSTRAINT FK_CollectionProducts_Collections
        FOREIGN KEY (CollectionId) REFERENCES Content.Collections (CollectionId);

ALTER TABLE Content.CollectionProducts
    ADD CONSTRAINT FK_CollectionProducts_Products
        FOREIGN KEY (ProductId) REFERENCES Catalog.Products (ProductId);


-- Pricing
ALTER TABLE Pricing.PriceListItems
    ADD CONSTRAINT FK_PriceListItems_PriceLists
        FOREIGN KEY (PriceListId) REFERENCES Pricing.PriceLists (PriceListId);

ALTER TABLE Pricing.PriceListItems
    ADD CONSTRAINT FK_PriceListItems_ProductVariants
        FOREIGN KEY (ProductVariantId) REFERENCES Catalog.ProductVariants (ProductVariantId);

ALTER TABLE Pricing.PromotionScopes
    ADD CONSTRAINT FK_PromotionScopes_Promotions
        FOREIGN KEY (PromotionId) REFERENCES Pricing.Promotions (PromotionId);


-- Inventory & Stores
ALTER TABLE Inventory.StockItems
    ADD CONSTRAINT FK_StockItems_ProductVariants
        FOREIGN KEY (ProductVariantId) REFERENCES Catalog.ProductVariants (ProductVariantId);

ALTER TABLE Inventory.InventoryReservations
    ADD CONSTRAINT FK_InventoryReservations_StockItems
        FOREIGN KEY (WarehouseId, ProductVariantId)
        REFERENCES Inventory.StockItems (WarehouseId, ProductVariantId);

ALTER TABLE Inventory.InventoryReservations
    ADD CONSTRAINT FK_InventoryReservations_Orders
        FOREIGN KEY (OrderId) REFERENCES Sales.Orders (OrderId);

ALTER TABLE Inventory.Lots
    ADD CONSTRAINT FK_Lots_ProductVariants
        FOREIGN KEY (ProductVariantId) REFERENCES Catalog.ProductVariants (ProductVariantId);

ALTER TABLE Inventory.LotStockItems
    ADD CONSTRAINT FK_LotStockItems_Warehouses
        FOREIGN KEY (WarehouseId) REFERENCES Inventory.Warehouses (WarehouseId);

ALTER TABLE Inventory.LotStockItems
    ADD CONSTRAINT FK_LotStockItems_Lots
        FOREIGN KEY (LotId) REFERENCES Inventory.Lots (LotId);

ALTER TABLE Stores.StoreLocations
    ADD CONSTRAINT FK_StoreLocations_Warehouses
        FOREIGN KEY (WarehouseId) REFERENCES Inventory.Warehouses (WarehouseId);

ALTER TABLE Stores.StoreLocations
    ADD CONSTRAINT FK_StoreLocations_CustomerAddresses
        FOREIGN KEY (AddressId) REFERENCES Customers.CustomerAddresses (AddressId);

ALTER TABLE Stores.StoreHours
    ADD CONSTRAINT FK_StoreHours_StoreLocations
        FOREIGN KEY (StoreLocationId) REFERENCES Stores.StoreLocations (StoreLocationId);


-- Sales
ALTER TABLE Sales.Carts
    ADD CONSTRAINT FK_Carts_CustomerAccounts
        FOREIGN KEY (CustomerId) REFERENCES Customers.CustomerAccounts (CustomerId);

ALTER TABLE Sales.CartItems
    ADD CONSTRAINT FK_CartItems_Carts
        FOREIGN KEY (CartId) REFERENCES Sales.Carts (CartId);

ALTER TABLE Sales.CartItems
    ADD CONSTRAINT FK_CartItems_ProductVariants
        FOREIGN KEY (ProductVariantId) REFERENCES Catalog.ProductVariants (ProductVariantId);

ALTER TABLE Sales.Orders
    ADD CONSTRAINT FK_Orders_CustomerAccounts
        FOREIGN KEY (CustomerId) REFERENCES Customers.CustomerAccounts (CustomerId);

ALTER TABLE Sales.Orders
    ADD CONSTRAINT FK_Orders_BillingAddress
        FOREIGN KEY (BillingAddressId) REFERENCES Customers.CustomerAddresses (AddressId);

ALTER TABLE Sales.Orders
    ADD CONSTRAINT FK_Orders_ShippingAddress
        FOREIGN KEY (ShippingAddressId) REFERENCES Customers.CustomerAddresses (AddressId);

ALTER TABLE Sales.OrderItems
    ADD CONSTRAINT FK_OrderItems_Orders
        FOREIGN KEY (OrderId) REFERENCES Sales.Orders (OrderId);

ALTER TABLE Sales.OrderItems
    ADD CONSTRAINT FK_OrderItems_ProductVariants
        FOREIGN KEY (ProductVariantId) REFERENCES Catalog.ProductVariants (ProductVariantId);

ALTER TABLE Sales.OrderStatusHistory
    ADD CONSTRAINT FK_OrderStatusHistory_Orders
        FOREIGN KEY (OrderId) REFERENCES Sales.Orders (OrderId);

ALTER TABLE Sales.OrderPromotions
    ADD CONSTRAINT FK_OrderPromotions_Orders
        FOREIGN KEY (OrderId) REFERENCES Sales.Orders (OrderId);

ALTER TABLE Sales.OrderPromotions
    ADD CONSTRAINT FK_OrderPromotions_Promotions
        FOREIGN KEY (PromotionId) REFERENCES Pricing.Promotions (PromotionId);


-- Shipping
ALTER TABLE Shipping.ShippingRateQuotes
    ADD CONSTRAINT FK_ShippingRateQuotes_Orders
        FOREIGN KEY (OrderId) REFERENCES Sales.Orders (OrderId);

ALTER TABLE Shipping.ShippingRateQuotes
    ADD CONSTRAINT FK_ShippingRateQuotes_ShippingCarriers
        FOREIGN KEY (ShippingCarrierId) REFERENCES Shipping.ShippingCarriers (ShippingCarrierId);

ALTER TABLE Shipping.ShippingRateQuoteCharges
    ADD CONSTRAINT FK_ShippingRateQuoteCharges_ShippingRateQuotes
        FOREIGN KEY (ShippingRateQuoteId) REFERENCES Shipping.ShippingRateQuotes (ShippingRateQuoteId);

ALTER TABLE Shipping.ShippingRateQuoteCharges
    ADD CONSTRAINT FK_ShippingRateQuoteCharges_ShippingChargeTypes
        FOREIGN KEY (ShippingChargeTypeId) REFERENCES Shipping.ShippingChargeTypes (ShippingChargeTypeId);

ALTER TABLE Shipping.DeliveryWindows
    ADD CONSTRAINT FK_DeliveryWindows_Orders
        FOREIGN KEY (OrderId) REFERENCES Sales.Orders (OrderId);

ALTER TABLE Shipping.Shipments
    ADD CONSTRAINT FK_Shipments_Orders
        FOREIGN KEY (OrderId) REFERENCES Sales.Orders (OrderId);

ALTER TABLE Shipping.Shipments
    ADD CONSTRAINT FK_Shipments_Warehouses
        FOREIGN KEY (WarehouseId) REFERENCES Inventory.Warehouses (WarehouseId);

ALTER TABLE Shipping.Shipments
    ADD CONSTRAINT FK_Shipments_ShippingCarriers
        FOREIGN KEY (ShippingCarrierId) REFERENCES Shipping.ShippingCarriers (ShippingCarrierId);

ALTER TABLE Shipping.ShipmentItems
    ADD CONSTRAINT FK_ShipmentItems_Shipments
        FOREIGN KEY (ShipmentId) REFERENCES Shipping.Shipments (ShipmentId);

ALTER TABLE Shipping.ShipmentItems
    ADD CONSTRAINT FK_ShipmentItems_OrderItems
        FOREIGN KEY (OrderId, OrderLineNumber)
        REFERENCES Sales.OrderItems (OrderId, LineNumber);

ALTER TABLE Shipping.ShipmentItemLots
    ADD CONSTRAINT FK_ShipmentItemLots_ShipmentItems
        FOREIGN KEY (ShipmentId, OrderId, OrderLineNumber)
        REFERENCES Shipping.ShipmentItems (ShipmentId, OrderId, OrderLineNumber);

ALTER TABLE Shipping.ShipmentItemLots
    ADD CONSTRAINT FK_ShipmentItemLots_Lots
        FOREIGN KEY (LotId) REFERENCES Inventory.Lots (LotId);

ALTER TABLE Shipping.ShipmentExportDocuments
    ADD CONSTRAINT FK_ShipmentExportDocuments_Shipments
        FOREIGN KEY (ShipmentId) REFERENCES Shipping.Shipments (ShipmentId);

ALTER TABLE Shipping.ShipmentCharges
    ADD CONSTRAINT FK_ShipmentCharges_Shipments
        FOREIGN KEY (ShipmentId) REFERENCES Shipping.Shipments (ShipmentId);

ALTER TABLE Shipping.ShipmentCharges
    ADD CONSTRAINT FK_ShipmentCharges_ShippingChargeTypes
        FOREIGN KEY (ShippingChargeTypeId) REFERENCES Shipping.ShippingChargeTypes (ShippingChargeTypeId);


-- Payments
ALTER TABLE Payments.PaymentTransactions
    ADD CONSTRAINT FK_PaymentTransactions_Orders
        FOREIGN KEY (OrderId) REFERENCES Sales.Orders (OrderId);


-- Returns & Warranties
ALTER TABLE Returns.ReturnRequests
    ADD CONSTRAINT FK_ReturnRequests_Orders
        FOREIGN KEY (OrderId) REFERENCES Sales.Orders (OrderId);

ALTER TABLE Returns.ReturnRequestItems
    ADD CONSTRAINT FK_ReturnRequestItems_ReturnRequests
        FOREIGN KEY (ReturnRequestId) REFERENCES Returns.ReturnRequests (ReturnRequestId);

ALTER TABLE Returns.ReturnRequestItems
    ADD CONSTRAINT FK_ReturnRequestItems_OrderItems
        FOREIGN KEY (OrderId, OrderLineNumber)
        REFERENCES Sales.OrderItems (OrderId, LineNumber);

ALTER TABLE Returns.Warranties
    ADD CONSTRAINT FK_Warranties_OrderItems
        FOREIGN KEY (OrderId, OrderLineNumber)
        REFERENCES Sales.OrderItems (OrderId, LineNumber);


-- Marketing
ALTER TABLE Marketing.Subscriptions
    ADD CONSTRAINT FK_Subscriptions_CustomerAccounts
        FOREIGN KEY (CustomerId) REFERENCES Customers.CustomerAccounts (CustomerId);

ALTER TABLE Marketing.SegmentMembers
    ADD CONSTRAINT FK_SegmentMembers_CustomerSegments
        FOREIGN KEY (CustomerSegmentId) REFERENCES Marketing.CustomerSegments (CustomerSegmentId);

ALTER TABLE Marketing.SegmentMembers
    ADD CONSTRAINT FK_SegmentMembers_CustomerAccounts
        FOREIGN KEY (CustomerId) REFERENCES Customers.CustomerAccounts (CustomerId);


-- Operations
ALTER TABLE Operations.AuditLogs
    ADD CONSTRAINT FK_AuditLogs_Users
        FOREIGN KEY (UserId) REFERENCES Core.Users (UserId);

ALTER TABLE Operations.ProductRecalls
    ADD CONSTRAINT FK_ProductRecalls_ProductVariants
        FOREIGN KEY (ProductVariantId) REFERENCES Catalog.ProductVariants (ProductVariantId);

ALTER TABLE Operations.ProductRecalls
    ADD CONSTRAINT FK_ProductRecalls_Lots
        FOREIGN KEY (LotId) REFERENCES Inventory.Lots (LotId);


-- Analytics
ALTER TABLE Analytics.Sessions
    ADD CONSTRAINT FK_AnalyticsSessions_Customers
        FOREIGN KEY (CustomerId) REFERENCES Customers.CustomerAccounts (CustomerId);

ALTER TABLE Analytics.SearchEvents
    ADD CONSTRAINT FK_SearchEvents_Sessions
        FOREIGN KEY (SessionId) REFERENCES Analytics.Sessions (SessionId);

ALTER TABLE Analytics.SearchEvents
    ADD CONSTRAINT FK_SearchEvents_Customers
        FOREIGN KEY (CustomerId) REFERENCES Customers.CustomerAccounts (CustomerId);

ALTER TABLE Analytics.SearchEvents
    ADD CONSTRAINT FK_SearchEvents_SelectedProduct
        FOREIGN KEY (SelectedProductId) REFERENCES Catalog.Products (ProductId);

ALTER TABLE Analytics.VisitEvents
    ADD CONSTRAINT FK_VisitEvents_Sessions
        FOREIGN KEY (SessionId) REFERENCES Analytics.Sessions (SessionId);

ALTER TABLE Analytics.VisitEvents
    ADD CONSTRAINT FK_VisitEvents_Customers
        FOREIGN KEY (CustomerId) REFERENCES Customers.CustomerAccounts (CustomerId);

ALTER TABLE Analytics.VisitEvents
    ADD CONSTRAINT FK_VisitEvents_Products
        FOREIGN KEY (ProductId) REFERENCES Catalog.Products (ProductId);

ALTER TABLE Analytics.VisitEvents
    ADD CONSTRAINT FK_VisitEvents_ProductVariants
        FOREIGN KEY (ProductVariantId) REFERENCES Catalog.ProductVariants (ProductVariantId);

ALTER TABLE Analytics.VisitEvents
    ADD CONSTRAINT FK_VisitEvents_Orders
        FOREIGN KEY (OrderId) REFERENCES Sales.Orders (OrderId);

ALTER TABLE Analytics.VisitEvents
    ADD CONSTRAINT FK_VisitEvents_SearchEvents
        FOREIGN KEY (SearchEventId) REFERENCES Analytics.SearchEvents (SearchEventId);

ALTER TABLE Analytics.ExperimentVariants
    ADD CONSTRAINT FK_ExperimentVariants_Experiments
        FOREIGN KEY (ExperimentId) REFERENCES Analytics.Experiments (ExperimentId);

ALTER TABLE Analytics.ExperimentExposures
    ADD CONSTRAINT FK_ExperimentExposures_Variants
        FOREIGN KEY (ExperimentVariantId) REFERENCES Analytics.ExperimentVariants (ExperimentVariantId);

ALTER TABLE Analytics.ExperimentExposures
    ADD CONSTRAINT FK_ExperimentExposures_Sessions
        FOREIGN KEY (SessionId) REFERENCES Analytics.Sessions (SessionId);

ALTER TABLE Analytics.ExperimentExposures
    ADD CONSTRAINT FK_ExperimentExposures_Customers
        FOREIGN KEY (CustomerId) REFERENCES Customers.CustomerAccounts (CustomerId);

ALTER TABLE Analytics.RecommendationImpressions
    ADD CONSTRAINT FK_RecommendationImpressions_Sessions
        FOREIGN KEY (SessionId) REFERENCES Analytics.Sessions (SessionId);

ALTER TABLE Analytics.RecommendationImpressions
    ADD CONSTRAINT FK_RecommendationImpressions_Customers
        FOREIGN KEY (CustomerId) REFERENCES Customers.CustomerAccounts (CustomerId);

ALTER TABLE Analytics.RecommendationImpressions
    ADD CONSTRAINT FK_RecommendationImpressions_Products
        FOREIGN KEY (ProductId) REFERENCES Catalog.Products (ProductId);

ALTER TABLE Analytics.RecommendationClicks
    ADD CONSTRAINT FK_RecommendationClicks_Impressions
        FOREIGN KEY (RecommendationImpressionId) REFERENCES Analytics.RecommendationImpressions (RecommendationImpressionId);

ALTER TABLE Analytics.ErrorEvents
    ADD CONSTRAINT FK_ErrorEvents_Sessions
        FOREIGN KEY (SessionId) REFERENCES Analytics.Sessions (SessionId);

ALTER TABLE Analytics.ErrorEvents
    ADD CONSTRAINT FK_ErrorEvents_Customers
        FOREIGN KEY (CustomerId) REFERENCES Customers.CustomerAccounts (CustomerId);

ALTER TABLE Analytics.PerformanceEvents
    ADD CONSTRAINT FK_PerformanceEvents_Sessions
        FOREIGN KEY (SessionId) REFERENCES Analytics.Sessions (SessionId);

ALTER TABLE Catalog.ProductSuppliers
    ADD CONSTRAINT FK_ProductSuppliers_ProductVariants
        FOREIGN KEY (ProductVariantId)
        REFERENCES Catalog.ProductVariants (ProductVariantId);

ALTER TABLE Catalog.ProductSuppliers
    ADD CONSTRAINT FK_ProductSuppliers_Organizations
        FOREIGN KEY (OrganizationId)
        REFERENCES Core.Organizations (OrganizationId);




ALTER TABLE Core.Users
ADD CONSTRAINT FK_Users_Organizations
    FOREIGN KEY (OrganizationId)
    REFERENCES Core.Organizations (OrganizationId);

    ALTER TABLE Catalog.Categories
ADD Title VARCHAR(200) NULL;

IF OBJECT_ID('Catalog.SetCategoryActive_Cascade', 'P') IS NOT NULL
  DROP PROCEDURE Catalog.SetCategoryActive_Cascade;
GO

CREATE PROCEDURE Catalog.SetCategoryActive_Cascade
  @CategoryId UNIQUEIDENTIFIER,
  @IsActive BIT
AS
BEGIN
  SET NOCOUNT ON;
  BEGIN TRY
    BEGIN TRAN;

    -- 1) Update the category record (do not set UpdatedAt because column is absent)
    UPDATE Catalog.Categories
    SET IsActive = @IsActive
    WHERE CategoryId = @CategoryId;

    -- 2) Update the product-category associations for this category
    UPDATE Catalog.ProductCategories
    SET IsActive = @IsActive
    WHERE CategoryId = @CategoryId;

    -- 3) If deactivating: disable products that no longer have any active category association
    IF @IsActive = 0
    BEGIN
      UPDATE Catalog.Products
      SET IsActive = 0, UpdatedAt = SYSUTCDATETIME()
      WHERE ProductId IN (
        SELECT DISTINCT pc.ProductId
        FROM Catalog.ProductCategories pc
        WHERE pc.CategoryId = @CategoryId
      )
      AND NOT EXISTS (
        SELECT 1
        FROM Catalog.ProductCategories pc2
        JOIN Catalog.Categories c2 ON pc2.CategoryId = c2.CategoryId
        WHERE pc2.ProductId = Catalog.Products.ProductId
          AND pc2.IsActive = 1
          AND c2.IsActive = 1
      );
    END

    -- 4) If activating: optionally re-enable products that are linked to any active category
    IF @IsActive = 1
    BEGIN
      UPDATE Catalog.Products
      SET IsActive = 1, UpdatedAt = SYSUTCDATETIME()
      WHERE ProductId IN (
        SELECT DISTINCT pc.ProductId
        FROM Catalog.ProductCategories pc
        WHERE pc.CategoryId = @CategoryId
      );
    END

    COMMIT;
  END TRY
  BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    DECLARE @ErrMsg nvarchar(4000) = ERROR_MESSAGE();
    RAISERROR (@ErrMsg, 16, 1);
  END CATCH
END;
GO


/* ============================================
   SAMPLE DATA FOR E-COMMERCE SCHEMA
   ============================================ */

------------------------------------------------
-- CORE & SECURITY
------------------------------------------------

INSERT INTO Core.Organizations (
    OrganizationId, OrganizationType, LegalName, DisplayName, CountryCode,
    CreatedAt, UpdatedAt, IsActive
) VALUES
('00000000-0000-0000-0000-000000000001','RETAIL_BRAND','Lanka Home & Fresh (Pvt) Ltd','Lanka Home & Fresh','LK',
 '2025-01-01T09:00:00','2025-01-01T09:00:00',1),
('00000000-0000-0000-0000-000000000002','MARKETPLACE','Global Marketplace Ltd','Global Marketplace','LK',
 '2025-01-01T09:05:00','2025-01-01T09:05:00',1),
('00000000-0000-0000-0000-000000000003','3PL','Island Logistics 3PL','Island Logistics','LK',
 '2025-01-01T09:10:00','2025-01-01T09:10:00',1);


INSERT INTO Core.Users (
    UserId,
    OrganizationId,
    Email,
    PhonePrimaryE164,
    PhoneSecondaryE164,
    GivenName,
    FamilyName,
    CreatedAt,
    UpdatedAt,
    IsActive
) VALUES
-- Store Admin → Lanka Home & Fresh (Org 001)
('00000000-0000-0000-0000-000000000101',
 '00000000-0000-0000-0000-000000000001',
 'store.admin@demo.lk',
 '+94770000001', '+94770000011',
 'Store','Admin','2025-01-01T09:15:00','2025-01-01T09:15:00',1),

-- Marketing Manager → Global Marketplace (Org 002)
('00000000-0000-0000-0000-000000000102',
 '00000000-0000-0000-0000-000000000002',
 'marketing@demo.lk',
 '+94770000002', '+94770000012',
 'Marketing','Manager','2025-01-01T09:20:00','2025-01-01T09:20:00',1),

-- Operations Lead → Island Logistics 3PL (Org 003)
('00000000-0000-0000-0000-000000000103',
 '00000000-0000-0000-0000-000000000003',
 'ops@demo.lk',
 '+94770000003', '+94770000013',
 'Operations','Lead','2025-01-01T09:25:00','2025-01-01T09:25:00',1);


INSERT INTO Security.Permissions (PermissionId, Code, Description) VALUES
('00000000-0000-0000-0000-000000000301','ORDER_MANAGE','Create and update customer orders'),
('00000000-0000-0000-0000-000000000302','PRODUCT_MANAGE','Create and maintain catalog products'),
('00000000-0000-0000-0000-000000000303','CUSTOMER_SERVICE','View customer details and handle issues');


INSERT INTO Security.Roles (RoleId, OrganizationScopeId, Name) VALUES
('00000000-0000-0000-0000-000000000201','00000000-0000-0000-0000-000000000001','Admin'),
('00000000-0000-0000-0000-000000000202','00000000-0000-0000-0000-000000000001','Customer Service'),
('00000000-0000-0000-0000-000000000203',NULL,'Global Viewer');


INSERT INTO Security.RolePermissions (RoleId, PermissionId) VALUES
('00000000-0000-0000-0000-000000000201','00000000-0000-0000-0000-000000000301'),
('00000000-0000-0000-0000-000000000201','00000000-0000-0000-0000-000000000302'),
('00000000-0000-0000-0000-000000000201','00000000-0000-0000-0000-000000000303'),
('00000000-0000-0000-0000-000000000202','00000000-0000-0000-0000-000000000303'),
('00000000-0000-0000-0000-000000000203','00000000-0000-0000-0000-000000000302');



------------------------------------------------
-- PRICING: TAX CATEGORIES (for Products)
------------------------------------------------

INSERT INTO Pricing.TaxCategories (TaxCategoryId, Code, Description) VALUES
('00000000-0000-0000-0000-000000001801','STANDARD','Standard VAT rate'),
('00000000-0000-0000-0000-000000001802','ZERO_RATED_FOOD','Zero-rated essential food items'),
('00000000-0000-0000-0000-000000001803','LUXURY','Luxury goods higher rate');



------------------------------------------------
-- CATALOG: PRODUCT TYPES & DEPARTMENTS
------------------------------------------------

INSERT INTO Catalog.ProductTypes (ProductTypeId, Code, Name, Description) VALUES
('00000000-0000-0000-0000-000000000801','FURNITURE','Furniture','Indoor and outdoor furniture'),
('00000000-0000-0000-0000-000000000802','GROCERY_ITEM','Grocery Item','Packaged and fresh grocery items'),
('00000000-0000-0000-0000-000000000803','FASHION_APPAREL','Fashion & Apparel','Men, women and kids clothing');


INSERT INTO Catalog.Departments (DepartmentId, Name, Slug, DisplayOrder) VALUES
('00000000-0000-0000-0000-000000000701','FEATURED','featured',1),
('00000000-0000-0000-0000-000000000702','FRESH','fresh',2),
('00000000-0000-0000-0000-000000000703','HOME','home',3),
('00000000-0000-0000-0000-000000000704','GROCERY','grocery',4),
('00000000-0000-0000-0000-000000000705','WOMEN','women',5),
('00000000-0000-0000-0000-000000000706','BEAUTY','beauty',6),
('00000000-0000-0000-0000-000000000707','JEWELRY','jewelry',7),
('00000000-0000-0000-0000-000000000708','STATIONERY','stationery',8),
('00000000-0000-0000-0000-000000000709','KIDS','kids',9),
('00000000-0000-0000-0000-000000000710','PETS','pets',10),
('00000000-0000-0000-0000-000000000711','MEN','men',11);



------------------------------------------------
-- CATALOG: PRODUCTS & VARIANTS (HOME > FURNITURE)
------------------------------------------------

INSERT INTO Catalog.Products (
    ProductId, SkuRoot, Slug, Name, Description, CollectionName, WarrantyDescription,
    TaxCategoryId, FreightClass, Status, HsCode, CountryOfOriginCode, UnitOfMeasure,
    ProductTypeId, IsHazardousMaterial, IsPerishable, IsTemperatureControlled, IsFragile,
    CreatedAt, UpdatedAt
) VALUES
('00000000-0000-0000-0000-000000000901','DINING-TABLE-6','solid-wood-dining-table-6-seater',
 'Solid Wood Dining Table 6-Seater',
 'Premium rubberwood dining table with a natural finish, seats six comfortably.',
 'HOME','5 year structural warranty on frame.',
 '00000000-0000-0000-0000-000000001801','LTL','ACTIVE','940360','LK','EA',
 '00000000-0000-0000-0000-000000000801',0,0,0,1,
 '2025-01-01T10:00:00','2025-01-01T10:00:00'),
('00000000-0000-0000-0000-000000000902','OUTDOOR-TABLE-4','aluminium-outdoor-dining-table',
 'Aluminium Outdoor Dining Table',
 'Weather-resistant aluminium table suitable for balconies and gardens.',
 'HOME','2 year warranty against rust and structural defects.',
 '00000000-0000-0000-0000-000000001801','LTL','ACTIVE','940320','LK','EA',
 '00000000-0000-0000-0000-000000000801',0,0,0,1,
 '2025-01-01T10:10:00','2025-01-01T10:10:00'),
('00000000-0000-0000-0000-000000000903','SOFA-3S','modern-fabric-sofa-3-seater',
 'Modern Fabric Sofa 3-Seater',
 'Comfortable, stain-resistant fabric sofa with removable cushions.',
 'HOME','3 year warranty on frame and cushions.',
 '00000000-0000-0000-0000-000000001801','LTL','ACTIVE','940171','LK','EA',
 '00000000-0000-0000-0000-000000000801',0,0,0,1,
 '2025-01-01T10:20:00','2025-01-01T10:20:00');


INSERT INTO Catalog.ProductVariants (
    ProductVariantId, ProductId, Sku, Barcode, ColorName, ColorHex, FinishOptions,
    OptionJson, WidthIn, DepthIn, HeightIn, WeightLb,
    MadeToOrder, LeadTimeDays, Status, CreatedAt, UpdatedAt
) VALUES
('00000000-0000-0000-0000-000000001001','00000000-0000-0000-0000-000000000901',
 'DINING-6-OAK','4791234567890','Natural Oak','#C49A6C','Matte',
 '{ "topFinish": "Natural Oak", "legs": "Solid rubberwood" }',
 70.00, 35.00, 30.00, 120.00,
 0,7,'ACTIVE','2025-01-01T11:00:00','2025-01-01T11:00:00'),
('00000000-0000-0000-0000-000000001002','00000000-0000-0000-0000-000000000901',
 'DINING-6-WALNUT','4791234567891','Dark Walnut','#5C3A21','Semi-gloss',
 '{ "topFinish": "Walnut stain", "legs": "Solid rubberwood" }',
 70.00, 35.00, 30.00, 120.00,
 0,7,'ACTIVE','2025-01-01T11:05:00','2025-01-01T11:05:00'),
('00000000-0000-0000-0000-000000001003','00000000-0000-0000-0000-000000000901',
 'DINING-6-WHITE','4791234567892','Snow White','#F5F5F5','Glossy',
 '{ "topFinish": "White lacquer", "legs": "Solid rubberwood" }',
 70.00, 35.00, 30.00, 122.00,
 0,10,'ACTIVE','2025-01-01T11:10:00','2025-01-01T11:10:00'),
('00000000-0000-0000-0000-000000001004','00000000-0000-0000-0000-000000000902',
 'OUTDOOR-ALU-GREY','4791234567893','Graphite Grey','#808080','Matte',
 '{ "topFinish": "Powder-coated aluminium", "legs": "Aluminium" }',
 60.00, 32.00, 29.50, 65.00,
 0,5,'ACTIVE','2025-01-01T11:15:00','2025-01-01T11:15:00'),
('00000000-0000-0000-0000-000000001005','00000000-0000-0000-0000-000000000903',
 'SOFA-3S-GREY','4791234567894','Warm Grey','#777777','Textured',
 '{ "fabric": "Polyester blend", "legs": "Beech wood" }',
 80.00, 35.00, 34.00, 150.00,
 0,14,'ACTIVE','2025-01-01T11:20:00','2025-01-01T11:20:00');





 ------------------------------------------------
-- Catalog.ProductSuppliers
------------------------------------------------


 INSERT INTO Catalog.ProductSuppliers (
    ProductSupplierId, ProductVariantId, OrganizationId,
    SupplierSku, CostPrice, MinimumOrderQuantity, LeadTimeDays, IsPreferred
) VALUES
('00000000-0000-0000-0000-000000005001',
 '00000000-0000-0000-0000-000000001001', -- DINING-6-OAK
 '00000000-0000-0000-0000-000000000001', -- Lanka Home & Fresh
 'SUP-DINING-6-OAK', 60000.00, 5, 30, 1);



------------------------------------------------
-- CATALOG: ATTRIBUTES
------------------------------------------------

INSERT INTO Catalog.ProductAttributeDefinitions (
    ProductAttributeDefinitionId, Code, Name, DataType
) VALUES
('00000000-0000-0000-0000-000000001101','MATERIAL','Primary Material','TEXT'),
('00000000-0000-0000-0000-000000001102','SEATING_CAPACITY','Seating Capacity','NUMBER'),
('00000000-0000-0000-0000-000000001103','INDOOR_OUTDOOR','Indoor / Outdoor Use','TEXT');


INSERT INTO Catalog.ProductAttributeValues (
    ProductAttributeValueId, ProductAttributeDefinitionId, ProductId, ProductVariantId,
    ValueText, ValueNumber, ValueBIT, ValueDate
) VALUES
('00000000-0000-0000-0000-000000001201','00000000-0000-0000-0000-000000001101',
 '00000000-0000-0000-0000-000000000901',NULL,
 'Solid rubberwood',NULL,NULL,NULL),
('00000000-0000-0000-0000-000000001202','00000000-0000-0000-0000-000000001102',
 '00000000-0000-0000-0000-000000000901',NULL,
 NULL,6,NULL,NULL),
('00000000-0000-0000-0000-000000001203','00000000-0000-0000-0000-000000001103',
 '00000000-0000-0000-0000-000000000902',NULL,
 'Outdoor',NULL,NULL,NULL);



------------------------------------------------
-- CATALOG: CATEGORIES & PRODUCT CATEGORIES
------------------------------------------------

INSERT INTO Catalog.Categories (
    CategoryId, DepartmentId, ParentCategoryId, Name, Slug, DisplayOrder
) VALUES
('00000000-0000-0000-0000-000000001301','00000000-0000-0000-0000-000000000703',NULL,
 'Furniture','home-furniture',1),
('00000000-0000-0000-0000-000000001302','00000000-0000-0000-0000-000000000703',
 '00000000-0000-0000-0000-000000001301','Dining Tables','dining-tables',2),
('00000000-0000-0000-0000-000000001303','00000000-0000-0000-0000-000000000703',
 '00000000-0000-0000-0000-000000001301','Outdoor Tables','outdoor-tables',3);






INSERT INTO Catalog.Categories (
    CategoryId, DepartmentId, ParentCategoryId, Name, Slug, DisplayOrder
) VALUES
('00000000-0000-0000-0000-00000000F301', '00000000-0000-0000-0000-000000000701', NULL,
 'Featured Furniture', 'featured-furniture', 1),

('00000000-0000-0000-0000-00000000F302', '00000000-0000-0000-0000-000000000701',
 '00000000-0000-0000-0000-00000000F301', 'Top Dining Picks', 'featured-dining', 2),

('00000000-0000-0000-0000-00000000F303', '00000000-0000-0000-0000-000000000701',
 '00000000-0000-0000-0000-00000000F301', 'Top Sofa Picks', 'featured-sofas', 3);



INSERT INTO Catalog.ProductCategories (
    ProductId, CategoryId, IsPrimary, RowNumber, ColumnNumber, DisplayOrder
) VALUES
('00000000-0000-0000-0000-000000000901','00000000-0000-0000-0000-000000001302',1,1,1,1),
('00000000-0000-0000-0000-000000000902','00000000-0000-0000-0000-000000001303',1,1,2,2),
('00000000-0000-0000-0000-000000000903','00000000-0000-0000-0000-000000001301',1,2,1,3);


INSERT INTO Catalog.ProductCategories (
    ProductId, CategoryId, IsPrimary, RowNumber, ColumnNumber, DisplayOrder
) VALUES
('00000000-0000-0000-0000-000000000901','00000000-0000-0000-0000-00000000F302',1,1,1,1),
('00000000-0000-0000-0000-000000000902','00000000-0000-0000-0000-00000000F302',0,1,2,2),
('00000000-0000-0000-0000-000000000903','00000000-0000-0000-0000-00000000F303',1,2,1,3);

------------------------------------------------
-- CATALOG: BUNDLES, MEDIA, TAGS
------------------------------------------------

INSERT INTO Catalog.ProductBundles (ProductBundleId, ProductId, Name) VALUES
('00000000-0000-0000-0000-000000001401','00000000-0000-0000-0000-000000000901','Dining Table + Bench Set'),
('00000000-0000-0000-0000-000000001402','00000000-0000-0000-0000-000000000902','Outdoor Dining Set'),
('00000000-0000-0000-0000-000000001403','00000000-0000-0000-0000-000000000903','Living Room Starter Set');


INSERT INTO Catalog.ProductBundleItems (
    ProductBundleId, ProductVariantId, Quantity
) VALUES
('00000000-0000-0000-0000-000000001401','00000000-0000-0000-0000-000000001001',1),
('00000000-0000-0000-0000-000000001402','00000000-0000-0000-0000-000000001004',1),
('00000000-0000-0000-0000-000000001403','00000000-0000-0000-0000-000000001005',1);


INSERT INTO Catalog.ProductMedia (
    ProductMediaId, ProductId, ProductVariantId, MediaType, Url, AltText, SortOrder
) VALUES
('00000000-0000-0000-0000-000000001501','00000000-0000-0000-0000-000000000901',NULL,
 'IMAGE','/images/sectiontwo_1_1.jpg','Dining table lifestyle image',1),
('00000000-0000-0000-0000-000000001502','00000000-0000-0000-0000-000000000902','00000000-0000-0000-0000-000000001004',
 'IMAGE','/images/sectiontwo_1_1.jpg','Outdoor table on balcony',1),
('00000000-0000-0000-0000-000000001503','00000000-0000-0000-0000-000000000903','00000000-0000-0000-0000-000000001005',
 'IMAGE','/images/sectiontwo_1_1.jpg','Grey fabric sofa in living room',1);


INSERT INTO Catalog.ProductTags (
    ProductTagId, ProductId, TagCode, TagLabel, DisplayOrder
) VALUES
('00000000-0000-0000-0000-000000001601','00000000-0000-0000-0000-000000000901','NEW','New Arrival',1),
('00000000-0000-0000-0000-000000001602','00000000-0000-0000-0000-000000000902','OUTDOOR','Outdoor Exclusive',2),
('00000000-0000-0000-0000-000000001603','00000000-0000-0000-0000-000000000903','ONLINE_ONLY','Online Only',3);



------------------------------------------------
-- CONTENT: COLLECTIONS
------------------------------------------------

INSERT INTO Content.Collections (
    CollectionId, Slug, Name, Description, CreatedAt
) VALUES
('00000000-0000-0000-0000-000000001701','featured-home','Featured Home Picks',
 'Curated list of our most popular home essentials.','2025-01-01T12:00:00'),
('00000000-0000-0000-0000-000000001702','home-furniture-collection','Home Furniture Collection',
 'Best-selling dining tables and sofas for your living space.','2025-01-01T12:05:00'),
('00000000-0000-0000-0000-000000001703','fresh-arrivals','Fresh Arrivals',
 'Newly added products for this season.','2025-01-01T12:10:00');


INSERT INTO Content.CollectionProducts (
    CollectionId, ProductId, SortOrder
) VALUES
('00000000-0000-0000-0000-000000001701','00000000-0000-0000-0000-000000000901',1),
('00000000-0000-0000-0000-000000001702','00000000-0000-0000-0000-000000000902',1),
('00000000-0000-0000-0000-000000001703','00000000-0000-0000-0000-000000000903',1);



------------------------------------------------
-- PRICING: PRICE LISTS, ITEMS, PROMOTIONS
------------------------------------------------

INSERT INTO Pricing.PriceLists (
    PriceListId, Name, CurrencyCode, CountryCode, Channel, ValidFrom, ValidTo, IsDefault
) VALUES
('00000000-0000-0000-0000-000000001901','Default LKR Web','LKR','LK','WEB',
 '2025-01-01T00:00:00',NULL,1),
('00000000-0000-0000-0000-000000001902','Online Only Offers','LKR','LK','WEB',
 '2025-01-01T00:00:00',NULL,0),
('00000000-0000-0000-0000-000000001903','Staff Pricing','LKR','LK','WEB',
 '2025-01-01T00:00:00',NULL,0);


INSERT INTO Pricing.PriceListItems (
    PriceListId, ProductVariantId, UnitPrice, CompareAtPrice
) VALUES
('00000000-0000-0000-0000-000000001901','00000000-0000-0000-0000-000000001001',89500.00,99500.00),
('00000000-0000-0000-0000-000000001901','00000000-0000-0000-0000-000000001004',55900.00,55900.00),
('00000000-0000-0000-0000-000000001901','00000000-0000-0000-0000-000000001005',129900.00,149900.00);


INSERT INTO Pricing.Promotions (
    PromotionId, Code, Name, PromotionType, Value,
    StartsAt, EndsAt, Stackable
) VALUES
('00000000-0000-0000-0000-000000002001','FURNITURE10','10% Off Furniture','PERCENT',10.00,
 '2025-01-01T00:00:00',NULL,1),
('00000000-0000-0000-0000-000000002002','WELCOME500','Rs 500 Off First Order','AMOUNT',500.00,
 '2025-01-01T00:00:00',NULL,0),
('00000000-0000-0000-0000-000000002003','FREESHIP','Free Shipping Over 10k','SHIPPING',0.00,
 '2025-01-01T00:00:00',NULL,1);


INSERT INTO Pricing.PromotionScopes (
    PromotionScopeId, PromotionId, ScopeType, ScopeReferenceId
) VALUES
('00000000-0000-0000-0000-000000002101','00000000-0000-0000-0000-000000002001','CATEGORY','00000000-0000-0000-0000-000000001301'),
('00000000-0000-0000-0000-000000002102','00000000-0000-0000-0000-000000002002','CUSTOMER_SEGMENT','00000000-0000-0000-0000-000000004001'),
('00000000-0000-0000-0000-000000002103','00000000-0000-0000-0000-000000002003','COLLECTION','00000000-0000-0000-0000-000000001701');



------------------------------------------------
-- CUSTOMERS & ADDRESSES & LISTS
------------------------------------------------

INSERT INTO Customers.CustomerAccounts (
    CustomerId, Email, PhoneE164, GivenName, FamilyName, DefaultAddressId,
    LoyaltyTier, Points, MarketingOptIn, IsBusiness, BusinessName,
    TaxRegistrationNumber, CreatedAt, UpdatedAt
) VALUES
('00000000-0000-0000-0000-000000000401','amal.perera@example.com','+94771234567','Amal','Perera',NULL,
 'GOLD',1200,1,0,NULL,NULL,'2025-01-01T08:30:00','2025-01-01T08:30:00'),
('00000000-0000-0000-0000-000000000402','nisha.silva@example.com','+94771234568','Nisha','Silva',NULL,
 'SILVER',450,1,0,NULL,NULL,'2025-01-01T08:35:00','2025-01-01T08:35:00'),
('00000000-0000-0000-0000-000000000403','ravi.fernando@example.com','+94771234569','Ravi','Fernando',NULL,
 'BRONZE',50,0,1,'Ravi Traders','BR123456789','2025-01-01T08:40:00','2025-01-01T08:40:00');


INSERT INTO Customers.CustomerAddresses (
    AddressId, CustomerId, Line1, Line2, City, Region, PostalCode, CountryCode, IsBusiness
) VALUES
('00000000-0000-0000-0000-000000000501','00000000-0000-0000-0000-000000000401',
 '12 Flower Road','Apartment 5B','Colombo 07','Western','00700','LK',0),
('00000000-0000-0000-0000-000000000502','00000000-0000-0000-0000-000000000402',
 '45 Lake View Gardens',NULL,'Kandy','Central','20000','LK',0),
('00000000-0000-0000-0000-000000000503','00000000-0000-0000-0000-000000000403',
 '88 Galle Road','2nd Floor','Galle','Southern','80000','LK',1),
('00000000-0000-0000-0000-000000000504',NULL,
 '1 High Street','Ground Floor','Colombo 01','Western','00100','LK',1),
('00000000-0000-0000-0000-000000000505',NULL,
 '210 Peradeniya Road',NULL,'Kandy','Central','20040','LK',1);


UPDATE Customers.CustomerAccounts
SET DefaultAddressId = '00000000-0000-0000-0000-000000000501'
WHERE CustomerId = '00000000-0000-0000-0000-000000000401';

UPDATE Customers.CustomerAccounts
SET DefaultAddressId = '00000000-0000-0000-0000-000000000502'
WHERE CustomerId = '00000000-0000-0000-0000-000000000402';

UPDATE Customers.CustomerAccounts
SET DefaultAddressId = '00000000-0000-0000-0000-000000000503'
WHERE CustomerId = '00000000-0000-0000-0000-000000000403';


INSERT INTO Customers.CustomerLists (
    ListId, CustomerId, ListType, Name, CreatedAt
) VALUES
('00000000-0000-0000-0000-000000000601','00000000-0000-0000-0000-000000000401','WISHLIST','Amal''s Wishlist','2025-01-02T09:00:00'),
('00000000-0000-0000-0000-000000000602','00000000-0000-0000-0000-000000000402','REGISTRY','Nisha''s Home Registry','2025-01-02T09:05:00'),
('00000000-0000-0000-0000-000000000603','00000000-0000-0000-0000-000000000403','WISHLIST','Ravi''s Office Picks','2025-01-02T09:10:00');


INSERT INTO Customers.CustomerListItems (
    ListId, ProductVariantId, Quantity, Note
) VALUES
('00000000-0000-0000-0000-000000000601','00000000-0000-0000-0000-000000001001',1,'Preferred colour for dining room.'),
('00000000-0000-0000-0000-000000000602','00000000-0000-0000-0000-000000001004',1,'For balcony dinners.'),
('00000000-0000-0000-0000-000000000603','00000000-0000-0000-0000-000000001005',1,'Sofa for office reception.');



------------------------------------------------
-- INVENTORY & STORES
------------------------------------------------

INSERT INTO Inventory.Warehouses (
    WarehouseId, Code, Name, CountryCode, IsStore
) VALUES
('00000000-0000-0000-0000-000000002201','CMB-DC','Colombo Distribution Center','LK',0),
('00000000-0000-0000-0000-000000002202','KDY-DC','Kandy Distribution Center','LK',0),
('00000000-0000-0000-0000-000000002203','GL-STORE','Galle Flagship Store Backroom','LK',1);


INSERT INTO Inventory.Lots (
    LotId, ProductVariantId, LotNumber, ManufactureDate, ExpirationDate, Notes
) VALUES
('00000000-0000-0000-0000-000000002401','00000000-0000-0000-0000-000000001001','LOT-DINING-OAK-202501','2024-12-15','2034-12-31','Initial production batch for oak dining tables.'),
('00000000-0000-0000-0000-000000002402','00000000-0000-0000-0000-000000001004','LOT-OUTDOOR-GREY-202501','2024-12-20','2034-12-31','First batch of outdoor tables.'),
('00000000-0000-0000-0000-000000002403','00000000-0000-0000-0000-000000001005','LOT-SOFA-GREY-202501','2024-12-10','2034-12-31','First shipment of grey sofas.');


INSERT INTO Inventory.LotStockItems (
    WarehouseId, LotId, OnHandQuantity, ReservedQuantity
) VALUES
('00000000-0000-0000-0000-000000002201','00000000-0000-0000-0000-000000002401',10,2),
('00000000-0000-0000-0000-000000002201','00000000-0000-0000-0000-000000002402',8,1),
('00000000-0000-0000-0000-000000002202','00000000-0000-0000-0000-000000002403',5,0);


INSERT INTO Inventory.StockItems (
    WarehouseId, ProductVariantId, OnHandQuantity, ReservedQuantity, SafetyStockQuantity
) VALUES
('00000000-0000-0000-0000-000000002201','00000000-0000-0000-0000-000000001001',12,2,3),
('00000000-0000-0000-0000-000000002201','00000000-0000-0000-0000-000000001002',6,1,2),
('00000000-0000-0000-0000-000000002201','00000000-0000-0000-0000-000000001004',8,1,2),
('00000000-0000-0000-0000-000000002202','00000000-0000-0000-0000-000000001005',5,0,1);


INSERT INTO Stores.StoreLocations (
    StoreLocationId, Code, Name, WarehouseId, AddressId, PhoneE164
) VALUES
('00000000-0000-0000-0000-000000002501','CMB-001','Colombo Flagship Store','00000000-0000-0000-0000-000000002203','00000000-0000-0000-0000-000000000504','+94112345670'),
('00000000-0000-0000-0000-000000002502','KDY-001','Kandy City Store','00000000-0000-0000-0000-000000002202','00000000-0000-0000-0000-000000000505','+94812345671'),
('00000000-0000-0000-0000-000000002503','ONLINE-DC','Online Only Warehouse','00000000-0000-0000-0000-000000002201','00000000-0000-0000-0000-000000000504','+94112345672');


INSERT INTO Stores.StoreHours (
    StoreLocationId, DayOfWeek, OpenTime, CloseTime
) VALUES
('00000000-0000-0000-0000-000000002501',0,'09:00:00','21:00:00'),
('00000000-0000-0000-0000-000000002501',6,'10:00:00','22:00:00'),
('00000000-0000-0000-0000-000000002502',0,'09:00:00','20:00:00');



------------------------------------------------
-- SALES: CARTS & ORDERS
------------------------------------------------

INSERT INTO Sales.Carts (
    CartId, CustomerId, SessionId, CurrencyCode, CreatedAt, UpdatedAt
) VALUES
('00000000-0000-0000-0000-000000002601','00000000-0000-0000-0000-000000000401','sess-0001','LKR','2025-01-02T10:00:00','2025-01-02T10:10:00'),
('00000000-0000-0000-0000-000000002602','00000000-0000-0000-0000-000000000402','sess-0002','LKR','2025-01-02T10:05:00','2025-01-02T10:15:00'),
('00000000-0000-0000-0000-000000002603','00000000-0000-0000-0000-000000000403','sess-0003','LKR','2025-01-02T10:10:00','2025-01-02T10:20:00');


INSERT INTO Sales.CartItems (
    CartId, LineNumber, ProductVariantId, Quantity, UnitPrice, ConfigurationJson
) VALUES
('00000000-0000-0000-0000-000000002601',1,'00000000-0000-0000-0000-000000001001',1,89500.00,'{ "promotionApplied": false }'),
('00000000-0000-0000-0000-000000002602',1,'00000000-0000-0000-0000-000000001004',1,55900.00,'{ "giftWrap": true }'),
('00000000-0000-0000-0000-000000002603',1,'00000000-0000-0000-0000-000000001005',1,129900.00,'{ "deliveryPreference": "Evening" }');


INSERT INTO Sales.Orders (
    OrderId, OrderNumber, CustomerId, BillingAddressId, ShippingAddressId,
    CurrencyCode, SubtotalAmount, ShippingAmount, TaxAmount, DiscountAmount, TotalAmount,
    Channel, FulfillmentType, Status, PlacedAt, UpdatedAt
) VALUES
('00000000-0000-0000-0000-000000002701','WEB-20250102-0001',
 '00000000-0000-0000-0000-000000000401',
 '00000000-0000-0000-0000-000000000501','00000000-0000-0000-0000-000000000501',
 'LKR',89500.00,1500.00,13425.00,500.00,103925.00,
 'WEB','SHIP','PAID','2025-01-02T11:00:00','2025-01-02T11:05:00'),
('00000000-0000-0000-0000-000000002702','WEB-20250102-0002',
 '00000000-0000-0000-0000-000000000402',
 '00000000-0000-0000-0000-000000000502','00000000-0000-0000-0000-000000000502',
 'LKR',55900.00,0.00,8385.00,0.00,64285.00,
 'WEB','BOPIS','READY_FOR_PICKUP','2025-01-02T11:10:00','2025-01-02T11:15:00'),
('00000000-0000-0000-0000-000000002703','WEB-20250102-0003',
 '00000000-0000-0000-0000-000000000403',
 '00000000-0000-0000-0000-000000000503','00000000-0000-0000-0000-000000000503',
 'LKR',129900.00,2500.00,19485.00,12990.00,138895.00,
 'WEB','SFS','PAID','2025-01-02T11:20:00','2025-01-02T11:25:00');


INSERT INTO Sales.OrderItems (
    OrderId, LineNumber, ProductVariantId, Quantity, UnitPrice, LineDiscount, LineTotal, Notes
) VALUES
('00000000-0000-0000-0000-000000002701',1,'00000000-0000-0000-0000-000000001001',1,89500.00,500.00,89000.00,'Oak finish selected.'),
('00000000-0000-0000-0000-000000002702',1,'00000000-0000-0000-0000-000000001004',1,55900.00,0.00,55900.00,'Pickup from Kandy store.'),
('00000000-0000-0000-0000-000000002703',1,'00000000-0000-0000-0000-000000001005',1,129900.00,12990.00,116910.00,'Grey fabric with stain guard.');


INSERT INTO Sales.OrderStatusHistory (
    OrderId, SequenceNumber, Status, ChangedAt, ChangedByUserId
) VALUES
('00000000-0000-0000-0000-000000002701',1,'PAID','2025-01-02T11:05:00','00000000-0000-0000-0000-000000000101'),
('00000000-0000-0000-0000-000000002702',1,'READY_FOR_PICKUP','2025-01-02T11:20:00','00000000-0000-0000-0000-000000000102'),
('00000000-0000-0000-0000-000000002703',1,'PAID','2025-01-02T11:25:00','00000000-0000-0000-0000-000000000103');


INSERT INTO Sales.OrderPromotions (
    OrderId, PromotionId, Code, DiscountAmount
) VALUES
('00000000-0000-0000-0000-000000002701','00000000-0000-0000-0000-000000002001','FURNITURE10',500.00),
('00000000-0000-0000-0000-000000002702','00000000-0000-0000-0000-000000002003','FREESHIP',0.00),
('00000000-0000-0000-0000-000000002703','00000000-0000-0000-0000-000000002002','WELCOME500',12990.00);



------------------------------------------------
-- INVENTORY RESERVATIONS (link to orders)
------------------------------------------------

INSERT INTO Inventory.InventoryReservations (
    InventoryReservationId, WarehouseId, ProductVariantId, OrderId, Quantity, Purpose, ExpiresAt
) VALUES
('00000000-0000-0000-0000-000000002301','00000000-0000-0000-0000-000000002201','00000000-0000-0000-0000-000000001001',
 '00000000-0000-0000-0000-000000002701',1,'ORDER','2025-01-03T11:00:00'),
('00000000-0000-0000-0000-000000002302','00000000-0000-0000-0000-000000002201','00000000-0000-0000-0000-000000001004',
 '00000000-0000-0000-0000-000000002702',1,'ORDER','2025-01-03T11:10:00'),
('00000000-0000-0000-0000-000000002303','00000000-0000-0000-0000-000000002202','00000000-0000-0000-0000-000000001005',
 '00000000-0000-0000-0000-000000002703',1,'ORDER','2025-01-03T11:20:00');



------------------------------------------------
-- SHIPPING: CARRIERS, CHARGE TYPES, QUOTES
------------------------------------------------

INSERT INTO Shipping.ShippingCarriers (
    ShippingCarrierId, Code, Name
) VALUES
('00000000-0000-0000-0000-000000002801','DOMESTIC_POST','Sri Lanka Post'),
('00000000-0000-0000-0000-000000002802','LOCAL_COURIER','Colombo City Couriers'),
('00000000-0000-0000-0000-000000002803','DHL_EXPRESS','DHL Express');


INSERT INTO Shipping.ShippingChargeTypes (
    ShippingChargeTypeId, Code, Name, Description
) VALUES
('00000000-0000-0000-0000-000000002901','BASE_FREIGHT','Base Freight Charge','Base cost of transporting goods.'),
('00000000-0000-0000-0000-000000002902','FUEL_SURCHARGE','Fuel Surcharge','Variable surcharge linked to fuel prices.'),
('00000000-0000-0000-0000-000000002903','INSURANCE','Insurance','Shipment insurance charges.');


INSERT INTO Shipping.ShippingRateQuotes (
    ShippingRateQuoteId, OrderId, ServiceLevel, ShippingCarrierId, Amount, CurrencyCode, ExpiresAt
) VALUES
('00000000-0000-0000-0000-000000003001','00000000-0000-0000-0000-000000002701','STANDARD','00000000-0000-0000-0000-000000002801',1500.00,'LKR','2025-01-02T12:00:00'),
('00000000-0000-0000-0000-000000003002','00000000-0000-0000-0000-000000002702','PICKUP','00000000-0000-0000-0000-000000002802',0.00,'LKR','2025-01-02T12:00:00'),
('00000000-0000-0000-0000-000000003003','00000000-0000-0000-0000-000000002703','EXPRESS','00000000-0000-0000-0000-000000002803',2500.00,'LKR','2025-01-02T12:00:00');


INSERT INTO Shipping.ShippingRateQuoteCharges (
    ShippingRateQuoteChargeId, ShippingRateQuoteId, ShippingChargeTypeId, Amount, CurrencyCode, Description
) VALUES
('00000000-0000-0000-0000-000000003101','00000000-0000-0000-0000-000000003001','00000000-0000-0000-0000-000000002901',1300.00,'LKR','Base freight for standard delivery.'),
('00000000-0000-0000-0000-000000003102','00000000-0000-0000-0000-000000003001','00000000-0000-0000-0000-000000002902',200.00,'LKR','Fuel surcharge for standard delivery.'),
('00000000-0000-0000-0000-000000003103','00000000-0000-0000-0000-000000003003','00000000-0000-0000-0000-000000002901',2500.00,'LKR','Base freight for express delivery.');



------------------------------------------------
-- SHIPPING: DELIVERY WINDOWS & SHIPMENTS
------------------------------------------------

INSERT INTO Shipping.DeliveryWindows (
    DeliveryWindowId, OrderId, StartAt, EndAt, Type
) VALUES
('00000000-0000-0000-0000-000000003201','00000000-0000-0000-0000-000000002701','2025-01-04T09:00:00','2025-01-04T12:00:00','HOME_DELIVERY'),
('00000000-0000-0000-0000-000000003202','00000000-0000-0000-0000-000000002702','2025-01-03T10:00:00','2025-01-03T18:00:00','STORE_PICKUP'),
('00000000-0000-0000-0000-000000003203','00000000-0000-0000-0000-000000002703','2025-01-05T14:00:00','2025-01-05T18:00:00','HOME_DELIVERY');


INSERT INTO Shipping.Shipments (
    ShipmentId, OrderId, WarehouseId, ShippingCarrierId, ServiceLevel,
    TrackingNumber, Status, CreatedAt, DeliveredAt,
    Incoterm, DeclaredValue, DeclaredCurrencyCode, TransportMode,
    PortOfLoadingCode, PortOfLoadingName, PortOfDischargeCode, PortOfDischargeName
) VALUES
('00000000-0000-0000-0000-000000003301','00000000-0000-0000-0000-000000002701',
 '00000000-0000-0000-0000-000000002201','00000000-0000-0000-0000-000000002801','STANDARD',
 'CMBPOST123456','IN_TRANSIT','2025-01-03T09:00:00',NULL,
 'DAP',103925.00,'LKR','LAND',
 'CMB','Colombo','CMB','Colombo'),
('00000000-0000-0000-0000-000000003302','00000000-0000-0000-0000-000000002702',
 '00000000-0000-0000-0000-000000002202','00000000-0000-0000-0000-000000002802','PICKUP',
 'KDYCRT987654','READY_FOR_PICKUP','2025-01-02T15:00:00',NULL,
 'DAP',64285.00,'LKR','LAND',
 'KDY','Kandy','KDY','Kandy'),
('00000000-0000-0000-0000-000000003303','00000000-0000-0000-0000-000000002703',
 '00000000-0000-0000-0000-000000002203','00000000-0000-0000-0000-000000002803','EXPRESS',
 'DHL123456789','CREATED','2025-01-03T10:00:00',NULL,
 'DAP',138895.00,'LKR','AIR',
 'CMB','Colombo','CMB','Colombo');


INSERT INTO Shipping.ShipmentItems (
    ShipmentId, OrderId, OrderLineNumber, Quantity
) VALUES
('00000000-0000-0000-0000-000000003301','00000000-0000-0000-0000-000000002701',1,1),
('00000000-0000-0000-0000-000000003302','00000000-0000-0000-0000-000000002702',1,1),
('00000000-0000-0000-0000-000000003303','00000000-0000-0000-0000-000000002703',1,1);


INSERT INTO Shipping.ShipmentItemLots (
    ShipmentId, OrderId, OrderLineNumber, LotId, Quantity
) VALUES
('00000000-0000-0000-0000-000000003301','00000000-0000-0000-0000-000000002701',1,'00000000-0000-0000-0000-000000002401',1),
('00000000-0000-0000-0000-000000003302','00000000-0000-0000-0000-000000002702',1,'00000000-0000-0000-0000-000000002402',1),
('00000000-0000-0000-0000-000000003303','00000000-0000-0000-0000-000000002703',1,'00000000-0000-0000-0000-000000002403',1);


INSERT INTO Shipping.ShipmentExportDocuments (
    ShipmentExportDocumentId, ShipmentId, DocumentType, DocumentUrl, CreatedAt
) VALUES
('00000000-0000-0000-0000-000000003401','00000000-0000-0000-0000-000000003301','PACKING_LIST','/images/sectiontwo_1_1.jpg','2025-01-03T09:10:00'),
('00000000-0000-0000-0000-000000003402','00000000-0000-0000-0000-000000003302','INVOICE','/images/sectiontwo_1_1.jpg','2025-01-02T15:10:00'),
('00000000-0000-0000-0000-000000003403','00000000-0000-0000-0000-000000003303','AIRWAY_BILL','/images/sectiontwo_1_1.jpg','2025-01-03T10:10:00');


INSERT INTO Shipping.ShipmentCharges (
    ShipmentChargeId, ShipmentId, ShippingChargeTypeId, Amount, CurrencyCode, Description, IsCustomerCharge
) VALUES
('00000000-0000-0000-0000-000000003501','00000000-0000-0000-0000-000000003301','00000000-0000-0000-0000-000000002901',1500.00,'LKR','Customer shipping charge for standard delivery.',1),
('00000000-0000-0000-0000-000000003502','00000000-0000-0000-0000-000000003303','00000000-0000-0000-0000-000000002901',2500.00,'LKR','Customer shipping charge for express delivery.',1),
('00000000-0000-0000-0000-000000003503','00000000-0000-0000-0000-000000003303','00000000-0000-0000-0000-000000002903',300.00,'LKR','Insurance for high value shipment.',1);



------------------------------------------------
-- PAYMENTS
------------------------------------------------

INSERT INTO Payments.GiftCards (
    GiftCardId, Code, Balance, CurrencyCode
) VALUES
('00000000-0000-0000-0000-000000003601','GC-2025-0001',5000.00,'LKR'),
('00000000-0000-0000-0000-000000003602','GC-2025-0002',2500.00,'LKR'),
('00000000-0000-0000-0000-000000003603','GC-2025-0003',0.00,'LKR');


INSERT INTO Payments.PaymentTransactions (
    PaymentTransactionId, OrderId, Method, Amount, CurrencyCode, Status, ProcessorReference, OccurredAt
) VALUES
('00000000-0000-0000-0000-000000003701','00000000-0000-0000-0000-000000002701','CARD',103925.00,'LKR','CAPTURED','PAY-STRIPE-001','2025-01-02T11:05:00'),
('00000000-0000-0000-0000-000000003702','00000000-0000-0000-0000-000000002702','CARD',64285.00,'LKR','CAPTURED','PAY-STRIPE-002','2025-01-02T11:15:00'),
('00000000-0000-0000-0000-000000003703','00000000-0000-0000-0000-000000002703','CARD',138895.00,'LKR','CAPTURED','PAY-STRIPE-003','2025-01-02T11:25:00');



------------------------------------------------
-- RETURNS & WARRANTIES
------------------------------------------------

INSERT INTO Returns.ReturnRequests (
    ReturnRequestId, OrderId, ReasonCode, Status, CreatedAt
) VALUES
('00000000-0000-0000-0000-000000003801','00000000-0000-0000-0000-000000002701','DAMAGED','REQUESTED','2025-01-06T10:00:00'),
('00000000-0000-0000-0000-000000003802','00000000-0000-0000-0000-000000002702','NOT_AS_DESCRIBED','APPROVED','2025-01-06T11:00:00'),
('00000000-0000-0000-0000-000000003803','00000000-0000-0000-0000-000000002703','CHANGE_OF_MIND','REQUESTED','2025-01-06T12:00:00');


INSERT INTO Returns.ReturnRequestItems (
    ReturnRequestId, OrderId, OrderLineNumber, Quantity, Action
) VALUES
('00000000-0000-0000-0000-000000003801','00000000-0000-0000-0000-000000002701',1,1,'REFUND'),
('00000000-0000-0000-0000-000000003802','00000000-0000-0000-0000-000000002702',1,1,'REPLACE'),
('00000000-0000-0000-0000-000000003803','00000000-0000-0000-0000-000000002703',1,1,'STORE_CREDIT');


INSERT INTO Returns.Warranties (
    WarrantyId, OrderId, OrderLineNumber, TermMonths, StartedAt
) VALUES
('00000000-0000-0000-0000-000000003901','00000000-0000-0000-0000-000000002701',1,60,'2025-01-02T11:00:00'),
('00000000-0000-0000-0000-000000003902','00000000-0000-0000-0000-000000002702',1,24,'2025-01-02T11:10:00'),
('00000000-0000-0000-0000-000000003903','00000000-0000-0000-0000-000000002703',1,36,'2025-01-02T11:20:00');



------------------------------------------------
-- MARKETING
------------------------------------------------

INSERT INTO Marketing.Subscriptions (
    CustomerId, Channel, Status
) VALUES
('00000000-0000-0000-0000-000000000401','EMAIL','OPT_IN'),
('00000000-0000-0000-0000-000000000402','SMS','OPT_IN'),
('00000000-0000-0000-0000-000000000403','EMAIL','OPT_OUT');


INSERT INTO Marketing.CustomerSegments (
    CustomerSegmentId, Code, Name
) VALUES
('00000000-0000-0000-0000-000000004001','VIP','VIP Customers'),
('00000000-0000-0000-0000-000000004002','FURNITURE_BUYERS','Furniture Buyers'),
('00000000-0000-0000-0000-000000004003','NEW_CUSTOMERS','New Customers');


INSERT INTO Marketing.SegmentMembers (
    CustomerSegmentId, CustomerId
) VALUES
('00000000-0000-0000-0000-000000004001','00000000-0000-0000-0000-000000000401'),
('00000000-0000-0000-0000-000000004002','00000000-0000-0000-0000-000000000402'),
('00000000-0000-0000-0000-000000004003','00000000-0000-0000-0000-000000000403');



------------------------------------------------
-- OPERATIONS: OUTBOX, AUDIT, DOCUMENT LINKS, RECALLS
------------------------------------------------

INSERT INTO Operations.OutboxEvents (
    AggregateType, AggregateId, EventType, PayloadJson, OccurredAt, ProcessedAt
) VALUES
('Order','00000000-0000-0000-0000-000000002701','OrderPlaced','{ "orderNumber": "WEB-20250102-0001" }','2025-01-02T11:00:00','2025-01-02T11:01:00'),
('Order','00000000-0000-0000-0000-000000002702','OrderPlaced','{ "orderNumber": "WEB-20250102-0002" }','2025-01-02T11:10:00','2025-01-02T11:11:00'),
('Shipment','00000000-0000-0000-0000-000000003301','ShipmentCreated','{ "trackingNumber": "CMBPOST123456" }','2025-01-03T09:00:00',NULL);


INSERT INTO Operations.AuditLogs (
    UserId, EntityType, EntityId, Action, ChangesJson, CreatedAt
) VALUES
('00000000-0000-0000-0000-000000000101','PRODUCT','00000000-0000-0000-0000-000000000901','UPDATE','{ "priceChanged": true }','2025-01-01T12:30:00'),
('00000000-0000-0000-0000-000000000102','ORDER','00000000-0000-0000-0000-000000002701','UPDATE_STATUS','{ "from": "PENDING", "to": "PAID" }','2025-01-02T11:05:00'),
('00000000-0000-0000-0000-000000000103','CUSTOMER','00000000-0000-0000-0000-000000000403','UPDATE','{ "loyaltyTier": "BRONZE" }','2025-01-02T09:00:00');


INSERT INTO Operations.DocumentLinks (
    DocumentLinkId, OwnerType, OwnerId, Kind, Url
) VALUES
('00000000-0000-0000-0000-000000004301','ORDER','00000000-0000-0000-0000-000000002701','INVOICE_IMAGE','/images/sectiontwo_1_1.jpg'),
('00000000-0000-0000-0000-000000004302','PRODUCT','00000000-0000-0000-0000-000000000901','LIFESTYLE_IMAGE','/images/sectiontwo_1_1.jpg'),
('00000000-0000-0000-0000-000000004303','SHIPMENT','00000000-0000-0000-0000-000000003301','LABEL_IMAGE','/images/sectiontwo_1_1.jpg');


INSERT INTO Operations.ProductRecalls (
    ProductRecallId, RecallCode, Title, Description, ProductVariantId, LotId,
    Status, InitiatedBy, InitiatedAt, ClosedAt
) VALUES
('00000000-0000-0000-0000-000000004401','REC-OUTDOOR-2025-01','Outdoor Table Leg Issue',
 'Recall due to potential instability of certain outdoor table legs.',
 '00000000-0000-0000-0000-000000001004','00000000-0000-0000-0000-000000002402',
 'OPEN','Quality Team','2025-01-05T10:00:00',NULL),
('00000000-0000-0000-0000-000000004402','REC-SOFA-2025-01','Sofa Fabric Discolouration',
 'Recall for early batches of grey sofa fabric that may discolour.',
 '00000000-0000-0000-0000-000000001005','00000000-0000-0000-0000-000000002403',
 'OPEN','Quality Team','2025-01-06T10:00:00',NULL),
('00000000-0000-0000-0000-000000004403','REC-DINING-2024-12','Dining Table Finish Defect',
 'Limited recall for a small number of oak dining tables with finish issues.',
 '00000000-0000-0000-0000-000000001001','00000000-0000-0000-0000-000000002401',
 'CLOSED','Quality Team','2024-12-20T10:00:00','2025-01-10T10:00:00');



------------------------------------------------
-- ANALYTICS: SESSIONS
------------------------------------------------

INSERT INTO Analytics.Sessions (
    SessionId, CustomerId, FirstSeenAt, LastSeenAt, IsNewVisitor,
    DeviceType, CountryCode, Region, City,
    LandingPageUrl, LandingPageType,
    UtmSource, UtmMedium, UtmCampaign, UtmContent, UtmTerm,
    CreatedAt
) VALUES
('sess-0001','00000000-0000-0000-0000-000000000401',
 '2025-01-02T10:00:00','2025-01-02T10:20:00',1,
 'DESKTOP','LK','Western','Colombo',
 '/home','HOME',
 'google','cpc','home-furniture-jan','hero-banner','dining+table',
 '2025-01-02T10:00:00'),
('sess-0002','00000000-0000-0000-0000-000000000402',
 '2025-01-02T10:05:00','2025-01-02T10:25:00',1,
 'MOBILE','LK','Central','Kandy',
 '/collections/home','COLLECTION',
 'facebook','paid_social','home-refresh','carousel-1','sofa+sale',
 '2025-01-02T10:05:00'),
('sess-0003','00000000-0000-0000-0000-000000000403',
 '2025-01-02T10:10:00','2025-01-02T10:30:00',0,
 'TABLET','LK','Southern','Galle',
 '/product/solid-wood-dining-table-6-seater','PRODUCT',
 'email','newsletter','jan-launch','email-hero','home+bundle',
 '2025-01-02T10:10:00');



------------------------------------------------
-- ANALYTICS: SEARCH EVENTS (IDENTITY SET)
------------------------------------------------

SET IDENTITY_INSERT Analytics.SearchEvents ON;

INSERT INTO Analytics.SearchEvents (
    SearchEventId, SessionId, CustomerId, QueryText, FiltersJson,
    ResultsCount, SelectedProductId, CreatedAt
) VALUES
(1,'sess-0001','00000000-0000-0000-0000-000000000401',
 'dining table 6 seater','{ "department": "HOME", "priceRange": "50000-100000" }',
 12,'00000000-0000-0000-0000-000000000901','2025-01-02T10:05:00'),
(2,'sess-0002','00000000-0000-0000-0000-000000000402',
 'outdoor table','{ "department": "HOME", "tag": "OUTDOOR" }',
 5,'00000000-0000-0000-0000-000000000902','2025-01-02T10:15:00'),
(3,'sess-0003','00000000-0000-0000-0000-000000000403',
 'grey sofa','{ "department": "HOME", "color": "grey" }',
 8,'00000000-0000-0000-0000-000000000903','2025-01-02T10:18:00');

SET IDENTITY_INSERT Analytics.SearchEvents OFF;



------------------------------------------------
-- ANALYTICS: VISIT EVENTS
------------------------------------------------

INSERT INTO Analytics.VisitEvents (
    SessionId, CustomerId,
    EventType, PageType, Url, ReferrerUrl,
    ProductId, ProductVariantId, OrderId, SearchEventId,
    UserAgent, IpAddress, CreatedAt
) VALUES
('sess-0001','00000000-0000-0000-0000-000000000401',
 'PRODUCT_VIEW','PRODUCT','/product/solid-wood-dining-table-6-seater','/search?q=dining+table',
 '00000000-0000-0000-0000-000000000901','00000000-0000-0000-0000-000000001001','00000000-0000-0000-0000-000000002701',1,
 'Mozilla/5.0 (Windows NT 10.0)','203.94.76.10','2025-01-02T10:06:00'),
('sess-0002','00000000-0000-0000-0000-000000000402',
 'ADD_TO_CART','PRODUCT','/product/aluminium-outdoor-dining-table','/search?q=outdoor+table',
 '00000000-0000-0000-0000-000000000902','00000000-0000-0000-0000-000000001004','00000000-0000-0000-0000-000000002702',2,
 'Mozilla/5.0 (iPhone; CPU iPhone OS 17_0 like Mac OS X)','203.94.76.11','2025-01-02T10:16:00'),
('sess-0003','00000000-0000-0000-0000-000000000403',
 'CHECKOUT','CHECKOUT','/checkout','/cart',
 '00000000-0000-0000-0000-000000000903','00000000-0000-0000-0000-000000001005','00000000-0000-0000-0000-000000002703',3,
 'Mozilla/5.0 (Android 14; Tablet)','203.94.76.12','2025-01-02T10:22:00');



------------------------------------------------
-- ANALYTICS: EXPERIMENTS
------------------------------------------------

INSERT INTO Analytics.Experiments (
    ExperimentId, Code, Name, Description, StartsAt, EndsAt, IsActive
) VALUES
('00000000-0000-0000-0000-000000004501','HOMEPAGE_LAYOUT','Homepage Layout Test',
 'A/B test for hero banner layout.','2025-01-01T00:00:00',NULL,1),
('00000000-0000-0000-0000-000000004502','PRICE_BADGE','Price Badge Test',
 'Test different discount badge styles.','2025-01-01T00:00:00',NULL,1),
('00000000-0000-0000-0000-000000004503','RECO_ALGO','Recommendation Algorithm Test',
 'Compare two recommendation algorithms.','2025-01-01T00:00:00',NULL,1);


INSERT INTO Analytics.ExperimentVariants (
    ExperimentVariantId, ExperimentId, Code, Name, AllocationPercent
) VALUES
('00000000-0000-0000-0000-000000004601','00000000-0000-0000-0000-000000004501','A','Control Layout',50.00),
('00000000-0000-0000-0000-000000004602','00000000-0000-0000-0000-000000004502','BOLD','Bold Badge',50.00),
('00000000-0000-0000-0000-000000004603','00000000-0000-0000-0000-000000004503','ALGO_V1','Algorithm V1',100.00);


INSERT INTO Analytics.ExperimentExposures (
    ExperimentVariantId, SessionId, CustomerId, AssignedAt
) VALUES
('00000000-0000-0000-0000-000000004601','sess-0001','00000000-0000-0000-0000-000000000401','2025-01-02T10:01:00'),
('00000000-0000-0000-0000-000000004602','sess-0002','00000000-0000-0000-0000-000000000402','2025-01-02T10:06:00'),
('00000000-0000-0000-0000-000000004603','sess-0003','00000000-0000-0000-0000-000000000403','2025-01-02T10:11:00');



------------------------------------------------
-- ANALYTICS: RECOMMENDATIONS (IDENTITY SET)
------------------------------------------------

SET IDENTITY_INSERT Analytics.RecommendationImpressions ON;

INSERT INTO Analytics.RecommendationImpressions (
    RecommendationImpressionId, SessionId, CustomerId,
    AlgorithmCode, ContextType, ContextId, ProductId, Position, ShownAt
) VALUES
(1,'sess-0001','00000000-0000-0000-0000-000000000401',
 'HOME_RECO_V1','PRODUCT','00000000-0000-0000-0000-000000000901','00000000-0000-0000-0000-000000000902',1,'2025-01-02T10:07:00'),
(2,'sess-0002','00000000-0000-0000-0000-000000000402',
 'HOME_RECO_V1','CART','00000000-0000-0000-0000-000000002602','00000000-0000-0000-0000-000000000903',1,'2025-01-02T10:17:00'),
(3,'sess-0003','00000000-0000-0000-0000-000000000403',
 'HOME_RECO_V1','PRODUCT','00000000-0000-0000-0000-000000000903','00000000-0000-0000-0000-000000000901',2,'2025-01-02T10:23:00');

SET IDENTITY_INSERT Analytics.RecommendationImpressions OFF;


INSERT INTO Analytics.RecommendationClicks (
    RecommendationImpressionId, ClickedAt
) VALUES
(1,'2025-01-02T10:07:10'),
(2,'2025-01-02T10:17:20'),
(3,'2025-01-02T10:23:30');



------------------------------------------------
-- ANALYTICS: ERRORS, PERFORMANCE, DAILY KPI
------------------------------------------------

INSERT INTO Analytics.ErrorEvents (
    SessionId, CustomerId, Severity, Source, ErrorCode, Message,
    Url, UserAgent, OccurredAt
) VALUES
('sess-0001','00000000-0000-0000-0000-000000000401','WARN','WEB','TIMEOUT',
 'Search results took longer than expected.','/search?q=dining+table',
 'Mozilla/5.0 (Windows NT 10.0)','2025-01-02T10:05:30'),
('sess-0002','00000000-0000-0000-0000-000000000402','ERROR','WEB','PAYMENT_DECLINED',
 'Card payment was declined once before success.','/checkout',
 'Mozilla/5.0 (iPhone; CPU iPhone OS 17_0 like Mac OS X)','2025-01-02T10:18:00'),
('sess-0003','00000000-0000-0000-0000-000000000403','INFO','WEB','VALIDATION_WARNING',
 'Customer corrected postal code on checkout.','/checkout',
 'Mozilla/5.0 (Android 14; Tablet)','2025-01-02T10:21:00');


INSERT INTO Analytics.PerformanceEvents (
    SessionId, PageType, Url, LoadTimeMs, FirstContentfulPaintMs, LargestContentfulPaintMs, CreatedAt
) VALUES
('sess-0001','HOME','/home',1200,600,900,'2025-01-02T10:00:05'),
('sess-0002','PRODUCT','/product/aluminium-outdoor-dining-table',1500,700,1100,'2025-01-02T10:15:05'),
('sess-0003','CHECKOUT','/checkout',1800,800,1300,'2025-01-02T10:20:05');


INSERT INTO Analytics.DailyKpiSnapshots (
    SnapshotDate, Channel, CountryCode, SessionsCount, VisitorsCount,
    OrdersCount, RevenueAmount, CurrencyCode, NewCustomersCount
) VALUES
('2025-01-01','WEB','LK',1500,1200,45,4250000.00,'LKR',30),
('2025-01-02','WEB','LK',1800,1500,60,5500000.00,'LKR',40),
('2025-01-03','WEB','LK',1600,1300,50,4800000.00,'LKR',35);


