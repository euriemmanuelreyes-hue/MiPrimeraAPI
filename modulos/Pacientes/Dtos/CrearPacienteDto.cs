using System.ComponentModel.DataAnnotations;

namespace MiPrimeraApi.modulos.Pacientes.Dtos;

public class CrearPacienteDto {
  [Required(ErrorMessage = "El nombre completo es requerido")]
  [MinLength(3, ErrorMessage = "El nombre debe tener mínimo 3 caracteres")]
  public string NombreCompleto { get; set; } = string.Empty;

  [Required(ErrorMessage = "La cédula es requerida")]
  public string Cedula { get; set; } = string.Empty;

  [Required(ErrorMessage = "El teléfono es requerido")]
  public string Telefono { get; set; } = string.Empty;

  [Required(ErrorMessage = "El correo es requerido")]
  [EmailAddress(ErrorMessage = "El correo no tiene un formato válido")]
  public string Correo { get; set; } = string.Empty;

  public DateOnly FechaNacimiento { get; set; }
}