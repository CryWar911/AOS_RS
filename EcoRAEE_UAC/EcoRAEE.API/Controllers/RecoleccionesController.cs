using System.Security.Claims;
using EcoRAEE.API.Data;
using EcoRAEE.API.Models;
using EcoRAEE.API.Services;
using EcoRAEE.Shared.Constantes;
using EcoRAEE.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.API.Controllers;

/// <summary>Módulo 4: Registro de recolección de RAEE.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Todos)]
public class RecoleccionesController : ControllerBase
{
    private readonly AppDbContext _db;
    public RecoleccionesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<List<RecoleccionDto>> Listar([FromQuery] int? campanaId, [FromQuery] string? tipoResiduo)
    {
        var q = _db.Recolecciones.AsNoTracking().Include(r => r.Campana).AsQueryable();
        if (campanaId is > 0) q = q.Where(r => r.CampanaId == campanaId);
        if (!string.IsNullOrWhiteSpace(tipoResiduo)) q = q.Where(r => r.TipoResiduo == tipoResiduo);
        return (await q.OrderByDescending(r => r.Fecha).ThenByDescending(r => r.Id).ToListAsync())
            .Select(r => r.ADto()).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RecoleccionDto>> Obtener(int id)
    {
        var r = await _db.Recolecciones.AsNoTracking().Include(r => r.Campana).FirstOrDefaultAsync(r => r.Id == id);
        return r is null ? NotFound() : r.ADto();
    }

    [HttpPost]
    public async Task<ActionResult<RecoleccionDto>> Crear(RecoleccionDto dto)
    {
        var error = await Validar(dto);
        if (error is not null) return BadRequest(new { mensaje = error });
        var r = new Recoleccion { RegistradoPor = User.FindFirstValue(ClaimTypes.Name) };
        r.Copiar(dto);
        _db.Recolecciones.Add(r);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obtener), new { id = r.Id }, r.ADto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, RecoleccionDto dto)
    {
        var r = await _db.Recolecciones.FindAsync(id);
        if (r is null) return NotFound();
        var error = await Validar(dto);
        if (error is not null) return BadRequest(new { mensaje = error });
        r.Copiar(dto);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var r = await _db.Recolecciones.FindAsync(id);
        if (r is null) return NotFound();
        _db.Recolecciones.Remove(r);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<string?> Validar(RecoleccionDto dto)
    {
        if (!Catalogos.TiposResiduo.Contains(dto.TipoResiduo)) return "Tipo de residuo no válido.";
        if (dto.CampanaId is > 0 && !await _db.Campanas.AnyAsync(c => c.Id == dto.CampanaId))
            return "La campaña seleccionada no existe.";
        return null;
    }
}
