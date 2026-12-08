using EcoRAEE.Shared.Constantes;
using EcoRAEE.Shared.Dtos;
using EcoRAEE.Web.Models;
using EcoRAEE.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoRAEE.Web.Controllers;

[Authorize]
public class CampanasController : BaseController
{
    public CampanasController(ApiClient api) : base(api) { }

    public async Task<IActionResult> Index(string? estado)
    {
        ViewData["Estado"] = estado;
        var url = string.IsNullOrEmpty(estado) ? "api/campanas" : $"api/campanas?estado={Uri.EscapeDataString(estado)}";
        return View(await Api.GetListAsync<CampanaDto>(url));
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var campana = await Api.GetAsync<CampanaDto>($"api/campanas/{id}");
        if (campana is null) return NotFound();

        var inscritos = await Api.GetListAsync<InscripcionDto>($"api/campanas/{id}/participantes");
        var todos = await Api.GetListAsync<ParticipanteDto>("api/participantes");
        var idsInscritos = inscritos.Select(i => i.ParticipanteId).ToHashSet();

        return View(new CampanaDetalleViewModel
        {
            Campana = campana,
            Inscritos = inscritos,
            Actividades = await Api.GetListAsync<ActividadDto>($"api/actividades?campanaId={id}"),
            Recolecciones = await Api.GetListAsync<RecoleccionDto>($"api/recolecciones?campanaId={id}"),
            Disponibles = todos.Where(p => !idsInscritos.Contains(p.Id)).ToList()
        });
    }

    [Authorize(Roles = Roles.AdminDocente)]
    public IActionResult Crear() => View("Form", new CampanaDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Crear(CampanaDto modelo)
    {
        if (!ModelState.IsValid) return View("Form", modelo);
        var r = await Api.PostAsync("api/campanas", modelo);
        if (!r.Ok) return FormularioConError("Form", modelo, r.Error);
        Exito("Campaña registrada correctamente.");
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Editar(int id)
    {
        var c = await Api.GetAsync<CampanaDto>($"api/campanas/{id}");
        return c is null ? NotFound() : View("Form", c);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Editar(int id, CampanaDto modelo)
    {
        if (!ModelState.IsValid) return View("Form", modelo);
        var r = await Api.PutAsync($"api/campanas/{id}", modelo);
        if (!r.Ok) return FormularioConError("Form", modelo, r.Error);
        Exito("Campaña actualizada.");
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var r = await Api.DeleteAsync($"api/campanas/{id}");
        if (r.Ok) Exito("Campaña eliminada."); else Error(r.Error);
        return RedirectToAction(nameof(Index));
    }

    // ---------------- Inscripción de participantes ----------------

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Inscribir(int id, int participanteId)
    {
        var r = await Api.PostAsync($"api/campanas/{id}/participantes", new InscribirRequest { ParticipanteId = participanteId });
        if (r.Ok) Exito("Participante inscrito en la campaña."); else Error(r.Error);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Asistencia(int id, int participanteId, bool asistio)
    {
        var r = await Api.PutAsync($"api/campanas/{id}/participantes/{participanteId}/asistencia", new AsistenciaRequest { Asistio = asistio });
        if (!r.Ok) Error(r.Error);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Desinscribir(int id, int participanteId)
    {
        var r = await Api.DeleteAsync($"api/campanas/{id}/participantes/{participanteId}");
        if (r.Ok) Exito("Participante retirado de la campaña."); else Error(r.Error);
        return RedirectToAction(nameof(Detalle), new { id });
    }
}
