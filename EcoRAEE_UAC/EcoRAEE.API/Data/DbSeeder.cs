using EcoRAEE.API.Models;
using EcoRAEE.Shared.Constantes;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.API.Data;

/// <summary>
/// Aplica las migraciones al iniciar (esperando a que MySQL esté listo)
/// y carga datos iniciales de demostración si la base está vacía.
/// </summary>
public static class DbSeeder
{
    public static async Task InicializarAsync(IServiceProvider services, ILogger logger)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        const int intentos = 15;
        for (int i = 1; i <= intentos; i++)
        {
            try
            {
                await db.Database.MigrateAsync();
                break;
            }
            catch (Exception ex) when (i < intentos)
            {
                logger.LogWarning("MySQL aún no disponible (intento {I}/{N}): {Msg}", i, intentos, ex.Message);
                await Task.Delay(TimeSpan.FromSeconds(4));
            }
        }

        if (await db.Usuarios.AnyAsync()) return;

        logger.LogInformation("Cargando datos iniciales de EcoRAEE UAC...");

        // ---------- Usuarios (uno por rol) ----------
        db.Usuarios.AddRange(
            new Usuario { NombreCompleto = "Comisión RSU - Administrador", Correo = "admin@uandina.edu.pe", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123*"), Rol = Roles.Administrador },
            new Usuario { NombreCompleto = "Docente Responsable RSU", Correo = "docente@uandina.edu.pe", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Docente123*"), Rol = Roles.Docente },
            new Usuario { NombreCompleto = "Estudiante Voluntario", Correo = "estudiante@uandina.edu.pe", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Estudiante123*"), Rol = Roles.Estudiante }
        );

        // ---------- Campañas ----------
        var c1 = new Campana
        {
            Nombre = "Reciclatón RAEE UAC 2026-II",
            Fecha = new DateTime(2026, 10, 10),
            Lugar = "Campus Larapa - Explanada principal",
            Responsable = "Docente Responsable RSU",
            Descripcion = "Campaña de acopio de residuos de aparatos eléctricos y electrónicos dirigida a la comunidad universitaria.",
            Estado = "Finalizada",
            MetaKg = 300
        };
        var c2 = new Campana
        {
            Nombre = "Sensibilización RAEE en colegios de San Jerónimo",
            Fecha = new DateTime(2026, 11, 14),
            Lugar = "I.E. de San Jerónimo - Cusco",
            Responsable = "Docente Responsable RSU",
            Descripcion = "Charlas y talleres sobre el manejo responsable de RAEE para estudiantes de secundaria y padres de familia.",
            Estado = "Finalizada",
            MetaKg = 150
        };
        var c3 = new Campana
        {
            Nombre = "Punto Verde Electrónico - Plaza de Armas",
            Fecha = new DateTime(2026, 12, 12),
            Lugar = "Plaza de Armas del Cusco",
            Responsable = "Comisión RSU",
            Descripcion = "Instalación de un punto de acopio temporal de RAEE abierto a la ciudadanía.",
            Estado = "Programada",
            MetaKg = 400
        };
        db.Campanas.AddRange(c1, c2, c3);

        // ---------- Participantes ----------
        var participantes = new List<Participante>
        {
            new() { Nombres = "Luis", Apellidos = "Quispe Huamán", Documento = "74125896", Tipo = "Estudiante", Procedencia = "Ingeniería de Sistemas", Correo = "lquispe@uandina.edu.pe" },
            new() { Nombres = "María", Apellidos = "Condori Mamani", Documento = "73214569", Tipo = "Estudiante", Procedencia = "Ingeniería de Sistemas", Correo = "mcondori@uandina.edu.pe" },
            new() { Nombres = "José", Apellidos = "Ccahuana Sutta", Documento = "72589631", Tipo = "Estudiante", Procedencia = "Ingeniería Ambiental" },
            new() { Nombres = "Rosa", Apellidos = "Huillca Ttito", Documento = "71478523", Tipo = "Estudiante", Procedencia = "Ingeniería de Sistemas" },
            new() { Nombres = "Carlos", Apellidos = "Pumacahua Rojas", Documento = "41256398", Tipo = "Docente", Procedencia = "Escuela Profesional de Ingeniería de Sistemas" },
            new() { Nombres = "Ana", Apellidos = "Villafuerte Cusi", Documento = "23987456", Tipo = "Beneficiario", Procedencia = "San Jerónimo", Telefono = "984123456" },
            new() { Nombres = "Pedro", Apellidos = "Choque Apaza", Documento = "24785123", Tipo = "Beneficiario", Procedencia = "Wanchaq" },
            new() { Nombres = "Lucía", Apellidos = "Ayma Tupa", Documento = "45896321", Tipo = "Beneficiario", Procedencia = "San Sebastián" },
        };
        db.Participantes.AddRange(participantes);

        foreach (var p in participantes.Take(6))
            c1.Inscripciones.Add(new CampanaParticipante { Participante = p, Asistio = true, FechaInscripcion = new DateTime(2026, 10, 1) });
        foreach (var p in participantes.Where(p => p.Tipo != "Docente").Skip(1))
            c2.Inscripciones.Add(new CampanaParticipante { Participante = p, Asistio = true, FechaInscripcion = new DateTime(2026, 11, 5) });
        c3.Inscripciones.Add(new CampanaParticipante { Participante = participantes[0], FechaInscripcion = DateTime.Today });
        c3.Inscripciones.Add(new CampanaParticipante { Participante = participantes[4], FechaInscripcion = DateTime.Today });

        // ---------- Actividades de sensibilización ----------
        db.Actividades.AddRange(
            new ActividadSensibilizacion { Campana = c1, Titulo = "Charla: ¿Qué son los RAEE y por qué no van a la basura?", Tipo = "Charla", Fecha = new DateTime(2026, 10, 8), Lugar = "Auditorio Larapa", Responsable = "Luis Quispe Huamán", NumeroAsistentes = 85, EvidenciaUrl = "https://drive.google.com/", Descripcion = "Charla introductoria sobre los riesgos de los RAEE para la salud y el ambiente." },
            new ActividadSensibilizacion { Campana = c1, Titulo = "Difusión de la campaña en redes sociales", Tipo = "Difusión en redes", Fecha = new DateTime(2026, 10, 5), Lugar = "Redes sociales UAC", Responsable = "María Condori Mamani", NumeroAsistentes = 1200, EvidenciaUrl = "https://drive.google.com/" },
            new ActividadSensibilizacion { Campana = c2, Titulo = "Taller de clasificación de residuos electrónicos", Tipo = "Taller", Fecha = new DateTime(2026, 11, 14), Lugar = "I.E. de San Jerónimo", Responsable = "José Ccahuana Sutta", NumeroAsistentes = 60, EvidenciaUrl = "https://drive.google.com/" },
            new ActividadSensibilizacion { Campana = c2, Titulo = "Visita guiada y charla a padres de familia", Tipo = "Visita a colegio", Fecha = new DateTime(2026, 11, 15), Lugar = "I.E. de San Jerónimo", Responsable = "Rosa Huillca Ttito", NumeroAsistentes = 40 }
        );

        // ---------- Recolecciones ----------
        db.Recolecciones.AddRange(
            new Recoleccion { Campana = c1, TipoResiduo = "Computadoras y laptops", Cantidad = 12, PesoKg = 96.5m, Lugar = "Campus Larapa", Fecha = new DateTime(2026, 10, 10), RegistradoPor = "Estudiante Voluntario" },
            new Recoleccion { Campana = c1, TipoResiduo = "Monitores y televisores", Cantidad = 7, PesoKg = 84m, Lugar = "Campus Larapa", Fecha = new DateTime(2026, 10, 10), RegistradoPor = "Estudiante Voluntario" },
            new Recoleccion { Campana = c1, TipoResiduo = "Celulares y tablets", Cantidad = 45, PesoKg = 9.2m, Lugar = "Campus Larapa", Fecha = new DateTime(2026, 10, 10), RegistradoPor = "Estudiante Voluntario" },
            new Recoleccion { Campana = c1, TipoResiduo = "Cables y cargadores", Cantidad = 80, PesoKg = 18.4m, Lugar = "Campus Larapa", Fecha = new DateTime(2026, 10, 10), RegistradoPor = "Estudiante Voluntario" },
            new Recoleccion { Campana = c1, TipoResiduo = "Impresoras y periféricos", Cantidad = 9, PesoKg = 41.3m, Lugar = "Campus Larapa", Fecha = new DateTime(2026, 10, 10), RegistradoPor = "Estudiante Voluntario" },
            new Recoleccion { Campana = c2, TipoResiduo = "Pilas y baterías", Cantidad = 320, PesoKg = 14.8m, Lugar = "I.E. de San Jerónimo", Fecha = new DateTime(2026, 11, 14), RegistradoPor = "Docente Responsable RSU" },
            new Recoleccion { Campana = c2, TipoResiduo = "Pequeños electrodomésticos", Cantidad = 18, PesoKg = 52.6m, Lugar = "I.E. de San Jerónimo", Fecha = new DateTime(2026, 11, 14), RegistradoPor = "Docente Responsable RSU" },
            new Recoleccion { Campana = c2, TipoResiduo = "Celulares y tablets", Cantidad = 22, PesoKg = 4.1m, Lugar = "I.E. de San Jerónimo", Fecha = new DateTime(2026, 11, 14), RegistradoPor = "Docente Responsable RSU" }
        );

        // ---------- Material educativo (enlaces de ejemplo) ----------
        db.Materiales.AddRange(
            new MaterialEducativo { Titulo = "¿Qué son los RAEE?", Tipo = "Video", Url = "https://www.youtube.com/results?search_query=residuos+de+aparatos+electricos+y+electronicos", Descripcion = "Video introductorio sobre los residuos de aparatos eléctricos y electrónicos (enlace de ejemplo).", FechaPublicacion = new DateTime(2026, 9, 20) },
            new MaterialEducativo { Titulo = "Infografía: separa tus RAEE en casa", Tipo = "Infografía", Url = "https://drive.google.com/", Descripcion = "Pasos para separar y almacenar los RAEE antes de entregarlos (enlace de ejemplo).", FechaPublicacion = new DateTime(2026, 9, 25) },
            new MaterialEducativo { Titulo = "Guía de manejo responsable de RAEE", Tipo = "Documento PDF", Url = "https://drive.google.com/", Descripcion = "Documento con recomendaciones para la entrega de RAEE a operadores autorizados (enlace de ejemplo).", FechaPublicacion = new DateTime(2026, 10, 1) },
            new MaterialEducativo { Titulo = "UAC recolectó más de 250 kg de RAEE", Tipo = "Noticia", Url = "https://www.uandina.edu.pe/", Descripcion = "Resultados de la Reciclatón RAEE UAC 2026-II (enlace de ejemplo).", FechaPublicacion = new DateTime(2026, 10, 15) }
        );

        await db.SaveChangesAsync();
    }
}
