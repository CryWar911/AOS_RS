using System.ComponentModel.DataAnnotations;

namespace EcoRAEE.Shared.Dtos;

/// <summary>Módulo 1: Campañas ambientales.</summary>
public class CampanaDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(150)]
    [Display(Name = "Nombre de la campaña")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha es obligatoria")]
    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El lugar es obligatorio")]
    [StringLength(150)]
    public string Lugar { get; set; } = string.Empty;

    [Required(ErrorMessage = "El responsable es obligatorio")]
    [StringLength(120)]
    public string Responsable { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Required]
    public string Estado { get; set; } = "Programada";

    [Range(0, 100000, ErrorMessage = "La meta debe estar entre 0 y 100 000 kg")]
    [Display(Name = "Meta de recolección (kg)")]
    public decimal MetaKg { get; set; }

    // ---- Datos calculados (solo lectura, los llena la API) ----
    public int TotalParticipantes { get; set; }
    public int TotalActividades { get; set; }
    public decimal TotalKg { get; set; }
    public int TotalUnidades { get; set; }
}

/// <summary>Participante inscrito en una campaña (tabla intermedia).</summary>
public class InscripcionDto
{
    public int CampanaId { get; set; }
    public int ParticipanteId { get; set; }
    public string ParticipanteNombre { get; set; } = string.Empty;
    public string ParticipanteTipo { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public bool Asistio { get; set; }
    public DateTime FechaInscripcion { get; set; }
}

public class InscribirRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un participante")]
    public int ParticipanteId { get; set; }
}

public class AsistenciaRequest
{
    public bool Asistio { get; set; }
}
