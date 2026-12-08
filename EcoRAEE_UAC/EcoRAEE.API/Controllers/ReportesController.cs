using EcoRAEE.API.Data;
using EcoRAEE.Shared.Constantes;
using EcoRAEE.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.API.Controllers;

/// <summary>Módulo 5: Reportes e indicadores de impacto para la Comisión RSU.</summary>
[ApiController]
[Route("api/[controller]")]
public class ReportesController : ControllerBase
{
    private readonly AppDbContext _db;
    public ReportesController(AppDbContext db) => _db = db;

    /// <summary>Indicadores principales (públicos: se muestran en la página de inicio).</summary>
    [HttpGet("indicadores")]
    [AllowAnonymous]
    public async Task<IndicadoresDto> Indicadores()
    {
        var participantes = await _db.Participantes.AsNoTracking()
            .GroupBy(p => p.Tipo).Select(g => new { g.Key, Total = g.Count() }).ToListAsync();
        int Contar(string tipo) => participantes.FirstOrDefault(x => x.Key == tipo)?.Total ?? 0;

        var totalKg = await _db.Recolecciones.SumAsync(r => (decimal?)r.PesoKg) ?? 0;
        var totalParticipantes = participantes.Sum(x => x.Total);
        var metaTotal = await _db.Campanas.SumAsync(c => (decimal?)c.MetaKg) ?? 0;
        var kgConCampana = await _db.Recolecciones.Where(r => r.CampanaId != null).SumAsync(r => (decimal?)r.PesoKg) ?? 0;

        return new IndicadoresDto
        {
            TotalCampanas = await _db.Campanas.CountAsync(),
            CampanasFinalizadas = await _db.Campanas.CountAsync(c => c.Estado == "Finalizada"),
            TotalParticipantes = totalParticipantes,
            Estudiantes = Contar("Estudiante"),
            Docentes = Contar("Docente"),
            Beneficiarios = Contar("Beneficiario"),
            TotalActividades = await _db.Actividades.CountAsync(),
            PersonasSensibilizadas = await _db.Actividades.SumAsync(a => (int?)a.NumeroAsistentes) ?? 0,
            TotalKg = totalKg,
            TotalUnidades = await _db.Recolecciones.SumAsync(r => (int?)r.Cantidad) ?? 0,
            MaterialPublicado = await _db.Materiales.CountAsync(m => m.Publicado),
            KgPorParticipante = totalParticipantes > 0 ? Math.Round(totalKg / totalParticipantes, 2) : 0,
            AvanceMetaGlobal = metaTotal > 0 ? Math.Round(kgConCampana * 100 / metaTotal, 1) : 0
        };
    }

    /// <summary>Reporte completo para la Comisión de Responsabilidad Social Universitaria.</summary>
    [HttpGet("general")]
    [Authorize(Roles = Roles.AdminDocente)]
    public async Task<ReporteGeneralDto> General()
    {
        var porCampana = await _db.Campanas.AsNoTracking()
            .OrderBy(c => c.Fecha)
            .Select(c => new ParticipantesCampanaItem
            {
                CampanaId = c.Id,
                Campana = c.Nombre,
                Fecha = c.Fecha,
                Estado = c.Estado,
                Estudiantes = c.Inscripciones.Count(i => i.Participante!.Tipo == "Estudiante"),
                Docentes = c.Inscripciones.Count(i => i.Participante!.Tipo == "Docente"),
                Beneficiarios = c.Inscripciones.Count(i => i.Participante!.Tipo == "Beneficiario"),
                Asistentes = c.Inscripciones.Count(i => i.Asistio),
                Actividades = c.Actividades.Count,
                PersonasSensibilizadas = c.Actividades.Sum(a => (int?)a.NumeroAsistentes) ?? 0,
                KgRecolectados = c.Recolecciones.Sum(r => (decimal?)r.PesoKg) ?? 0,
                MetaKg = c.MetaKg
            }).ToListAsync();

        var porTipo = await _db.Recolecciones.AsNoTracking()
            .GroupBy(r => r.TipoResiduo)
            .Select(g => new RaeeTipoItem { Tipo = g.Key, Unidades = g.Sum(r => r.Cantidad), Kg = g.Sum(r => r.PesoKg) })
            .OrderByDescending(x => x.Kg).ToListAsync();

        var porMes = (await _db.Recolecciones.AsNoTracking()
                .GroupBy(r => new { r.Fecha.Year, r.Fecha.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Unidades = g.Sum(r => r.Cantidad), Kg = g.Sum(r => r.PesoKg) })
                .ToListAsync())
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .Select(x => new RaeeMesItem { Mes = $"{x.Year}-{x.Month:00}", Unidades = x.Unidades, Kg = x.Kg })
            .ToList();

        var actividades = await _db.Actividades.AsNoTracking()
            .GroupBy(a => a.Tipo)
            .Select(g => new ConteoItem { Etiqueta = g.Key, Cantidad = g.Count() })
            .OrderByDescending(x => x.Cantidad).ToListAsync();

        return new ReporteGeneralDto
        {
            FechaGeneracion = DateTime.Now,
            Indicadores = await Indicadores(),
            ParticipantesPorCampana = porCampana,
            RaeePorTipo = porTipo,
            RaeePorMes = porMes,
            ActividadesPorTipo = actividades
        };
    }
}
