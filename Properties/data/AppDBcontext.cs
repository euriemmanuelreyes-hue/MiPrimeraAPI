namespace MiPrimeraApi.Datos;

using MiPrimeraApi.modulos.Citas.Entidades;
using MiPrimeraApi.modulos.Pacientes.Entidades;
using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Paciente> Pacientes => Set<Paciente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Appointment>()
            .Property(x => x.Uuid)
            .HasDefaultValueSql("gen_random_uuid()");

        modelBuilder.Entity<Paciente>()
            .Property(x => x.Uuid)
            .HasDefaultValueSql("gen_random_uuid()");

        modelBuilder.Entity<Appointment>()
            .HasIndex(x => x.Uuid)
            .IsUnique();

        modelBuilder.Entity<Paciente>()
            .HasIndex(x => x.Uuid)
            .IsUnique();

        modelBuilder.Entity<Appointment>()
            .HasOne(x => x.Paciente)
            .WithMany(x => x.Appointments)
            .HasForeignKey(x => x.PacienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}