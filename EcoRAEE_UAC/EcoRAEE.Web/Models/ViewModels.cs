using EcoRAEE.Shared.Dtos;

namespace EcoRAEE.Web.Models;

public class InicioViewModel
{
    public IndicadoresDto Indicadores { get; set; } = new();
    public List<CampanaDto> Campanas { get; set; } = new();
    public List<MaterialDto> Materiales { get; set; } = new();
}

public class CampanaDetalleViewModel
{
    public CampanaDto Campana { get; set; } = new();
    public List<InscripcionDto> Inscritos { get; set; } = new();
    public List<ActividadDto> Actividades { get; set; } = new();
    public List<RecoleccionDto> Recolecciones { get; set; } = new();

    /// <summary>Participantes que aún no están inscritos (para el combo "Inscribir").</summary>
    public List<ParticipanteDto> Disponibles { get; set; } = new();
}
