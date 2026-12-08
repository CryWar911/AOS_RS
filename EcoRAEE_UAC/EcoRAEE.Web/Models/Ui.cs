using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcoRAEE.Web.Models;

/// <summary>Ayudas de presentación compartidas por las vistas.</summary>
public static class Ui
{
    public static string ClaseEstado(string estado) => estado switch
    {
        "Programada" => "text-bg-primary",
        "En curso" => "text-bg-warning",
        "Finalizada" => "text-bg-success",
        _ => "text-bg-secondary"
    };

    public static string IconoEstado(string estado) => estado switch
    {
        "Programada" => "bi-calendar-event",
        "En curso" => "bi-hourglass-split",
        "Finalizada" => "bi-check-circle",
        _ => "bi-circle"
    };

    public static string IconoMaterial(string tipo) => tipo switch
    {
        "Video" => "bi-youtube text-danger",
        "Infografía" => "bi-image text-primary",
        "Documento PDF" => "bi-file-earmark-pdf text-danger",
        "Noticia" => "bi-newspaper text-secondary",
        _ => "bi-link-45deg"
    };

    public static string ClaseTipoParticipante(string tipo) => tipo switch
    {
        "Estudiante" => "text-bg-primary",
        "Docente" => "text-bg-warning",
        "Beneficiario" => "text-bg-info",
        _ => "text-bg-secondary"
    };

    public static SelectList Lista(IEnumerable<string> valores, string? seleccionado = null) =>
        new(valores, seleccionado);
}
