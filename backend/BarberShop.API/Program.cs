using BarberShop.API.Data;
using BarberShop.API.Models;
using BarberShop.API.Repositories;
using BarberShop.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Threading;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "Barber Shop API", 
        Version = "v1",
        Description = "API для управления барбер-шопом"
    });
    
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Data Source=barbershop.db";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    // Use PostgreSQL if connection string contains "Host=", otherwise use SQLite
    if (connectionString.Contains("Host=") || connectionString.Contains("Server="))
    {
        options.UseNpgsql(connectionString);
    }
    else
    {
        options.UseSqlite(connectionString);
    }
});

// JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? "YourSuperSecretKeyForJWTTokenGenerationThatShouldBeAtLeast32CharactersLong!";

builder.Services.AddAuthentication(options =>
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
        ValidIssuer = jwtSettings["Issuer"] ?? "BarberShop",
        ValidAudience = jwtSettings["Audience"] ?? "BarberShopUsers",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddAuthorization();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IMasterRepository, MasterRepository>();
builder.Services.AddScoped<IServiceRepository, ServiceRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IWorkHoursRepository, WorkHoursRepository>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IMasterService, BarberShop.API.Services.MasterService>();
builder.Services.AddScoped<IServiceService, ServiceService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Ensure database is created and seeded
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        Console.WriteLine("Checking database connection...");
        Console.WriteLine($"Connection string: {connectionString.Substring(0, Math.Min(50, connectionString.Length))}...");
        
        // Wait for database to be ready (for PostgreSQL)
        var maxRetries = 10;
        var retryCount = 0;
        while (retryCount < maxRetries)
        {
            try
            {
                if (dbContext.Database.CanConnect())
                {
                    Console.WriteLine("Database connection successful!");
                    break;
                }
                retryCount++;
                if (retryCount < maxRetries)
                {
                    Console.WriteLine($"Database not ready, retry {retryCount}/{maxRetries}");
                    Thread.Sleep(2000);
                }
            }
            catch (Exception ex)
            {
                retryCount++;
                Console.WriteLine($"Database not ready, retry {retryCount}/{maxRetries}: {ex.Message}");
                if (retryCount < maxRetries)
                {
                    Thread.Sleep(2000);
                }
                else
                {
                    throw;
                }
            }
        }
        
        Console.WriteLine("Ensuring database is created...");
        dbContext.Database.EnsureCreated();
        Console.WriteLine("Database structure created/verified");
        
        // Seed initial data (this will restore services if they were deleted)
        Console.WriteLine("Starting data seeding...");
        SeedData.Initialize(dbContext);
        
        // Verify data was created
        var serviceCount = dbContext.Services.Count();
        var masterCount = dbContext.Masters.Count();
        var userCount = dbContext.Users.Count();
        
        Console.WriteLine($"Database initialized successfully!");
        Console.WriteLine($"Services: {serviceCount}, Masters: {masterCount}, Users: {userCount}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error initializing database: {ex.Message}");
        Console.WriteLine($"Stack trace: {ex.StackTrace}");
    }
}

app.Run();



