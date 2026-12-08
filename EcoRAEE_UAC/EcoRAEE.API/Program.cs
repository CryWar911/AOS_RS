using System.Text;
using EcoRAEE.API.Data;
using EcoRAEE.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------- Base de datos: MySQL con EF Core (Pomelo) ----------
var cadena = builder.Configuration.GetConnectionString("DefaultConnection")
             ?? throw new InvalidOperationException("Falta ConnectionStrings:DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseMySql(cadena, new MySqlServerVersion(new Version(8, 0, 36))));

// ---------- Seguridad: JWT con roles ----------
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddSingleton<TokenService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddControllers();

// ---------- Swagger con botón "Authorize" para probar con token ----------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EcoRAEE UAC - API",
        Version = "v1",
        Description = "Servicio REST para la gestión y sensibilización del manejo de RAEE - Responsabilidad Social Universitaria, Universidad Andina del Cusco."
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Obtenga el token en POST /api/auth/login y péguelo aquí."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Crea/actualiza la base de datos y carga datos iniciales
await DbSeeder.InicializarAsync(app.Services, app.Logger);

// Swagger habilitado siempre (también en Docker) para documentar el servicio
app.UseSwagger();
app.UseSwaggerUI(c => c.DocumentTitle = "EcoRAEE UAC - API");

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();
