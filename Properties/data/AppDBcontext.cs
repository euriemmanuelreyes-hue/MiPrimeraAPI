
namespace MiPrimeraApi.Datos;

using MiPrimeraApi.modulos.Citas.Entidades;
using MiPrimeraApi.modulos.Pacientes.Entidades;
using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options) {
  public DbSet<Appointment> Appointments => Set<Appointment>();
  public DbSet<Paciente> Pacientes => Set<Paciente>();

  protected override void OnModelCreating(ModelBuilder modelBuilder) {
    base.OnModelCreating(modelBuilder);
  }
}