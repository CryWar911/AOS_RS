using EcoRAEE.Shared.Constantes;
using EcoRAEE.Shared.Dtos;
using EcoRAEE.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoRAEE.Web.Controllers;

[Authorize]
public class ParticipantesController : BaseController
{
    public ParticipantesController(ApiClient api) : base(api) { }

    public async Task<IActionResult> Index(string? tipo, string? buscar)
    {
        ViewData["Tipo"] = tipo;
        ViewData["Buscar"] = buscar;
        var url = $"api/participantes?tipo={Uri.EscapeDataString(tipo ?? "")}&buscar={Uri.EscapeDataString(buscar ?? "")}";
        return View(await Api.GetListAsync<ParticipanteDto>(url));
    }

    public IActionResult Crear() => View("Form", new ParticipanteDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(ParticipanteDto modelo)
    {
        if (!ModelState.IsValid) return View("Form", modelo);
        var r = await Api.PostAsync("api/participantes", modelo);
        if (!r.Ok) return FormularioConError("Form", modelo, r.Error);
        Exito("Participante registrado.");
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var p = await Api.GetAsync<ParticipanteDto>($"api/participantes/{id}");
        return p is null ? NotFound() : View("Form", p);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, ParticipanteDto modelo)
    {
        if (!ModelState.IsValid) return View("Form", modelo);
        var r = await Api.PutAsync($"api/participantes/{id}", modelo);
        if (!r.Ok) return FormularioConError("Form", modelo, r.Error);
        Exito("Participante actualizado.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var r = await Api.DeleteAsync($"api/participantes/{id}");
        if (r.Ok) Exito("Participante eliminado."); else Error(r.Error);
        return RedirectToAction(nameof(Index));
    }
}
