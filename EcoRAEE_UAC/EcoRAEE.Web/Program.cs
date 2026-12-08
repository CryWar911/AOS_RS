using System.Globalization;
using EcoRAEE.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Licencia gratuita de QuestPDF (uso académico / comunidad)
QuestPDF.Settings.License = LicenseType.Community;

// ---------- Autenticación por cookie (guarda el token JWT emitido por la API) ----------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Cuenta/Login";
        o.LogoutPath = "/Cuenta/Logout";
        o.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        o.Cookie.Name = "EcoRAEE.Auth";
        o.SlidingExpiration = false;
    });
builder.Services.AddAuthorization();

// ---------- Cliente del servicio EcoRAEE.API ----------
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<ApiClient>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"]
                            ?? throw new InvalidOperationException("Falta ApiSettings:BaseUrl"));
    c.Timeout = TimeSpan.FromSeconds(30);
});
builder.Services.AddScoped<ReportePdfService>();

builder.Services.AddControllersWithViews(o => o.Filters.Add<ApiExceptionFilter>());

var app = builder.Build();

// Cultura peruana con punto decimal (coincide con los <input type="number">)
var cultura = (CultureInfo)CultureInfo.GetCultureInfo("es-PE").Clone();
cultura.NumberFormat.NumberDecimalSeparator = ".";
cultura.NumberFormat.NumberGroupSeparator = ",";
cultura.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = new[] { cultura },
    SupportedUICultures = new[] { cultura }
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
