namespace EcoRAEE.API.Models;

// Entidades de la base de datos (solo las conoce la API).
// Lo que viaja hacia la Web son los DTO del proyecto EcoRAEE.Shared.

public class Usuario
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}

public class Campana
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Lugar { get; set; } = string.Empty;
    public string Responsable { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string Estado { get; set; } = "Programada";
    public decimal MetaKg { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public ICollection<CampanaParticipante> Inscripciones { get; set; } = new List<CampanaParticipante>();
    public ICollection<ActividadSensibilizacion> Actividades { get; set; } = new List<ActividadSensibilizacion>();
    public ICollection<Recoleccion> Recolecciones { get; set; } = new List<Recoleccion>();
}

public class ActividadSensibilizacion
{
    public int Id { get; set; }
    public int CampanaId { get; set; }
    public Campana? Campana { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Lugar { get; set; } = string.Empty;
    public string Responsable { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int NumeroAsistentes { get; set; }
    public string? EvidenciaUrl { get; set; }
}

public class Participante
{
    public int Id { get; set; }
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string? Correo { get; set; }
    public string? Telefono { get; set; }
    public string? Procedencia { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public ICollection<CampanaParticipante> Inscripciones { get; set; } = new List<CampanaParticipante>();
}

/// <summary>Relación muchos a muchos entre campañas y participantes.</summary>
public class CampanaParticipante
{
    public int CampanaId { get; set; }
    public Campana? Campana { get; set; }
    public int ParticipanteId { get; set; }
    public Participante? Participante { get; set; }
    public bool Asistio { get; set; }
    public DateTime FechaInscripcion { get; set; } = DateTime.Now;
}

public class MaterialEducativo
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string Url { get; set; } = string.Empty;
    public DateTime FechaPublicacion { get; set; }
    public bool Publicado { get; set; } = true;
}

public class Recoleccion
{
    public int Id { get; set; }
    public int? CampanaId { get; set; }
    public Campana? Campana { get; set; }
    public string TipoResiduo { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PesoKg { get; set; }
    public string Lugar { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string? Observaciones { get; set; }
    public string? RegistradoPor { get; set; }
}
