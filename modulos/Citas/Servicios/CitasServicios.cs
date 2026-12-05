using MiPrimeraApi.modulos.Citas.Entidades;
using MiPrimeraApi.modulos.Citas.Repositorios;

namespace MiPrimeraApi.modulos.Citas.Servicios;

public class AppointmentService(AppointmentRepository appointmentRepository) {
  public readonly AppointmentRepository _appointmentRepository = appointmentRepository;

  public List<Appointment> FindAll() {
    return _appointmentRepository.FindAll();
  }

  public void Create(Appointment appointment) {
    _appointmentRepository.Create(appointment);
  }

  public Appointment? FindOne(Guid uuid) {
    return _appointmentRepository.FindOne(uuid);
  }

  public bool Delete(Guid uuid) {
    return _appointmentRepository.Delete(uuid);
  }

  public bool Patch(Guid uuid, string? patientName, string? doctorName, DateTime? startsAt, string? reason) {
    return _appointmentRepository.Patch(uuid, patientName, doctorName, startsAt, reason);
  }
}