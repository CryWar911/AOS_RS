using System.ComponentModel.DataAnnotations;

namespace EcoRAEE.Shared.Dtos;

/// <summary>Actividades de sensibilización realizadas por los estudiantes dentro de una campaña.</summary>
public class ActividadDto
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una campaña")]
    [Display(Name = "Campaña")]
    public int CampanaId { get; set; }

    public string? CampanaNombre { get; set; }

    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(150)]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    public string Tipo { get; set; } = "Charla";

    [Required]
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

    [Range(0, 100000, ErrorMessage = "Valor no válido")]
    [Display(Name = "N.º de personas sensibilizadas")]
    public int NumeroAsistentes { get; set; }

    [Url(ErrorMessage = "Ingrese un enlace válido (https://...)")]
    [StringLength(500)]
    [Display(Name = "Enlace de evidencia (fotos / acta)")]
    public string? EvidenciaUrl { get; set; }
}

/// <summary>Módulo 2: Participantes (estudiantes, docentes y ciudadanos beneficiarios).</summary>
public class ParticipanteDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Los nombres son obligatorios")]
    [StringLength(80)]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios")]
    [StringLength(80)]
    public string Apellidos { get; set; } = string.Empty;

    [Required(ErrorMessage = "El documento es obligatorio")]
    [StringLength(20, MinimumLength = 8, ErrorMessage = "Entre 8 y 20 caracteres")]
    [Display(Name = "DNI / Código")]
    public string Documento { get; set; } = string.Empty;

    [Required]
    public string Tipo { get; set; } = "Estudiante";

    [EmailAddress(ErrorMessage = "Correo no válido")]
    [StringLength(120)]
    public string? Correo { get; set; }

    [StringLength(20)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [StringLength(150)]
    [Display(Name = "Escuela profesional / Procedencia")]
    public string? Procedencia { get; set; }

    public DateTime FechaRegistro { get; set; }

    public int TotalCampanas { get; set; }

    public string NombreCompleto => $"{Nombres} {Apellidos}".Trim();
}

/// <summary>Módulo 3: Material educativo (infografías, videos, PDF, noticias).</summary>
public class MaterialDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(150)]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    public string Tipo { get; set; } = "Infografía";

    [StringLength(1000)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El enlace es obligatorio")]
    [Url(ErrorMessage = "Ingrese un enlace válido (https://...)")]
    [StringLength(500)]
    [Display(Name = "Enlace (YouTube / Google Drive / web)")]
    public string Url { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de publicación")]
    public DateTime FechaPublicacion { get; set; } = DateTime.Today;

    [Display(Name = "Visible al público")]
    public bool Publicado { get; set; } = true;
}

/// <summary>Módulo 4: Recolección de RAEE.</summary>
public class RecoleccionDto
{
    public int Id { get; set; }

    [Display(Name = "Campaña")]
    public int? CampanaId { get; set; }

    public string? CampanaNombre { get; set; }

    [Required(ErrorMessage = "Seleccione el tipo de residuo")]
    [Display(Name = "Tipo de residuo")]
    public string TipoResiduo { get; set; } = string.Empty;

    [Range(1, 100000, ErrorMessage = "La cantidad debe ser mayor a 0")]
    [Display(Name = "Cantidad (unidades)")]
    public int Cantidad { get; set; } = 1;

    [Range(0.01, 100000, ErrorMessage = "El peso debe ser mayor a 0")]
    [Display(Name = "Peso (kg)")]
    public decimal PesoKg { get; set; }

    [Required(ErrorMessage = "El lugar es obligatorio")]
    [StringLength(150)]
    [Display(Name = "Lugar de recolección")]
    public string Lugar { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [StringLength(500)]
    public string? Observaciones { get; set; }

    [Display(Name = "Registrado por")]
    public string? RegistradoPor { get; set; }
}
