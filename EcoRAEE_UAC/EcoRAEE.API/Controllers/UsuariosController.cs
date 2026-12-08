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

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Administrador)]
public class UsuariosController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsuariosController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<List<UsuarioDto>> Listar() =>
        (await _db.Usuarios.AsNoTracking().OrderBy(u => u.Rol).ThenBy(u => u.NombreCompleto).ToListAsync())
        .Select(u => u.ADto()).ToList();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioDto>> Obtener(int id)
    {
        var u = await _db.Usuarios.FindAsync(id);
        return u is null ? NotFound() : u.ADto();
    }

    [HttpPost]
    public async Task<ActionResult<UsuarioDto>> Crear(UsuarioDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest(new { mensaje = "La contraseña es obligatoria al crear un usuario." });
        var error = await Validar(dto, 0);
        if (error is not null) return BadRequest(new { mensaje = error });

        var u = new Usuario
        {
            NombreCompleto = dto.NombreCompleto.Trim(),
            Correo = dto.Correo.Trim().ToLower(),
            Rol = dto.Rol,
            Activo = dto.Activo,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };
        _db.Usuarios.Add(u);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obtener), new { id = u.Id }, u.ADto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, UsuarioDto dto)
    {
        var u = await _db.Usuarios.FindAsync(id);
        if (u is null) return NotFound();
        var error = await Validar(dto, id);
        if (error is not null) return BadRequest(new { mensaje = error });

        if (id == UsuarioActualId() && (!dto.Activo || dto.Rol != Roles.Administrador))
            return BadRequest(new { mensaje = "No puede desactivar ni quitar el rol de administrador a su propio usuario." });

        u.NombreCompleto = dto.NombreCompleto.Trim();
        u.Correo = dto.Correo.Trim().ToLower();
        u.Rol = dto.Rol;
        u.Activo = dto.Activo;
        if (!string.IsNullOrWhiteSpace(dto.Password))
            u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        if (id == UsuarioActualId())
            return BadRequest(new { mensaje = "No puede eliminar su propio usuario." });
        var u = await _db.Usuarios.FindAsync(id);
        if (u is null) return NotFound();
        _db.Usuarios.Remove(u);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private int UsuarioActualId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<string?> Validar(UsuarioDto dto, int id)
    {
        if (!Roles.Lista.Contains(dto.Rol)) return "Rol no válido.";
        var correo = dto.Correo.Trim().ToLower();
        if (await _db.Usuarios.AnyAsync(u => u.Correo == correo && u.Id != id))
            return "Ya existe un usuario con ese correo.";
        return null;
    }
}
