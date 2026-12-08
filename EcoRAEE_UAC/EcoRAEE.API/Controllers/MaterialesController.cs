using EcoRAEE.API.Data;
using EcoRAEE.API.Models;
using EcoRAEE.API.Services;
using EcoRAEE.Shared.Constantes;
using EcoRAEE.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.API.Controllers;

/// <summary>Módulo 3: Material educativo digital sobre RAEE.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.AdminDocente)]
public class MaterialesController : ControllerBase
{
    private readonly AppDbContext _db;
    public MaterialesController(AppDbContext db) => _db = db;

    /// <summary>Material publicado: acceso público para la sensibilización de la población.</summary>
    [HttpGet("publicados")]
    [AllowAnonymous]
    public async Task<List<MaterialDto>> Publicados([FromQuery] string? tipo)
    {
        var q = _db.Materiales.AsNoTracking().Where(m => m.Publicado);
        if (!string.IsNullOrWhiteSpace(tipo)) q = q.Where(m => m.Tipo == tipo);
        return (await q.OrderByDescending(m => m.FechaPublicacion).ToListAsync()).Select(m => m.ADto()).ToList();
    }

    /// <summary>Todo el material, incluido el no publicado (gestión).</summary>
    [HttpGet]
    public async Task<List<MaterialDto>> Listar() =>
        (await _db.Materiales.AsNoTracking().OrderByDescending(m => m.FechaPublicacion).ToListAsync())
        .Select(m => m.ADto()).ToList();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MaterialDto>> Obtener(int id)
    {
        var m = await _db.Materiales.FindAsync(id);
        return m is null ? NotFound() : m.ADto();
    }

    [HttpPost]
    public async Task<ActionResult<MaterialDto>> Crear(MaterialDto dto)
    {
        if (!Catalogos.TiposMaterial.Contains(dto.Tipo)) return BadRequest(new { mensaje = "Tipo de material no válido." });
        var m = new MaterialEducativo();
        m.Copiar(dto);
        _db.Materiales.Add(m);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obtener), new { id = m.Id }, m.ADto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, MaterialDto dto)
    {
        if (!Catalogos.TiposMaterial.Contains(dto.Tipo)) return BadRequest(new { mensaje = "Tipo de material no válido." });
        var m = await _db.Materiales.FindAsync(id);
        if (m is null) return NotFound();
        m.Copiar(dto);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var m = await _db.Materiales.FindAsync(id);
        if (m is null) return NotFound();
        _db.Materiales.Remove(m);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
