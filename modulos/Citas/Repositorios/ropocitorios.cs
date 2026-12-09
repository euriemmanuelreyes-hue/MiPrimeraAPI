using Microsoft.EntityFrameworkCore;
using MiPrimeraApi.Datos;
using MiPrimeraApi.modulos.Citas.Entidades;

namespace MiPrimeraApi.modulos.Citas.Repositorios;

public class AppointmentRepository(AppDbContext dbContext)
{
    public readonly AppDbContext _dbContext = dbContext;

    public List<Appointment> FindAll()
    {
        return _dbContext.Appointments
            .Include(a => a.Paciente)
            .ToList();
    }

    public Appointment? FindOne(Guid uuid)
    {
        return _dbContext.Appointments
            .Include(a => a.Paciente)
            .FirstOrDefault(a => a.Uuid == uuid);
    }

    public Appointment Create(Appointment appointment)
    {
        _dbContext.Appointments.Add(appointment);
        _dbContext.SaveChanges();

        return appointment;
    }

    public Appointment Update(Appointment appointment)
    {
        _dbContext.SaveChanges();
        return appointment;
    }

    public void Delete(Appointment appointment)
    {
        _dbContext.Appointments.Remove(appointment);
        _dbContext.SaveChanges();
    }
}