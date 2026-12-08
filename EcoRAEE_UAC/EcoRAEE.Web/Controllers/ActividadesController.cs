using EcoRAEE.Shared.Constantes;
using EcoRAEE.Shared.Dtos;
using EcoRAEE.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcoRAEE.Web.Controllers;

/// <summary>Actividades de sensibilización (registradas por estudiantes y docentes).</summary>
[Authorize]
public class ActividadesController : BaseController
{
    public ActividadesController(ApiClient api) : base(api) { }

    public async Task<IActionResult> Index(int? campanaId)
    {
        await CargarCampanas(campanaId);
        var url = campanaId is > 0 ? $"api/actividades?campanaId={campanaId}" : "api/actividades";
        return View(await Api.GetListAsync<ActividadDto>(url));
    }

    public async Task<IActionResult> Crear(int? campanaId)
    {
        await CargarCampanas();
        return View("Form", new ActividadDto { CampanaId = campanaId ?? 0, Responsable = User.Identity?.Name ?? "" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(ActividadDto modelo)
    {
        await CargarCampanas();
        if (!ModelState.IsValid) return View("Form", modelo);
        var r = await Api.PostAsync("api/actividades", modelo);
        if (!r.Ok) return FormularioConError("Form", modelo, r.Error);
        Exito("Actividad de sensibilización registrada.");
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var a = await Api.GetAsync<ActividadDto>($"api/actividades/{id}");
        if (a is null) return NotFound();
        await CargarCampanas();
        return View("Form", a);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, ActividadDto modelo)
    {
        await CargarCampanas();
        if (!ModelState.IsValid) return View("Form", modelo);
        var r = await Api.PutAsync($"api/actividades/{id}", modelo);
        if (!r.Ok) return FormularioConError("Form", modelo, r.Error);
        Exito("Actividad actualizada.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var r = await Api.DeleteAsync($"api/actividades/{id}");
        if (r.Ok) Exito("Actividad eliminada."); else Error(r.Error);
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCampanas(int? seleccionada = null)
    {
        var campanas = await Api.GetListAsync<CampanaDto>("api/campanas");
        ViewBag.Campanas = new SelectList(campanas, nameof(CampanaDto.Id), nameof(CampanaDto.Nombre), seleccionada);
    }
}
