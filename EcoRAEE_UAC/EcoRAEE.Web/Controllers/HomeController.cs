using System.Diagnostics;
using EcoRAEE.Shared.Dtos;
using EcoRAEE.Web.Models;
using EcoRAEE.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoRAEE.Web.Controllers;

/// <summary>Página pública de sensibilización: indicadores, campañas y material.</summary>
public class HomeController : BaseController
{
    public HomeController(ApiClient api) : base(api) { }

    public async Task<IActionResult> Index()
    {
        var modelo = new InicioViewModel
        {
            Indicadores = await Api.GetAsync<IndicadoresDto>("api/reportes/indicadores") ?? new(),
            Campanas = await Api.GetListAsync<CampanaDto>("api/campanas"),
            Materiales = (await Api.GetListAsync<MaterialDto>("api/materiales/publicados")).Take(4).ToList()
        };
        return View(modelo);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
