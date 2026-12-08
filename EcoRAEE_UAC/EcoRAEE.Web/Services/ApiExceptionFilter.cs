using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace EcoRAEE.Web.Services;

/// <summary>
/// Traduce los errores de comunicación con la API en respuestas amigables:
/// sesión vencida -> login, sin permiso -> acceso denegado, API caída -> página de aviso.
/// </summary>
public class ApiExceptionFilter : IAsyncExceptionFilter
{
    private readonly ITempDataDictionaryFactory _tempData;
    private readonly ILogger<ApiExceptionFilter> _logger;

    public ApiExceptionFilter(ITempDataDictionaryFactory tempData, ILogger<ApiExceptionFilter> logger)
    {
        _tempData = tempData;
        _logger = logger;
    }

    public async Task OnExceptionAsync(ExceptionContext context)
    {
        var http = context.HttpContext;
        switch (context.Exception)
        {
            case ApiNoAutorizadoException:
                await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                _tempData.GetTempData(http)["Error"] = "Su sesión expiró. Vuelva a iniciar sesión.";
                context.Result = new RedirectToActionResult("Login", "Cuenta", new { returnUrl = http.Request.Path.Value });
                context.ExceptionHandled = true;
                break;

            case ApiProhibidoException:
                context.Result = new RedirectToActionResult("AccesoDenegado", "Cuenta", null);
                context.ExceptionHandled = true;
                break;

            case ApiNoDisponibleException ex:
                _logger.LogError(ex.InnerException, "No se pudo conectar con EcoRAEE.API");
                context.Result = new ViewResult { ViewName = "ApiNoDisponible" };
                context.ExceptionHandled = true;
                break;
        }
    }
}
