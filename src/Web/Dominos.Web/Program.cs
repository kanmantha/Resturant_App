// Dominos.Web - Entry point for the MVC customer-facing web application
// Configures HTTP clients for microservices, cookie authentication, and MVC routing

using Microsoft.AspNetCore.Authentication.Cookies;
using Dominos.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers and views
builder.Services.AddControllersWithViews();

// Configure cookie-based authentication for staff login
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";          // Redirect here when not authenticated
        options.AccessDeniedPath = "/Account/AccessDenied"; // Redirect here when unauthorized
        options.ExpireTimeSpan = TimeSpan.FromHours(8); // Session timeout
        options.SlidingExpiration = true;               // Renew on activity
    });

// Register typed HTTP clients for backend microservices
// These use the base URLs configured in appsettings.json
builder.Services.AddHttpClient<ReservationApiService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:Reservation"] ?? "http://localhost:5001");
});

builder.Services.AddHttpClient<MenuApiService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:Menu"] ?? "http://localhost:5004");
});

builder.Services.AddHttpClient<OrderApiService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:Order"] ?? "http://localhost:5002");
});

builder.Services.AddHttpClient<TakeoutApiService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:Takeout"] ?? "http://localhost:5003");
});

builder.Services.AddSingleton<UserStore>();

var app = builder.Build();

// Error handling for production
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();

// Authentication and authorization middleware (order matters here)
app.UseAuthentication();
app.UseAuthorization();

// Serve static files (CSS, JS, images)
app.MapStaticAssets();

// Configure MVC routing with default controller = Home, action = Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
