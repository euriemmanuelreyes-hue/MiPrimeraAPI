namespace MiPrimeraApi.modulos.Pacientes.Entidades;

using MiPrimeraApi.modulos.Citas.Entidades;

public class Paciente
{
    public int Id { get; set; }
    public Guid Uuid { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;
    public string Cedula { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public DateOnly FechaNacimiento { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = [];
}