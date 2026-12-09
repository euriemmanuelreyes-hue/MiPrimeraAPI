using MiPrimeraApi.modulos.Pacientes.Dtos;

namespace MiPrimeraApi.modulos.Citas.Dtos;

public class AppointmentResponseDto
{
    public Guid Uuid { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public DateTime StartsAt { get; set; }
    public string Reason { get; set; } = string.Empty;
    public RespuestaPacienteDto Paciente { get; set; } = null!;
}