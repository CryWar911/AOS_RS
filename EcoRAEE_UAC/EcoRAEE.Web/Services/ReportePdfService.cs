using System.Globalization;
using EcoRAEE.Shared.Dtos;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EcoRAEE.Web.Services;

/// <summary>
/// Genera el "Reporte de Impacto RSU" en PDF con QuestPDF:
/// indicadores, gráficos de barras y tablas de detalle.
/// </summary>
public class ReportePdfService
{
    private const string Verde = "#1b5e20";
    private const string VerdeClaro = "#e8f5e9";
    private const string Azul = "#257de0";      // serie única (kg)
    private const string Naranja = "#f47230";   // serie 2 (docentes)
    private const string Aqua = "#00b894";      // serie 3 (beneficiarios)
    private const string Gris = "#666666";
    private const string Linea = "#e7e7e7";

    private static readonly CultureInfo Pe = CultureInfo.CurrentCulture;

    public byte[] Generar(ReporteGeneralDto r, string generadoPor)
    {
        var ind = r.Indicadores;

        return Document.Create(doc =>
        {
            doc.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.6f, Unit.Centimetre);
                page.DefaultTextStyle(t => t.FontSize(9.5f).FontColor("#191919"));

                // ---------------- Encabezado ----------------
                page.Header().PaddingBottom(10).Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("UNIVERSIDAD ANDINA DEL CUSCO").Bold().FontSize(13).FontColor(Verde);
                            c.Item().Text("Comisión de Responsabilidad Social Universitaria").FontSize(10).FontColor(Gris);
                            c.Item().PaddingTop(4).Text("Reporte de Impacto - Gestión de RAEE (EcoRAEE UAC)").Bold().FontSize(12);
                        });
                        row.ConstantItem(210).AlignRight().Column(c =>
                        {
                            c.Item().AlignRight().Text($"Fecha: {r.FechaGeneracion:dd/MM/yyyy HH:mm}").FontSize(8.5f).FontColor(Gris);
                            c.Item().AlignRight().Text($"Generado por: {generadoPor}").FontSize(8.5f).FontColor(Gris);
                        });
                    });
                    col.Item().PaddingTop(6).LineHorizontal(2).LineColor(Verde);
                });

                // ---------------- Contenido ----------------
                page.Content().Column(col =>
                {
                    col.Spacing(14);

                    // Indicadores
                    col.Item().Element(Titulo("1. Indicadores de impacto"));
                    col.Item().Table(t =>
                    {
                        t.ColumnsDefinition(c => { for (int i = 0; i < 4; i++) c.RelativeColumn(); });
                        void Kpi(string valor, string etiqueta) =>
                            t.Cell().Padding(3).Background(VerdeClaro).Padding(8).Column(c =>
                            {
                                c.Item().Text(valor).Bold().FontSize(15).FontColor(Verde);
                                c.Item().Text(etiqueta).FontSize(8).FontColor(Gris);
                            });
                        Kpi(Kg(ind.TotalKg), "RAEE recolectados");
                        Kpi(ind.TotalUnidades.ToString("N0", Pe), "Aparatos recolectados");
                        Kpi(ind.TotalCampanas.ToString(), $"Campañas ({ind.CampanasFinalizadas} finalizadas)");
                        Kpi($"{ind.AvanceMetaGlobal:0.#} %", "Cumplimiento de metas");
                        Kpi(ind.TotalParticipantes.ToString(), "Participantes registrados");
                        Kpi(ind.Beneficiarios.ToString(), "Ciudadanos beneficiarios");
                        Kpi(ind.PersonasSensibilizadas.ToString("N0", Pe), "Personas sensibilizadas");
                        Kpi(ind.TotalActividades.ToString(), "Actividades realizadas");
                    });
                    col.Item().Text(t =>
                    {
                        t.Span("Participantes: ").Bold();
                        t.Span($"{ind.Estudiantes} estudiantes, {ind.Docentes} docentes y {ind.Beneficiarios} ciudadanos beneficiarios. ");
                        t.Span("Promedio: ").Bold();
                        t.Span($"{ind.KgPorParticipante:0.##} kg de RAEE por participante. ");
                        t.Span("Material educativo publicado: ").Bold();
                        t.Span($"{ind.MaterialPublicado} recursos.");
                    });

                    // RAEE por tipo
                    col.Item().Element(Titulo("2. RAEE recolectados por tipo de residuo (kg)"));
                    col.Item().Element(Barras(r.RaeePorTipo.Select(x => (x.Tipo, x.Kg, $"{Kg(x.Kg)} · {x.Unidades} und.")).ToList(), Azul));

                    // RAEE por mes
                    col.Item().Element(Titulo("3. Evolución mensual de la recolección (kg)"));
                    col.Item().Element(Barras(r.RaeePorMes.Select(x => (NombreMes(x.Mes), x.Kg, Kg(x.Kg))).ToList(), Azul));

                    // Participantes por campaña
                    col.Item().Element(Titulo("4. Participantes y resultados por campaña"));
                    col.Item().Element(Leyenda);
                    col.Item().Element(BarrasApiladas(r.ParticipantesPorCampana));
                    col.Item().Table(t =>
                    {
                        t.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(4); c.ConstantColumn(60); c.ConstantColumn(34); c.ConstantColumn(34);
                            c.ConstantColumn(34); c.ConstantColumn(40); c.ConstantColumn(50); c.ConstantColumn(44);
                        });
                        t.Header(h =>
                        {
                            foreach (var titulo in new[] { "Campaña", "Fecha", "Est.", "Doc.", "Benef.", "Sensib.", "kg", "Meta" })
                                h.Cell().Background(Verde).Padding(4).Text(titulo).FontColor(Colors.White).Bold().FontSize(8.5f);
                        });
                        foreach (var c in r.ParticipantesPorCampana)
                        {
                            Celda(t, c.Campana);
                            Celda(t, c.Fecha.ToString("dd/MM/yyyy"));
                            Celda(t, c.Estudiantes.ToString(), true);
                            Celda(t, c.Docentes.ToString(), true);
                            Celda(t, c.Beneficiarios.ToString(), true);
                            Celda(t, c.PersonasSensibilizadas.ToString("N0", Pe), true);
                            Celda(t, c.KgRecolectados.ToString("N1", Pe), true);
                            Celda(t, c.MetaKg > 0 ? $"{c.AvanceMeta:0.#}%" : "-", true);
                        }
                    });

                    // Actividades por tipo
                    col.Item().ShowEntire().Column(sec =>
                    {
                        sec.Spacing(14);
                        sec.Item().Element(Titulo("5. Actividades de sensibilización por tipo"));
                        sec.Item().Element(Barras(r.ActividadesPorTipo.Select(x => (x.Etiqueta, (decimal)x.Cantidad, x.Cantidad.ToString())).ToList(), Azul));
                    });

                    col.Item().PaddingTop(6).Background("#f9f9f9").Padding(8).Text(
                        "Los RAEE recolectados se derivan a operadores autorizados para su tratamiento, evitando que metales pesados " +
                        "y sustancias peligrosas lleguen a rellenos sanitarios. Este reporte se genera automáticamente a partir de los " +
                        "registros del sistema EcoRAEE UAC.").FontSize(8.5f).FontColor(Gris).Italic();
                });

                // ---------------- Pie de página ----------------
                page.Footer().AlignCenter().Text(t =>
                {
                    t.DefaultTextStyle(s => s.FontSize(8).FontColor(Gris));
                    t.Span("EcoRAEE UAC - Arquitectura Orientada a Servicios 2026-II · Página ");
                    t.CurrentPageNumber();
                    t.Span(" de ");
                    t.TotalPages();
                });
            });
        }).GeneratePdf();
    }

    // ===================== Componentes =====================

    private static Action<IContainer> Titulo(string texto) => c =>
        c.BorderBottom(1).BorderColor(Linea).PaddingBottom(3).Text(texto).Bold().FontSize(11).FontColor(Verde);

    /// <summary>Barras horizontales de una sola serie con etiqueta de valor.</summary>
    private static Action<IContainer> Barras(List<(string etiqueta, decimal valor, string texto)> datos, string color) => c =>
    {
        if (datos.Count == 0) { c.Text("Sin datos registrados.").FontColor(Gris); return; }
        var max = datos.Max(d => d.valor);
        c.Column(col =>
        {
            col.Spacing(4);
            foreach (var (etiqueta, valor, texto) in datos)
            {
                var proporcion = max > 0 ? (float)(valor / max) : 0f;
                col.Item().Row(row =>
                {
                    row.ConstantItem(150).AlignMiddle().Text(etiqueta).FontSize(8.5f);
                    row.RelativeItem().AlignMiddle().Height(11).Row(barra =>
                    {
                        if (proporcion > 0) barra.RelativeItem(Math.Max(proporcion, 0.005f)).Background(color);
                        if (proporcion < 1) barra.RelativeItem(1 - proporcion);
                    });
                    row.ConstantItem(95).PaddingLeft(6).AlignMiddle().Text(texto).FontSize(8.5f).FontColor(Gris);
                });
            }
        });
    };

    private static void Leyenda(IContainer c) => c.Row(row =>
    {
        foreach (var (nombre, color) in new[] { ("Estudiantes", Azul), ("Docentes", Naranja), ("Beneficiarios", Aqua) })
        {
            row.AutoItem().AlignMiddle().Width(9).Height(9).Background(color);
            row.AutoItem().PaddingLeft(3).PaddingRight(12).Text(nombre).FontSize(8.5f).FontColor(Gris);
        }
    });

    /// <summary>Barras apiladas: participantes por tipo en cada campaña.</summary>
    private static Action<IContainer> BarrasApiladas(List<ParticipantesCampanaItem> datos) => c =>
    {
        if (datos.Count == 0) { c.Text("Sin campañas registradas.").FontColor(Gris); return; }
        var max = Math.Max(1, datos.Max(d => d.Total));
        c.Column(col =>
        {
            col.Spacing(4);
            foreach (var d in datos)
            {
                col.Item().Row(row =>
                {
                    row.ConstantItem(150).AlignMiddle().Text(d.Campana).FontSize(8.5f).ClampLines(1);
                    row.RelativeItem().AlignMiddle().Height(11).Row(barra =>
                    {
                        void Segmento(int n, string color)
                        {
                            if (n > 0) barra.RelativeItem(n).PaddingRight(1).Background(color);
                        }
                        Segmento(d.Estudiantes, Azul);
                        Segmento(d.Docentes, Naranja);
                        Segmento(d.Beneficiarios, Aqua);
                        if (d.Total < max) barra.RelativeItem(max - d.Total);
                    });
                    row.ConstantItem(95).PaddingLeft(6).AlignMiddle().Text($"{d.Total} participantes").FontSize(8.5f).FontColor(Gris);
                });
            }
        });
    };

    private static void Celda(TableDescriptor t, string texto, bool derecha = false)
    {
        var celda = t.Cell().BorderBottom(1).BorderColor(Linea).Padding(4);
        if (derecha) celda.AlignRight().Text(texto).FontSize(8.5f);
        else celda.Text(texto).FontSize(8.5f);
    }

    private static string Kg(decimal kg) => $"{kg.ToString("N1", Pe)} kg";

    private static string NombreMes(string yyyyMM)
    {
        if (DateTime.TryParseExact(yyyyMM + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var f))
            return CultureInfo.GetCultureInfo("es-PE").TextInfo.ToTitleCase(f.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("es-PE")));
        return yyyyMM;
    }
}
