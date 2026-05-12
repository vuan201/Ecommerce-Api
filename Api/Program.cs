using Api.Authorization;
using Api.Extensions;
using Api.Middleware;
using ECommerce.Application;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Infrastructure;
using ECommerce.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// Application & Infrastructure
builder.Services.AddApplication();
builder.Services.AddInfrastructure(config);

// API
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, HttpContextCurrentUserService>();

// Authorization policies
builder.Services.AddAuthorization(opts =>
{
    opts.AddPolicy("AdminOnly",     p => p.RequireRole("Admin"));
    opts.AddPolicy("SellerOrAdmin", p => p.RequireRole("Seller", "Admin"));
    opts.AddPolicy("ProductOwner",  p => p.AddRequirements(new ProductOwnerRequirement()));
});
builder.Services.AddSingleton<IAuthorizationHandler, ProductOwnerAuthorizationHandler>();

// CORS
builder.Services.AddCors(opts =>
{
    opts.AddPolicy("AllowFrontend", p =>
    {
        var origins = config.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        p.WithOrigins(origins)
         .AllowAnyHeader()
         .AllowAnyMethod()
         .AllowCredentials();
    });
});

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opts =>
{
    opts.SwaggerDoc("v1", new OpenApiInfo { Title = "ECommerce API", Version = "v1" });

    opts.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.Http,
        Scheme       = "bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header
    });

    opts.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        { new OpenApiSecuritySchemeReference("Bearer", doc), [] }
    });
});

// ──────────────────────────────────────────────
var app = builder.Build();
// ──────────────────────────────────────────────

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(opts => opts.SwaggerEndpoint("/swagger/v1/swagger.json", "ECommerce API v1"));
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
