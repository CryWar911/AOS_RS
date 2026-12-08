using EcoRAEE.API.Data;
using EcoRAEE.API.Models;
using EcoRAEE.API.Services;
using EcoRAEE.Shared.Constantes;
using EcoRAEE.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.API.Controllers;

/// <summary>Módulo 1: Campañas ambientales y su lista de participantes inscritos.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CampanasController : ControllerBase
{
    private readonly AppDbContext _db;
    public CampanasController(AppDbContext db) => _db = db;

    /// <summary>Lista de campañas (pública, para la página de inicio).</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<List<CampanaDto>> Listar([FromQuery] string? estado)
    {
        var q = _db.Campanas.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(estado)) q = q.Where(c => c.Estado == estado);

        return await q.OrderByDescending(c => c.Fecha)
            .Select(c => new CampanaDto
            {
                Id = c.Id, Nombre = c.Nombre, Fecha = c.Fecha, Lugar = c.Lugar,
                Responsable = c.Responsable, Descripcion = c.Descripcion,
                Estado = c.Estado, MetaKg = c.MetaKg,
                TotalParticipantes = c.Inscripciones.Count,
                TotalActividades = c.Actividades.Count,
                TotalKg = c.Recolecciones.Sum(r => (decimal?)r.PesoKg) ?? 0,
                TotalUnidades = c.Recolecciones.Sum(r => (int?)r.Cantidad) ?? 0
            }).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CampanaDto>> Obtener(int id)
    {
        var c = await _db.Campanas.AsNoTracking().Where(c => c.Id == id)
            .Select(c => new CampanaDto
            {
                Id = c.Id, Nombre = c.Nombre, Fecha = c.Fecha, Lugar = c.Lugar,
                Responsable = c.Responsable, Descripcion = c.Descripcion,
                Estado = c.Estado, MetaKg = c.MetaKg,
                TotalParticipantes = c.Inscripciones.Count,
                TotalActividades = c.Actividades.Count,
                TotalKg = c.Recolecciones.Sum(r => (decimal?)r.PesoKg) ?? 0,
                TotalUnidades = c.Recolecciones.Sum(r => (int?)r.Cantidad) ?? 0
            }).FirstOrDefaultAsync();
        return c is null ? NotFound() : c;
    }

    [HttpPost]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<ActionResult<CampanaDto>> Crear(CampanaDto dto)
    {
        if (!Catalogos.EstadosCampana.Contains(dto.Estado))
            return BadRequest(new { mensaje = "Estado no válido." });
        var c = new Campana();
        c.Copiar(dto);
        _db.Campanas.Add(c);
        await _db.SaveChangesAsync();
        dto.Id = c.Id;
        return CreatedAtAction(nameof(Obtener), new { id = c.Id }, dto);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Actualizar(int id, CampanaDto dto)
    {
        if (!Catalogos.EstadosCampana.Contains(dto.Estado))
            return BadRequest(new { mensaje = "Estado no válido." });
        var c = await _db.Campanas.FindAsync(id);
        if (c is null) return NotFound();
        c.Copiar(dto);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var c = await _db.Campanas.FindAsync(id);
        if (c is null) return NotFound();
        _db.Campanas.Remove(c);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ------------------ Participantes inscritos en la campaña ------------------

    [HttpGet("{id:int}/participantes")]
    public async Task<ActionResult<List<InscripcionDto>>> Inscritos(int id)
    {
        if (!await _db.Campanas.AnyAsync(c => c.Id == id)) return NotFound();
        return await _db.CampanaParticipantes.AsNoTracking()
            .Where(i => i.CampanaId == id)
            .OrderBy(i => i.Participante!.Tipo).ThenBy(i => i.Participante!.Apellidos)
            .Select(i => new InscripcionDto
            {
                CampanaId = i.CampanaId,
                ParticipanteId = i.ParticipanteId,
                ParticipanteNombre = i.Participante!.Nombres + " " + i.Participante.Apellidos,
                ParticipanteTipo = i.Participante.Tipo,
                Documento = i.Participante.Documento,
                Asistio = i.Asistio,
                FechaInscripcion = i.FechaInscripcion
            }).ToListAsync();
    }

    [HttpPost("{id:int}/participantes")]
    [Authorize(Roles = Roles.Todos)]
    public async Task<IActionResult> Inscribir(int id, InscribirRequest req)
    {
        if (!await _db.Campanas.AnyAsync(c => c.Id == id)) return NotFound(new { mensaje = "La campaña no existe." });
        if (!await _db.Participantes.AnyAsync(p => p.Id == req.ParticipanteId))
            return BadRequest(new { mensaje = "El participante no existe." });
        if (await _db.CampanaParticipantes.AnyAsync(i => i.CampanaId == id && i.ParticipanteId == req.ParticipanteId))
            return Conflict(new { mensaje = "El participante ya está inscrito en esta campaña." });

        _db.CampanaParticipantes.Add(new CampanaParticipante { CampanaId = id, ParticipanteId = req.ParticipanteId });
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id:int}/participantes/{participanteId:int}/asistencia")]
    [Authorize(Roles = Roles.Todos)]
    public async Task<IActionResult> MarcarAsistencia(int id, int participanteId, AsistenciaRequest req)
    {
        var i = await _db.CampanaParticipantes.FindAsync(id, participanteId);
        if (i is null) return NotFound();
        i.Asistio = req.Asistio;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}/participantes/{participanteId:int}")]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Desinscribir(int id, int participanteId)
    {
        var i = await _db.CampanaParticipantes.FindAsync(id, participanteId);
        if (i is null) return NotFound();
        _db.CampanaParticipantes.Remove(i);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
