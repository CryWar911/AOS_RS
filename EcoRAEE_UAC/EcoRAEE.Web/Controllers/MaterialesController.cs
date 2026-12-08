using EcoRAEE.Shared.Constantes;
using EcoRAEE.Shared.Dtos;
using EcoRAEE.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoRAEE.Web.Controllers;

/// <summary>Material educativo: galería pública + gestión para Administrador y Docente.</summary>
public class MaterialesController : BaseController
{
    public MaterialesController(ApiClient api) : base(api) { }

    [AllowAnonymous]
    public async Task<IActionResult> Index(string? tipo)
    {
        ViewData["Tipo"] = tipo;
        var gestiona = User.IsInRole(Roles.Administrador) || User.IsInRole(Roles.Docente);
        var lista = gestiona
            ? await Api.GetListAsync<MaterialDto>("api/materiales")
            : await Api.GetListAsync<MaterialDto>("api/materiales/publicados");
        if (!string.IsNullOrEmpty(tipo)) lista = lista.Where(m => m.Tipo == tipo).ToList();
        return View(lista);
    }

    [Authorize(Roles = Roles.AdminDocente)]
    public IActionResult Crear() => View("Form", new MaterialDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Crear(MaterialDto modelo)
    {
        if (!ModelState.IsValid) return View("Form", modelo);
        var r = await Api.PostAsync("api/materiales", modelo);
        if (!r.Ok) return FormularioConError("Form", modelo, r.Error);
        Exito("Material educativo publicado.");
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Editar(int id)
    {
        var m = await Api.GetAsync<MaterialDto>($"api/materiales/{id}");
        return m is null ? NotFound() : View("Form", m);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Editar(int id, MaterialDto modelo)
    {
        if (!ModelState.IsValid) return View("Form", modelo);
        var r = await Api.PutAsync($"api/materiales/{id}", modelo);
        if (!r.Ok) return FormularioConError("Form", modelo, r.Error);
        Exito("Material actualizado.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var r = await Api.DeleteAsync($"api/materiales/{id}");
        if (r.Ok) Exito("Material eliminado."); else Error(r.Error);
        return RedirectToAction(nameof(Index));
    }
}
