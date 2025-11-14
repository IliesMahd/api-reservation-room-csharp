// CONFIG API UNIQUEMENT

using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RestApi;
using RestApi.Data;
using RestApi.Services;
using RestApi.Validators;

// Configuration Npgsql pour permettre l'utilisation de DateTime sans conversion UTC
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// Configuration CORS pour permettre les credentials (cookies)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // URL de votre frontend Angular
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // Permet l'envoi de cookies
    });
});

// Configuration de FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();

//Configuration de la BDD PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configuration d'Identity
builder.Services.AddIdentity<RestApi.Entities.User, Microsoft.AspNetCore.Identity.IdentityRole<int>>(options =>
{
    // Configuration des mots de passe
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;

    // Configuration de l'utilisateur
    options.User.RequireUniqueEmail = true;

    // Configuration du verrouillage (lockout)
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // Configuration de la connexion
    options.SignIn.RequireConfirmedEmail = false; // À activer si vous implémentez la confirmation par email
    options.SignIn.RequireConfirmedPhoneNumber = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Enregistrement des repositories
builder.Services.AddScoped<RestApi.Repositories.IUserRepository, RestApi.Repositories.UserRepository>();
builder.Services.AddScoped<RestApi.Repositories.IRoomRepository, RestApi.Repositories.RoomRepository>();
builder.Services.AddScoped<RestApi.Repositories.IReservationRepository, RestApi.Repositories.ReservationRepository>();

// Enregistrement des services
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IReservationService, ReservationService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Authentification
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Key"]))
        };
        
        // options.Events = new JwtBearerEvents
        // {
        //     OnMessageReceived = context =>
        //     {
        //         var token = context.Request.Headers["Authorization"]
        //             .FirstOrDefault()?.Split(" ").Last();
        //         
        //         if (string.IsNullOrEmpty(token))
        //         {
        //             token = context.Request.Cookies["AccessToken"];
        //         }
        //         
        //         context.Token = token;
        //         return Task.CompletedTask;
        //     }
        // };
    });

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

// Seeding de la base de données
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<RestApi.Entities.User>>();
        var roleManager = services.GetRequiredService<Microsoft.AspNetCore.Identity.RoleManager<Microsoft.AspNetCore.Identity.IdentityRole<int>>>();
        await DatabaseSeeder.SeedAsync(context, userManager, roleManager);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erreur lors du seeding : {ex.Message}");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Middleware personnalisés (dans l'ordre)
app.UseMiddleware<RestApi.Middleware.ErrorMiddleware>();
app.UseMiddleware<RestApi.Middleware.LoggingMiddleware>();

app.UseCors("AllowFrontend");

// app.UseAuthentication();
// app.UseAuthorization();

// Middleware d'authentification et d'autorisation personnalisés
// app.UseMiddleware<RestApi.Middleware.JwtMiddleware>();
// app.UseMiddleware<RestApi.Middleware.AdminMiddleware>();

app.MapControllers();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}