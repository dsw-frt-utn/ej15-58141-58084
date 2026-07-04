using Dsw2026Ej15.Domain.Entities;
using Dsw2026Ej15.Domain.Interface;
using Microsoft.EntityFrameworkCore;
namespace Dsw2026Ej15.Data;

public class PersistenceEf : IPersistencia
{
    private readonly AppDbContext _context;

    public PersistenceEf(AppDbContext context)
    {
        _context = context;
    }

    public Speciality? GetSpecialityById(Guid id)
    {
        return _context.Specialities.FirstOrDefault(s => s.Id == id);
    }

    public void SaveDoctor(Doctor doctor)
    {
        _context.Doctors.Add(doctor);
        _context.SaveChanges();
    }

    public List<Doctor> GetActiveDoctors()
    {
        return _context.Doctors
            .Where(d => d.IsActive)
            .ToList();
    }

    public Doctor? GetDoctorById(Guid id)
    {
        return _context.Doctors
            .FirstOrDefault(d => d.Id == id);
    }
}