using EcoRAEE.Shared.Constantes;
using EcoRAEE.Shared.Dtos;
using EcoRAEE.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoRAEE.Web.Controllers;

/// <summary>Módulo 5: reportes con gráficos y exportación a PDF para la Comisión RSU.</summary>
[Authorize(Roles = Roles.AdminDocente)]
public class ReportesController : BaseController
{
    private readonly ReportePdfService _pdf;

    public ReportesController(ApiClient api, ReportePdfService pdf) : base(api) => _pdf = pdf;

    public async Task<IActionResult> Index()
    {
        var reporte = await Api.GetAsync<ReporteGeneralDto>("api/reportes/general") ?? new();
        return View(reporte);
    }

    public async Task<IActionResult> ExportarPdf()
    {
        var reporte = await Api.GetAsync<ReporteGeneralDto>("api/reportes/general") ?? new();
        var bytes = _pdf.Generar(reporte, User.Identity?.Name ?? "");
        return File(bytes, "application/pdf", $"Reporte_RSU_EcoRAEE_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
    }
}
