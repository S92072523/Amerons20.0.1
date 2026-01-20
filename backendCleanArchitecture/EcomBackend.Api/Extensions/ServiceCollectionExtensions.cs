using EcomBackend.Application.Interfaces.Analytics;
using EcomBackend.Application.Interfaces.Auth;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Application.Interfaces.Content;
using EcomBackend.Application.Interfaces.Customers;
using EcomBackend.Application.Interfaces.Home;
using EcomBackend.Application.Interfaces.Inventory;
using EcomBackend.Application.Interfaces.Marketing;
using EcomBackend.Application.Interfaces.Operations;
using EcomBackend.Application.Interfaces.Payments;
using EcomBackend.Application.Interfaces.Pricing;
using EcomBackend.Application.Interfaces.Returns;
using EcomBackend.Application.Interfaces.Sales;
using EcomBackend.Application.Interfaces.Security;
using EcomBackend.Application.Interfaces.Shipping;
using EcomBackend.Application.Interfaces.Storage;
using EcomBackend.Application.Interfaces.Stores;
using EcomBackend.Application.Interfaces.System;
using EcomBackend.Api.Storage;
using EcomBackend.Infrastructure.Persistence.Analytics;
using EcomBackend.Infrastructure.Persistence.Auth;
using EcomBackend.Infrastructure.Persistence.Catalog;
using EcomBackend.Infrastructure.Persistence.Content;
using EcomBackend.Infrastructure.Persistence.Customers;
using EcomBackend.Infrastructure.Persistence.Home;
using EcomBackend.Infrastructure.Persistence.Inventory;
using EcomBackend.Infrastructure.Persistence.Marketing;
using EcomBackend.Infrastructure.Persistence.Operations;
using EcomBackend.Infrastructure.Persistence.Payments;
using EcomBackend.Infrastructure.Persistence.Pricing;
using EcomBackend.Infrastructure.Persistence.Returns;
using EcomBackend.Infrastructure.Persistence.Sales;
using EcomBackend.Infrastructure.Persistence.Security;
using EcomBackend.Infrastructure.Persistence.Shipping;
using EcomBackend.Infrastructure.Persistence.Stores;
using EcomBackend.Infrastructure.Persistence.System;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace EcomBackend.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            // Home
            services.AddScoped<ISectionOneRepository, SectionOneRepository>();
            services.AddScoped<ISectionTwoRepository, SectionTwoRepository>();
            services.AddScoped<ISectionThreeRepository, SectionThreeRepository>();
            services.AddScoped<ISectionFourRepository, SectionFourRepository>();
            services.AddScoped<ISectionFiveRepository, SectionFiveRepository>();
            services.AddScoped<ISectionSixRepository, SectionSixRepository>();
            services.AddScoped<ISectionSevenRepository, SectionSevenRepository>();

            // Catalog
            services.AddScoped<IDepartmentProductsRepository, DepartmentProductsRepository>();
            services.AddScoped<IDepartmentsRepository, DepartmentsRepository>();
            services.AddScoped<ICategoriesRepository, CategoriesRepository>();
            services.AddScoped<IProductTypesRepository, ProductTypesRepository>();
            services.AddScoped<IProductsRepository, ProductsRepository>();
            services.AddScoped<IProductVariantsRepository, ProductVariantsRepository>();
            services.AddScoped<IProductBundlesRepository, ProductBundlesRepository>();
            services.AddScoped<IProductBundleItemsRepository, ProductBundleItemsRepository>();
            services.AddScoped<IProductMediaRepository, ProductMediaRepository>();
            services.AddScoped<IProductSuppliersRepository, ProductSuppliersRepository>();
            services.AddScoped<IProductAttributeDefinitionsRepository, ProductAttributeDefinitionsRepository>();
            services.AddScoped<IProductAttributeValuesRepository, ProductAttributeValuesRepository>();
            services.AddScoped<IProductTagsRepository, ProductTagsRepository>();
            services.AddScoped<ITaxCategoriesRepository, TaxCategoriesRepository>();
            services.AddScoped<ITaxCategoryProductsRepository, TaxCategoryProductsRepository>();
            services.AddScoped<IProductCategoryPlacementsRepository, ProductCategoryPlacementsRepository>();
            services.AddScoped<ICollectionsRepository, CollectionsRepository>();
            services.AddScoped<ICollectionProductsRepository, CollectionProductsRepository>();
            services.AddScoped<IProductRecallsRepository, ProductRecallsRepository>();

            // System
            services.AddScoped<IOrganizationRepository, OrganizationRepository>();
            services.AddScoped<IUsersRepository, UsersRepository>();
            services.AddScoped<IRolesRepository, RolesRepository>();
            services.AddScoped<IPermissionsRepository, PermissionsRepository>();
            services.AddScoped<IRolePermissionsRepository, RolePermissionsRepository>();
            services.AddScoped<IAuditLogsRepository, AuditLogsRepository>();
            services.AddScoped<IErrorEventsRepository, ErrorEventsRepository>();
            services.AddScoped<IPerformanceEventsRepository, PerformanceEventsRepository>();
            services.AddScoped<IOutboxEventsRepository, OutboxEventsRepository>();

            // Pricing
            services.AddScoped<IPriceListsRepository, PriceListsRepository>();
            services.AddScoped<IPriceListItemsRepository, PriceListItemsRepository>();
            services.AddScoped<IPromotionsRepository, PromotionsRepository>();
            services.AddScoped<IPromotionScopesRepository, PromotionScopesRepository>();

            // Inventory & Stores
            services.AddScoped<IWarehousesRepository, WarehousesRepository>();
            services.AddScoped<IInventoryReservationsRepository, InventoryReservationsRepository>();
            services.AddScoped<IStoreLocationsRepository, StoreLocationsRepository>();
            services.AddScoped<IStockItemsRepository, StockItemsRepository>();
            services.AddScoped<ILotStockItemsRepository, LotStockItemsRepository>();
            services.AddScoped<ILotsRepository, LotsRepository>();
            services.AddScoped<IStoreHoursRepository, StoreHoursRepository>();

            // Customers
            services.AddScoped<ICustomerAccountsRepository, CustomerAccountsRepository>();
            services.AddScoped<ICustomerAddressesRepository, CustomerAddressesRepository>();
            services.AddScoped<ICustomerListsRepository, CustomerListsRepository>();
            services.AddScoped<ICustomerListItemsRepository, CustomerListItemsRepository>();
            services.AddScoped<ICustomerSegmentsRepository, CustomerSegmentsRepository>();
            services.AddScoped<ISegmentMembersRepository, SegmentMembersRepository>();

            // Sales & Orders
            services.AddScoped<IOrdersRepository, OrdersRepository>();
            services.AddScoped<ICartsRepository, CartsRepository>();
            services.AddScoped<ICartItemsRepository, CartItemsRepository>();
            services.AddScoped<IOrderItemsRepository, OrderItemsRepository>();
            services.AddScoped<IOrderStatusHistoryRepository, OrderStatusHistoryRepository>();
            services.AddScoped<IOrderPromotionsRepository, OrderPromotionsRepository>();
            services.AddScoped<ICartViewService, CartViewService>();
            services.AddScoped<ISubscriptionsRepository, SubscriptionsRepository>();

            // Returns
            services.AddScoped<IReturnRequestsRepository, ReturnRequestsRepository>();
            services.AddScoped<IWarrantiesRepository, WarrantiesRepository>();
            services.AddScoped<IReturnRequestItemsRepository, ReturnRequestItemsRepository>();

            // Shipping
            services.AddScoped<IShippingCarriersRepository, ShippingCarriersRepository>();
            services.AddScoped<IShippingChargeTypesRepository, ShippingChargeTypesRepository>();
            services.AddScoped<IShippingRateQuotesRepository, ShippingRateQuotesRepository>();
            services.AddScoped<IShipmentsRepository, ShipmentsRepository>();
            services.AddScoped<IShipmentChargesRepository, ShipmentChargesRepository>();
            services.AddScoped<IShipmentExportDocumentsRepository, ShipmentExportDocumentsRepository>();
            services.AddScoped<IShipmentItemsRepository, ShipmentItemsRepository>();
            services.AddScoped<IShipmentItemLotsRepository, ShipmentItemLotsRepository>();
            services.AddScoped<IShippingRateQuoteChargesRepository, ShippingRateQuoteChargesRepository>();
            services.AddScoped<IDeliveryWindowsRepository, DeliveryWindowsRepository>();
            services.AddScoped<IRecallImpactedShipmentsRepository, RecallImpactedShipmentsRepository>();

            // Payments
            services.AddScoped<IPaymentTransactionsRepository, PaymentTransactionsRepository>();
            services.AddScoped<IGiftCardsRepository, GiftCardsRepository>();

            // Marketing / Analytics
            services.AddScoped<IDailyKpiSnapshotsRepository, DailyKpiSnapshotsRepository>();
            services.AddScoped<ISessionEventsRepository, SessionEventsRepository>();
            services.AddScoped<ISearchEventsRepository, SearchEventsRepository>();
            services.AddScoped<IVisitEventsRepository, VisitEventsRepository>();
            services.AddScoped<IRecommendationAnalyticsRepository, RecommendationAnalyticsRepository>();
            services.AddScoped<IExperimentsRepository, ExperimentsRepository>();
            services.AddScoped<IExperimentVariantsRepository, ExperimentVariantsRepository>();
            services.AddScoped<IExperimentResultsRepository, ExperimentResultsRepository>();

            // Content
            services.AddScoped<IDocumentLinksRepository, DocumentLinksRepository>();

            // Auth
            services.AddScoped<IAuthRepository, AuthRepository>();
            
            // Storage
            services.AddScoped<IStorageProvider, LocalStorageProvider>();

            return services;
        }

        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtKey = configuration["Jwt:Key"] ?? "YourSecretKeyHere-MustBeAtLeast32Chars!";
            var jwtIssuer = configuration["Jwt:Issuer"] ?? "EcomBackend";
            var jwtAudience = configuration["Jwt:Audience"] ?? "EcomFrontend";

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtIssuer,
                    ValidAudience = jwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });

            services.AddAuthorization();
            return services;
        }
    }
}
