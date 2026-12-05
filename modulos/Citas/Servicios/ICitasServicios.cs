using MiPrimeraApi.modulos.Citas.Entidades;

namespace MiPrimeraApi.modulos.Citas.Servicios;

public interface IAppointmentService {
  List<Appointment> FindAll();
  void Create(Appointment appointment);
  Appointment? FindOne(Guid uuid);
  bool Delete(Guid uuid);
  bool Patch(Guid uuid, string? patientName, string? doctorName, DateTime? startsAt, string? reason);
}