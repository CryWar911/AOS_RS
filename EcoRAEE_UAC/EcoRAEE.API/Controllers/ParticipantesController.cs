using EcoRAEE.API.Data;
using EcoRAEE.API.Models;
using EcoRAEE.API.Services;
using EcoRAEE.Shared.Constantes;
using EcoRAEE.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.API.Controllers;

/// <summary>Módulo 2: Participantes (estudiantes, docentes y ciudadanos beneficiarios).</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Todos)]
public class ParticipantesController : ControllerBase
{
    private readonly AppDbContext _db;
    public ParticipantesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<List<ParticipanteDto>> Listar([FromQuery] string? tipo, [FromQuery] string? buscar)
    {
        var q = _db.Participantes.AsNoTracking().Include(p => p.Inscripciones).AsQueryable();
        if (!string.IsNullOrWhiteSpace(tipo)) q = q.Where(p => p.Tipo == tipo);
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var b = buscar.Trim();
            q = q.Where(p => p.Nombres.Contains(b) || p.Apellidos.Contains(b) || p.Documento.Contains(b));
        }
        return (await q.OrderBy(p => p.Apellidos).ThenBy(p => p.Nombres).ToListAsync())
            .Select(p => p.ADto()).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ParticipanteDto>> Obtener(int id)
    {
        var p = await _db.Participantes.AsNoTracking().Include(p => p.Inscripciones).FirstOrDefaultAsync(p => p.Id == id);
        return p is null ? NotFound() : p.ADto();
    }

    [HttpPost]
    public async Task<ActionResult<ParticipanteDto>> Crear(ParticipanteDto dto)
    {
        var error = await Validar(dto, 0);
        if (error is not null) return BadRequest(new { mensaje = error });
        var p = new Participante();
        p.Copiar(dto);
        _db.Participantes.Add(p);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obtener), new { id = p.Id }, p.ADto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ParticipanteDto dto)
    {
        var p = await _db.Participantes.FindAsync(id);
        if (p is null) return NotFound();
        var error = await Validar(dto, id);
        if (error is not null) return BadRequest(new { mensaje = error });
        p.Copiar(dto);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var p = await _db.Participantes.FindAsync(id);
        if (p is null) return NotFound();
        _db.Participantes.Remove(p);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<string?> Validar(ParticipanteDto dto, int id)
    {
        if (!Catalogos.TiposParticipante.Contains(dto.Tipo)) return "Tipo de participante no válido.";
        var doc = dto.Documento.Trim();
        if (await _db.Participantes.AnyAsync(p => p.Documento == doc && p.Id != id))
            return "Ya existe un participante con ese documento.";
        return null;
    }
}
