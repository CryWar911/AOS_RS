using EcoRAEE.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Campana> Campanas => Set<Campana>();
    public DbSet<ActividadSensibilizacion> Actividades => Set<ActividadSensibilizacion>();
    public DbSet<Participante> Participantes => Set<Participante>();
    public DbSet<CampanaParticipante> CampanaParticipantes => Set<CampanaParticipante>();
    public DbSet<MaterialEducativo> Materiales => Set<MaterialEducativo>();
    public DbSet<Recoleccion> Recolecciones => Set<Recoleccion>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Usuario>(e =>
        {
            e.ToTable("usuarios");
            e.Property(x => x.NombreCompleto).HasMaxLength(120).IsRequired();
            e.Property(x => x.Correo).HasMaxLength(120).IsRequired();
            e.HasIndex(x => x.Correo).IsUnique();
            e.Property(x => x.PasswordHash).HasMaxLength(100).IsRequired();
            e.Property(x => x.Rol).HasMaxLength(20).IsRequired();
        });

        mb.Entity<Campana>(e =>
        {
            e.ToTable("campanas");
            e.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
            e.Property(x => x.Fecha).HasColumnType("date");
            e.Property(x => x.Lugar).HasMaxLength(150).IsRequired();
            e.Property(x => x.Responsable).HasMaxLength(120).IsRequired();
            e.Property(x => x.Descripcion).HasMaxLength(2000);
            e.Property(x => x.Estado).HasMaxLength(20).IsRequired();
            e.Property(x => x.MetaKg).HasPrecision(10, 2);
        });

        mb.Entity<ActividadSensibilizacion>(e =>
        {
            e.ToTable("actividades_sensibilizacion");
            e.Property(x => x.Titulo).HasMaxLength(150).IsRequired();
            e.Property(x => x.Tipo).HasMaxLength(40).IsRequired();
            e.Property(x => x.Fecha).HasColumnType("date");
            e.Property(x => x.Lugar).HasMaxLength(150).IsRequired();
            e.Property(x => x.Responsable).HasMaxLength(120).IsRequired();
            e.Property(x => x.Descripcion).HasMaxLength(2000);
            e.Property(x => x.EvidenciaUrl).HasMaxLength(500);
            e.HasOne(x => x.Campana).WithMany(c => c.Actividades)
                .HasForeignKey(x => x.CampanaId).OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<Participante>(e =>
        {
            e.ToTable("participantes");
            e.Property(x => x.Nombres).HasMaxLength(80).IsRequired();
            e.Property(x => x.Apellidos).HasMaxLength(80).IsRequired();
            e.Property(x => x.Documento).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.Documento).IsUnique();
            e.Property(x => x.Tipo).HasMaxLength(20).IsRequired();
            e.Property(x => x.Correo).HasMaxLength(120);
            e.Property(x => x.Telefono).HasMaxLength(20);
            e.Property(x => x.Procedencia).HasMaxLength(150);
        });

        mb.Entity<CampanaParticipante>(e =>
        {
            e.ToTable("campana_participantes");
            e.HasKey(x => new { x.CampanaId, x.ParticipanteId });
            e.HasOne(x => x.Campana).WithMany(c => c.Inscripciones)
                .HasForeignKey(x => x.CampanaId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Participante).WithMany(p => p.Inscripciones)
                .HasForeignKey(x => x.ParticipanteId).OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<MaterialEducativo>(e =>
        {
            e.ToTable("materiales_educativos");
            e.Property(x => x.Titulo).HasMaxLength(150).IsRequired();
            e.Property(x => x.Tipo).HasMaxLength(30).IsRequired();
            e.Property(x => x.Descripcion).HasMaxLength(1000);
            e.Property(x => x.Url).HasMaxLength(500).IsRequired();
            e.Property(x => x.FechaPublicacion).HasColumnType("date");
        });

        mb.Entity<Recoleccion>(e =>
        {
            e.ToTable("recolecciones");
            e.Property(x => x.TipoResiduo).HasMaxLength(60).IsRequired();
            e.Property(x => x.PesoKg).HasPrecision(10, 2);
            e.Property(x => x.Lugar).HasMaxLength(150).IsRequired();
            e.Property(x => x.Fecha).HasColumnType("date");
            e.Property(x => x.Observaciones).HasMaxLength(500);
            e.Property(x => x.RegistradoPor).HasMaxLength(120);
            // Si se elimina la campaña, la recolección se conserva (sin campaña)
            e.HasOne(x => x.Campana).WithMany(c => c.Recolecciones)
                .HasForeignKey(x => x.CampanaId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
