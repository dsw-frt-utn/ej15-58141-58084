using Dsw2026Ej15.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Dsw2026Ej15.Domain.Interface;

namespace Dsw2026Ej15.Data.Entities.Persistence
{
    public class PercistenceEf : IPersistencia
    {
        private readonly AppDbContext _context;

        public PercistenceEf(AppDbContext context)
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
            return _context.Doctors.Include(d => d.Speciality).ToList();
        }

        public Doctor? GetDoctorById(Guid id)
        {
            return _context.Doctors.Include(d => d.Speciality).FirstOrDefault(d => d.Id == id);

        }

        public void UpdateDoctor(Doctor doctor)
        {
            _context.Doctors.Update(doctor);
            _context.SaveChanges();
        }

    }
}
