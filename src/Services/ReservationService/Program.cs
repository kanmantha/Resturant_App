// ReservationService - Entry point for the reservation microservice
// Configures SQLite database, CORS, and controller routing
// Listens on port 5001 by default (see launchSettings.json)

using Microsoft.EntityFrameworkCore;
using ReservationService.Data;

// Initialize the web application builder
var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers for REST API endpoints
builder.Services.AddControllers();
// Enable OpenAPI/Swagger for development documentation
builder.Services.AddOpenApi();

// Configure SQLite database with Entity Framework Core
// Connection string from appsettings.json, fallback to local file
builder.Services.AddDbContext<ReservationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=Reservations.db"));

// Enable CORS so the MVC web app can call this API from a different port
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// Enable Swagger UI in development mode
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAll");
app.MapControllers();

// Auto-create the SQLite database and tables on first run
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ReservationDbContext>();
    db.Database.EnsureCreated();
}

app.Run();
