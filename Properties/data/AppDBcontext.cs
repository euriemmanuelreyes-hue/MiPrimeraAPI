namespace MiPrimeraApi.Datos;

using MiPrimeraApi.modulos.Citas.Entidades;
using MiPrimeraApi.modulos.Pacientes.Entidades;
using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options) {
  public DbSet<Appointment> Appointments => Set<Appointment>();
  public DbSet<Paciente> Pacientes => Set<Paciente>();
  public DbSet<AppointmentPaciente> AppointmentPacientes => Set<AppointmentPaciente>();

  protected override void OnModelCreating(ModelBuilder modelBuilder) {
    base.OnModelCreating(modelBuilder);

    // El UUID lo genera PostgreSQL automáticamente
    modelBuilder.Entity<Appointment>()
      .Property(x => x.Uuid)
      .HasDefaultValueSql("gen_random_uuid()");

    modelBuilder.Entity<Paciente>()
      .Property(x => x.Uuid)
      .HasDefaultValueSql("gen_random_uuid()");

    modelBuilder.Entity<Appointment>().HasIndex(x => x.Uuid).IsUnique();
    modelBuilder.Entity<Paciente>().HasIndex(x => x.Uuid).IsUnique();

    // Relación muchos a muchos: Appointment (cita) <-> Paciente
    modelBuilder.Entity<AppointmentPaciente>()
      .HasKey(x => new { x.AppointmentId, x.PacienteId });

    modelBuilder.Entity<AppointmentPaciente>()
      .HasOne(x => x.Appointment)
      .WithMany(x => x.AppointmentPacientes)
      .HasForeignKey(x => x.AppointmentId);

    modelBuilder.Entity<AppointmentPaciente>()
      .HasOne(x => x.Paciente)
      .WithMany(x => x.AppointmentPacientes)
      .HasForeignKey(x => x.PacienteId);
  }
}