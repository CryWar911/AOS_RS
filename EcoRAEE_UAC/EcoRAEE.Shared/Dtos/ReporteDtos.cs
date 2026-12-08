namespace EcoRAEE.Shared.Dtos;

/// <summary>Módulo 5: Indicadores de impacto social y ambiental.</summary>
public class IndicadoresDto
{
    public int TotalCampanas { get; set; }
    public int CampanasFinalizadas { get; set; }
    public int TotalParticipantes { get; set; }
    public int Estudiantes { get; set; }
    public int Docentes { get; set; }
    public int Beneficiarios { get; set; }
    public int TotalActividades { get; set; }
    public int PersonasSensibilizadas { get; set; }
    public decimal TotalKg { get; set; }
    public int TotalUnidades { get; set; }
    public int MaterialPublicado { get; set; }

    /// <summary>kg de RAEE recolectados por cada participante registrado.</summary>
    public decimal KgPorParticipante { get; set; }

    /// <summary>Porcentaje global de cumplimiento de metas de recolección.</summary>
    public decimal AvanceMetaGlobal { get; set; }
}

public class ParticipantesCampanaItem
{
    public int CampanaId { get; set; }
    public string Campana { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int Estudiantes { get; set; }
    public int Docentes { get; set; }
    public int Beneficiarios { get; set; }
    public int Total => Estudiantes + Docentes + Beneficiarios;
    public int Asistentes { get; set; }
    public int Actividades { get; set; }
    public int PersonasSensibilizadas { get; set; }
    public decimal KgRecolectados { get; set; }
    public decimal MetaKg { get; set; }
    public decimal AvanceMeta => MetaKg > 0 ? Math.Round(KgRecolectados * 100 / MetaKg, 1) : 0;
}

public class RaeeTipoItem
{
    public string Tipo { get; set; } = string.Empty;
    public int Unidades { get; set; }
    public decimal Kg { get; set; }
}

public class RaeeMesItem
{
    /// <summary>Formato "yyyy-MM".</summary>
    public string Mes { get; set; } = string.Empty;
    public int Unidades { get; set; }
    public decimal Kg { get; set; }
}

public class ConteoItem
{
    public string Etiqueta { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}

public class ReporteGeneralDto
{
    public DateTime FechaGeneracion { get; set; }
    public IndicadoresDto Indicadores { get; set; } = new();
    public List<ParticipantesCampanaItem> ParticipantesPorCampana { get; set; } = new();
    public List<RaeeTipoItem> RaeePorTipo { get; set; } = new();
    public List<RaeeMesItem> RaeePorMes { get; set; } = new();
    public List<ConteoItem> ActividadesPorTipo { get; set; } = new();
}
