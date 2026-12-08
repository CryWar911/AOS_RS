namespace EcoRAEE.Shared.Constantes;

/// <summary>
/// Roles del sistema. Se usan tanto en la API ([Authorize(Roles = ...)])
/// como en la Web (menús y botones visibles según el rol).
/// </summary>
public static class Roles
{
    /// <summary>Comisión de Responsabilidad Social Universitaria: control total.</summary>
    public const string Administrador = "Administrador";

    /// <summary>Docente responsable: gestiona campañas, material y reportes.</summary>
    public const string Docente = "Docente";

    /// <summary>Estudiante: registra actividades, participantes y recolecciones.</summary>
    public const string Estudiante = "Estudiante";

    // Combinaciones para atributos [Authorize]
    public const string AdminDocente = Administrador + "," + Docente;
    public const string Todos = Administrador + "," + Docente + "," + Estudiante;

    public static readonly string[] Lista = { Administrador, Docente, Estudiante };
}
