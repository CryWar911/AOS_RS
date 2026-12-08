using EcoRAEE.API.Models;
using EcoRAEE.Shared.Dtos;

namespace EcoRAEE.API.Services;

/// <summary>Conversión entre entidades (BD) y DTO (contrato compartido con la Web).</summary>
public static class Mapeos
{
    public static UsuarioDto ADto(this Usuario u) => new()
    {
        Id = u.Id, NombreCompleto = u.NombreCompleto, Correo = u.Correo,
        Rol = u.Rol, Activo = u.Activo, FechaRegistro = u.FechaRegistro
    };

    public static void Copiar(this Campana e, CampanaDto d)
    {
        e.Nombre = d.Nombre.Trim();
        e.Fecha = d.Fecha.Date;
        e.Lugar = d.Lugar.Trim();
        e.Responsable = d.Responsable.Trim();
        e.Descripcion = d.Descripcion;
        e.Estado = d.Estado;
        e.MetaKg = d.MetaKg;
    }

    public static ActividadDto ADto(this ActividadSensibilizacion a) => new()
    {
        Id = a.Id, CampanaId = a.CampanaId, CampanaNombre = a.Campana?.Nombre,
        Titulo = a.Titulo, Tipo = a.Tipo, Fecha = a.Fecha, Lugar = a.Lugar,
        Responsable = a.Responsable, Descripcion = a.Descripcion,
        NumeroAsistentes = a.NumeroAsistentes, EvidenciaUrl = a.EvidenciaUrl
    };

    public static void Copiar(this ActividadSensibilizacion e, ActividadDto d)
    {
        e.CampanaId = d.CampanaId;
        e.Titulo = d.Titulo.Trim();
        e.Tipo = d.Tipo;
        e.Fecha = d.Fecha.Date;
        e.Lugar = d.Lugar.Trim();
        e.Responsable = d.Responsable.Trim();
        e.Descripcion = d.Descripcion;
        e.NumeroAsistentes = d.NumeroAsistentes;
        e.EvidenciaUrl = d.EvidenciaUrl;
    }

    public static ParticipanteDto ADto(this Participante p) => new()
    {
        Id = p.Id, Nombres = p.Nombres, Apellidos = p.Apellidos, Documento = p.Documento,
        Tipo = p.Tipo, Correo = p.Correo, Telefono = p.Telefono, Procedencia = p.Procedencia,
        FechaRegistro = p.FechaRegistro, TotalCampanas = p.Inscripciones.Count
    };

    public static void Copiar(this Participante e, ParticipanteDto d)
    {
        e.Nombres = d.Nombres.Trim();
        e.Apellidos = d.Apellidos.Trim();
        e.Documento = d.Documento.Trim();
        e.Tipo = d.Tipo;
        e.Correo = d.Correo;
        e.Telefono = d.Telefono;
        e.Procedencia = d.Procedencia;
    }

    public static MaterialDto ADto(this MaterialEducativo m) => new()
    {
        Id = m.Id, Titulo = m.Titulo, Tipo = m.Tipo, Descripcion = m.Descripcion,
        Url = m.Url, FechaPublicacion = m.FechaPublicacion, Publicado = m.Publicado
    };

    public static void Copiar(this MaterialEducativo e, MaterialDto d)
    {
        e.Titulo = d.Titulo.Trim();
        e.Tipo = d.Tipo;
        e.Descripcion = d.Descripcion;
        e.Url = d.Url.Trim();
        e.FechaPublicacion = d.FechaPublicacion.Date;
        e.Publicado = d.Publicado;
    }

    public static RecoleccionDto ADto(this Recoleccion r) => new()
    {
        Id = r.Id, CampanaId = r.CampanaId, CampanaNombre = r.Campana?.Nombre,
        TipoResiduo = r.TipoResiduo, Cantidad = r.Cantidad, PesoKg = r.PesoKg,
        Lugar = r.Lugar, Fecha = r.Fecha, Observaciones = r.Observaciones,
        RegistradoPor = r.RegistradoPor
    };

    public static void Copiar(this Recoleccion e, RecoleccionDto d)
    {
        e.CampanaId = d.CampanaId is > 0 ? d.CampanaId : null;
        e.TipoResiduo = d.TipoResiduo;
        e.Cantidad = d.Cantidad;
        e.PesoKg = d.PesoKg;
        e.Lugar = d.Lugar.Trim();
        e.Fecha = d.Fecha.Date;
        e.Observaciones = d.Observaciones;
    }
}
