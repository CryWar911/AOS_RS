using EcoRAEE.Shared.Constantes;
using EcoRAEE.Shared.Dtos;
using EcoRAEE.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoRAEE.Web.Controllers;

/// <summary>Gestión de usuarios y roles (solo Administrador).</summary>
[Authorize(Roles = Roles.Administrador)]
public class UsuariosController : BaseController
{
    public UsuariosController(ApiClient api) : base(api) { }

    public async Task<IActionResult> Index() => View(await Api.GetListAsync<UsuarioDto>("api/usuarios"));

    public IActionResult Crear() => View("Form", new UsuarioDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(UsuarioDto modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Password))
            ModelState.AddModelError(nameof(modelo.Password), "La contraseña es obligatoria.");
        if (!ModelState.IsValid) return View("Form", modelo);
        var r = await Api.PostAsync("api/usuarios", modelo);
        if (!r.Ok) return FormularioConError("Form", modelo, r.Error);
        Exito("Usuario creado.");
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var u = await Api.GetAsync<UsuarioDto>($"api/usuarios/{id}");
        return u is null ? NotFound() : View("Form", u);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, UsuarioDto modelo)
    {
        if (!ModelState.IsValid) return View("Form", modelo);
        var r = await Api.PutAsync($"api/usuarios/{id}", modelo);
        if (!r.Ok) return FormularioConError("Form", modelo, r.Error);
        Exito("Usuario actualizado.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        var r = await Api.DeleteAsync($"api/usuarios/{id}");
        if (r.Ok) Exito("Usuario eliminado."); else Error(r.Error);
        return RedirectToAction(nameof(Index));
    }
}
