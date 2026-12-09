using System.ComponentModel.DataAnnotations;

namespace MiPrimeraApi.modulos.Citas.Dtos;

public class CreateAppointmentDto
{
    [Required(ErrorMessage = "El nombre del doctor es requerido")]
    [StringLength(120)]
    public required string DoctorName { get; set; }

    [Required(ErrorMessage = "La fecha de la cita es requerida")]
    public required DateTime StartsAt { get; set; }

    [Required(ErrorMessage = "El motivo es requerido")]
    [StringLength(300)]
    public required string Reason { get; set; }

    [Required(ErrorMessage = "Debe especificar un paciente")]
    public Guid PacienteUuid { get; set; }
}