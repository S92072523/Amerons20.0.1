using EcomBackend.Application.Mappings;
using EcomBackend.Api.Extensions;
using EcomBackend.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ===== Add services =====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ===== Configure JWT Authentication =====
builder.Services.AddJwtAuthentication(builder.Configuration);

// ===== Register Repositories & Services =====
builder.Services.AddRepositories();

// ===== CORS Configuration =====
builder.Services.AddCors(options =>
{
    // Development policy - allows any origin
    options.AddPolicy("AllowDev", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });

    // Production policy - specific origins with credentials
    options.AddPolicy("AllowProduction", policy =>
    {
        policy.WithOrigins(
                  "https://www.amerons.com",
                  "https://amerons.com",
                  "https://admiring-ardinghelli.64-235-45-187.plesk.page",
                  "http://admiring-ardinghelli.64-235-45-187.plesk.page"
              )
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// ===== Register AutoMapper =====
builder.Services.AddAutoMapper(typeof(HomePageMappingProfile));

var app = builder.Build();

// ===== Configure HTTP request pipeline =====
// if (app.Environment.IsDevelopment())
// {
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
// }

// Global Exception Middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseStaticFiles();

// Use appropriate CORS policy based on environment
if (app.Environment.IsDevelopment())
{
    app.UseCors("AllowDev");
}
else
{
    app.UseCors("AllowProduction");
}

app.UseHttpsRedirection();
app.UseAuthentication(); // Must be before UseAuthorization
app.UseAuthorization();
app.MapControllers();
app.Run();
