using EcoRAEE.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoRAEE.Web.Controllers;

/// <summary>Funciones comunes: acceso a la API y mensajes de éxito/error.</summary>
public abstract class BaseController : Controller
{
    protected readonly ApiClient Api;

    protected BaseController(ApiClient api) => Api = api;

    protected void Exito(string mensaje) => TempData["Exito"] = mensaje;
    protected void Error(string? mensaje) => TempData["Error"] = mensaje ?? "Ocurrió un error inesperado.";

    /// <summary>Muestra el error de la API sobre el formulario y lo vuelve a mostrar.</summary>
    protected IActionResult FormularioConError(string vista, object modelo, string? error)
    {
        ModelState.AddModelError(string.Empty, error ?? "No se pudo guardar.");
        return View(vista, modelo);
    }
}
