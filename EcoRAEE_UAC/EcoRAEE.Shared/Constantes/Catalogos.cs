namespace EcoRAEE.Shared.Constantes;

/// <summary>
/// Listas de valores fijos del sistema (combos de los formularios y validación en la API).
/// </summary>
public static class Catalogos
{
    public static readonly string[] EstadosCampana =
    {
        "Programada", "En curso", "Finalizada"
    };

    public static readonly string[] TiposParticipante =
    {
        "Estudiante", "Docente", "Beneficiario"
    };

    public static readonly string[] TiposMaterial =
    {
        "Infografía", "Video", "Documento PDF", "Noticia"
    };

    public static readonly string[] TiposActividad =
    {
        "Charla", "Taller", "Feria ambiental", "Difusión en redes", "Visita a colegio", "Punto de acopio"
    };

    /// <summary>Categorías de RAEE (basadas en la clasificación usual de aparatos eléctricos y electrónicos).</summary>
    public static readonly string[] TiposResiduo =
    {
        "Computadoras y laptops",
        "Celulares y tablets",
        "Monitores y televisores",
        "Impresoras y periféricos",
        "Pilas y baterías",
        "Pequeños electrodomésticos",
        "Grandes electrodomésticos",
        "Cables y cargadores",
        "Otros"
    };
}
