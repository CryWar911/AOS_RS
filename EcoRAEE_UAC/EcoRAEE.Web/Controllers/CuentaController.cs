using System.Security.Claims;
using EcoRAEE.Shared.Dtos;
using EcoRAEE.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoRAEE.Web.Controllers;

public class CuentaController : BaseController
{
    public CuentaController(ApiClient api) : base(api) { }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginRequest());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginRequest modelo, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(modelo);

        var (resp, error) = await Api.LoginAsync(modelo);
        if (resp is null)
        {
            ModelState.AddModelError(string.Empty, error ?? "No se pudo iniciar sesión.");
            return View(modelo);
        }

        // La identidad de la Web se construye con los datos del token emitido por la API
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, resp.UsuarioId.ToString()),
            new(ClaimTypes.Name, resp.NombreCompleto),
            new(ClaimTypes.Email, resp.Correo),
            new(ClaimTypes.Role, resp.Rol),
            new(ApiClient.ClaimToken, resp.Token)
        };
        var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identidad),
            new AuthenticationProperties { ExpiresUtc = resp.Expira, IsPersistent = false });

        Exito($"Bienvenido(a), {resp.NombreCompleto}.");
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction("Index", "Campanas");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult AccesoDenegado() => View();
}
