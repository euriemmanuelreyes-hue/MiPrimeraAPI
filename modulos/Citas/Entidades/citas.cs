namespace MiPrimeraApi.modulos.Citas.Entidades;

using MiPrimeraApi.modulos.Pacientes.Entidades;

public class Appointment
{
    public Guid Uuid { get; set; }
    public int Id { get; set; }

    public int PacienteId { get; set; }
    public Paciente Paciente { get; set; } = null!;

    public required string DoctorName { get; set; }
    public DateTime StartsAt { get; set; }
    public required string Reason { get; set; }
}