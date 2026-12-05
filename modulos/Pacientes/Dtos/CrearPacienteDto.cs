namespace MiPrimeraApi.modulos.Pacientes.Dtos;

public class CrearPacienteDto {
  public string NombreCompleto { get; set; } = string.Empty;
  public string Cedula { get; set; } = string.Empty;
  public string Telefono { get; set; } = string.Empty;
  public string Correo { get; set; } = string.Empty;
  public DateOnly FechaNacimiento { get; set; }
}