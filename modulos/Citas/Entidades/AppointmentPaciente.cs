using MiPrimeraApi.modulos.Pacientes.Entidades;

namespace MiPrimeraApi.modulos.Citas.Entidades;

// Tabla intermedia de la relación muchos a muchos
public class AppointmentPaciente {
  public int AppointmentId { get; set; }
  public int PacienteId { get; set; }
  public Appointment Appointment { get; set; } = null!;
  public Paciente Paciente { get; set; } = null!;
}