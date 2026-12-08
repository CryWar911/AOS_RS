using EcoRAEE.Shared.Constantes;
using EcoRAEE.Shared.Dtos;
using EcoRAEE.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcoRAEE.Web.Controllers;

[Authorize]
public class RecoleccionesController : BaseController
{
    public RecoleccionesController(ApiClient api) : base(api) { }

    public async Task<IActionResult> Index(int? campanaId, string? tipoResiduo)
    {
        await CargarCampanas(campanaId);
        ViewData["TipoResiduo"] = tipoResiduo;
        var url = $"api/recolecciones?campanaId={campanaId}&tipoResiduo={Uri.EscapeDataString(tipoResiduo ?? "")}";
        return View(await Api.GetListAsync<RecoleccionDto>(url));
    }

    public async Task<IActionResult> Crear(int? campanaId)
    {
        await CargarCampanas();
        return View("Form", new RecoleccionDto { CampanaId = campanaId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(RecoleccionDto modelo)
    {
        await CargarCampanas();
        if (!ModelState.IsValid) return View("Form", modelo);
        var r = await Api.PostAsync("api/recolecciones", modelo);
        if (!r.Ok) return FormularioConError("Form", modelo, r.Error);
        Exito("Recolección de RAEE registrada.");
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var r = await Api.GetAsync<RecoleccionDto>($"api/recolecciones/{id}");
        if (r is null) return NotFound();
        await CargarCampanas();
        return View("Form", r);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, RecoleccionDto modelo)
    {
        await CargarCampanas();
        if (!ModelState.IsValid) return View("Form", modelo);
        var r = await Api.PutAsync($"api/recolecciones/{id}", modelo);
        if (!r.Ok) return FormularioConError("Form", modelo, r.Error);
        Exito("Recolección actualizada.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var r = await Api.DeleteAsync($"api/recolecciones/{id}");
        if (r.Ok) Exito("Registro eliminado."); else Error(r.Error);
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCampanas(int? seleccionada = null)
    {
        var campanas = await Api.GetListAsync<CampanaDto>("api/campanas");
        ViewBag.Campanas = new SelectList(campanas, nameof(CampanaDto.Id), nameof(CampanaDto.Nombre), seleccionada);
    }
}
