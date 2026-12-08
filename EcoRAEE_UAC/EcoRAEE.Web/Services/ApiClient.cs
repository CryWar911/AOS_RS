using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using EcoRAEE.Shared.Dtos;

namespace EcoRAEE.Web.Services;

/// <summary>Resultado de una operación de escritura contra la API.</summary>
public record ApiResultado(bool Ok, string? Error = null);

public class ApiNoAutorizadoException : Exception { }
public class ApiProhibidoException : Exception { }
public class ApiNoDisponibleException : Exception
{
    public ApiNoDisponibleException(Exception inner) : base("El servicio EcoRAEE.API no está disponible.", inner) { }
}

/// <summary>
/// Cliente HTTP del servicio EcoRAEE.API. Adjunta el token JWT del usuario
/// en cada petición y usa los DTO de EcoRAEE.Shared como contrato.
/// </summary>
public class ApiClient
{
    public const string ClaimToken = "access_token";

    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _ctx;

    public ApiClient(HttpClient http, IHttpContextAccessor ctx)
    {
        _http = http;
        _ctx = ctx;
    }

    // ------------------------------------------------------------------ Autenticación

    public async Task<(LoginResponse? respuesta, string? error)> LoginAsync(LoginRequest req)
    {
        var resp = await Enviar(() => _http.PostAsJsonAsync("api/auth/login", req));
        if (resp.IsSuccessStatusCode)
            return (await resp.Content.ReadFromJsonAsync<LoginResponse>(), null);
        return (null, await LeerError(resp));
    }

    // ------------------------------------------------------------------ Operaciones genéricas

    /// <summary>GET que devuelve null si el recurso no existe (404).</summary>
    public async Task<T?> GetAsync<T>(string url)
    {
        var resp = await Enviar(() => _http.SendAsync(Crear(HttpMethod.Get, url)));
        if (resp.StatusCode == HttpStatusCode.NotFound) return default;
        await VerificarSeguridad(resp);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<T>();
    }

    public async Task<List<T>> GetListAsync<T>(string url) => await GetAsync<List<T>>(url) ?? new List<T>();

    public Task<ApiResultado> PostAsync<T>(string url, T cuerpo) => Escribir(HttpMethod.Post, url, cuerpo);

    public Task<ApiResultado> PutAsync<T>(string url, T cuerpo) => Escribir(HttpMethod.Put, url, cuerpo);

    public Task<ApiResultado> DeleteAsync(string url) => Escribir<object?>(HttpMethod.Delete, url, null);

    // ------------------------------------------------------------------ Internos

    private async Task<ApiResultado> Escribir<T>(HttpMethod metodo, string url, T cuerpo)
    {
        var req = Crear(metodo, url);
        if (cuerpo is not null) req.Content = JsonContent.Create(cuerpo);
        var resp = await Enviar(() => _http.SendAsync(req));
        await VerificarSeguridad(resp);
        return resp.IsSuccessStatusCode ? new ApiResultado(true) : new ApiResultado(false, await LeerError(resp));
    }

    private HttpRequestMessage Crear(HttpMethod metodo, string url)
    {
        var req = new HttpRequestMessage(metodo, url);
        var token = _ctx.HttpContext?.User.FindFirst(ClaimToken)?.Value;
        if (!string.IsNullOrEmpty(token))
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return req;
    }

    private static async Task<HttpResponseMessage> Enviar(Func<Task<HttpResponseMessage>> accion)
    {
        try { return await accion(); }
        catch (HttpRequestException ex) { throw new ApiNoDisponibleException(ex); }
        catch (TaskCanceledException ex) { throw new ApiNoDisponibleException(ex); }
    }

    private Task VerificarSeguridad(HttpResponseMessage resp)
    {
        // 401 en una petición con sesión iniciada = token vencido o inválido
        if (resp.StatusCode == HttpStatusCode.Unauthorized) throw new ApiNoAutorizadoException();
        if (resp.StatusCode == HttpStatusCode.Forbidden) throw new ApiProhibidoException();
        return Task.CompletedTask;
    }

    /// <summary>Extrae el mensaje de error de la API ({ mensaje } o ValidationProblemDetails).</summary>
    private static async Task<string> LeerError(HttpResponseMessage resp)
    {
        try
        {
            var json = await resp.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(json))
            {
                using var doc = JsonDocument.Parse(json);
                var raiz = doc.RootElement;
                if (raiz.TryGetProperty("mensaje", out var m)) return m.GetString() ?? "Error";
                if (raiz.TryGetProperty("errors", out var errores))
                    return string.Join(" ", errores.EnumerateObject()
                        .SelectMany(e => e.Value.EnumerateArray().Select(v => v.GetString())));
                if (raiz.TryGetProperty("title", out var t)) return t.GetString() ?? "Error";
            }
        }
        catch (JsonException) { }
        return $"La API respondió con el código {(int)resp.StatusCode} ({resp.ReasonPhrase}).";
    }
}
