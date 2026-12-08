using System.Security.Claims;
using EcoRAEE.API.Data;
using EcoRAEE.API.Services;
using EcoRAEE.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokens;

    public AuthController(AppDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    /// <summary>Inicia sesión y devuelve un token JWT con el rol del usuario.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest req)
    {
        var correo = req.Correo.Trim().ToLower();
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Correo == correo);

        if (usuario is null || !BCrypt.Net.BCrypt.Verify(req.Password, usuario.PasswordHash))
            return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });

        if (!usuario.Activo)
            return Unauthorized(new { mensaje = "El usuario está desactivado. Contacte a la Comisión RSU." });

        var (token, expira) = _tokens.GenerarToken(usuario);
        return new LoginResponse
        {
            Token = token,
            Expira = expira,
            UsuarioId = usuario.Id,
            NombreCompleto = usuario.NombreCompleto,
            Correo = usuario.Correo,
            Rol = usuario.Rol
        };
    }

    /// <summary>Devuelve los datos del usuario autenticado.</summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UsuarioDto>> Yo()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var u = await _db.Usuarios.FindAsync(id);
        return u is null ? NotFound() : u.ADto();
    }
}
