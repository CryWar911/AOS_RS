using EcoRAEE.API.Data;
using EcoRAEE.API.Models;
using EcoRAEE.API.Services;
using EcoRAEE.Shared.Constantes;
using EcoRAEE.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.API.Controllers;

/// <summary>Actividades de sensibilización realizadas por los estudiantes.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Todos)]
public class ActividadesController : ControllerBase
{
    private readonly AppDbContext _db;
    public ActividadesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<List<ActividadDto>> Listar([FromQuery] int? campanaId)
    {
        var q = _db.Actividades.AsNoTracking().Include(a => a.Campana).AsQueryable();
        if (campanaId is > 0) q = q.Where(a => a.CampanaId == campanaId);
        return (await q.OrderByDescending(a => a.Fecha).ToListAsync()).Select(a => a.ADto()).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ActividadDto>> Obtener(int id)
    {
        var a = await _db.Actividades.AsNoTracking().Include(a => a.Campana).FirstOrDefaultAsync(a => a.Id == id);
        return a is null ? NotFound() : a.ADto();
    }

    [HttpPost]
    public async Task<ActionResult<ActividadDto>> Crear(ActividadDto dto)
    {
        var error = await Validar(dto);
        if (error is not null) return BadRequest(new { mensaje = error });
        var a = new ActividadSensibilizacion();
        a.Copiar(dto);
        _db.Actividades.Add(a);
        await _db.SaveChangesAsync();
        dto.Id = a.Id;
        return CreatedAtAction(nameof(Obtener), new { id = a.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActividadDto dto)
    {
        var a = await _db.Actividades.FindAsync(id);
        if (a is null) return NotFound();
        var error = await Validar(dto);
        if (error is not null) return BadRequest(new { mensaje = error });
        a.Copiar(dto);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var a = await _db.Actividades.FindAsync(id);
        if (a is null) return NotFound();
        _db.Actividades.Remove(a);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<string?> Validar(ActividadDto dto)
    {
        if (!Catalogos.TiposActividad.Contains(dto.Tipo)) return "Tipo de actividad no válido.";
        if (!await _db.Campanas.AnyAsync(c => c.Id == dto.CampanaId)) return "La campaña seleccionada no existe.";
        return null;
    }
}
