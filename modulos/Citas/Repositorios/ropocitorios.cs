using Microsoft.EntityFrameworkCore;
using MiPrimeraApi.Datos;
using MiPrimeraApi.modulos.Citas.Entidades;

namespace MiPrimeraApi.modulos.Citas.Repositorios;

public class AppointmentRepository(AppDbContext dbContext) {
  public readonly AppDbContext _dbContext = dbContext;

  public List<Appointment> FindAll() {
    return _dbContext.Appointments
      .Include(a => a.AppointmentPacientes)
      .ThenInclude(ap => ap.Paciente)
      .ToList();
  }

  public Appointment? FindOne(Guid uuid) {
    return _dbContext.Appointments
      .Include(a => a.AppointmentPacientes)
      .ThenInclude(ap => ap.Paciente)
      .FirstOrDefault((a) => a.Uuid == uuid);
  }

  public Appointment Create(Appointment appointment) {
    _dbContext.Add(appointment);
    _dbContext.SaveChanges();

    return appointment;
  }

  // La cita ya viene rastreada por el contexto; solo se guardan los cambios
  public Appointment Update(Appointment appointment) {

    _dbContext.SaveChanges();

    return appointment;
  }

  public void Delete(Appointment appointment) {
    _dbContext.Appointments.Remove(appointment);
    _dbContext.SaveChanges();
  }
}