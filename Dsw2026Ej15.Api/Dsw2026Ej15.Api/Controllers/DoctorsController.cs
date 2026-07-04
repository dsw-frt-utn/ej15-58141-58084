using Dsw2026Ej15.Api.Models;
using Dsw2026Ej15.Domain.Entities;
using Dsw2026Ej15.Domain.Exceptions;
using Dsw2026Ej15.Domain.Interface;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Dsw2026Ej15.Api.Controllers
{
    [ApiController]
    [Route("api/doctors")]
    public class DoctorsController : ControllerBase
    {
        private readonly IPersistencia _persistencia;

        public DoctorsController(IPersistencia persistencia)
        {
            _persistencia = persistencia;
        }
        [HttpPost]
        public async Task<IActionResult> CreateDoctor(DoctorModel.Request request)
        {
            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.LicenceNumber))
            {
                throw new ValidationException("Nombre y Matricula son requeridos");
            }

            var speciality = _persistencia.GetSpecialityById(request.SpecialityId);

            if (speciality is null)
            {
                throw new ValidationException("Especialidad no Existe");
            }

            var doctor = new Doctor(request.Name, request.LicenceNumber, speciality);

            _persistencia.SaveDoctor(doctor);

            return Created();

        }

        [HttpGet]
        public async Task<IActionResult> GetDoctors()
        {
            List<DoctorModel.Response> doctors = _persistencia
                .GetActiveDoctors()
                .Select(d => new DoctorModel.Response(
                    d.Id, 
                    d.Name, 
                    d.LicenceNumber, 
                    d.Speciality.Name)
                ).ToList();
          
            return Ok(doctors);
        }

                     
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDoctor(Guid id)
        {
            var doctor = _persistencia.GetDoctorById(id);

            if (doctor == null || !doctor.IsActive)

                throw new ValidationException("Medico inexistente o inactivo");

            return Ok(new
            {
                doctor.Name,
                doctor.LicenceNumber,
                SpecialityName = doctor.Speciality.Name
            });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctor(Guid id)
        {
            var doctor = _persistencia.GetDoctorById(id);

            if (doctor == null || !doctor.IsActive)
                throw new ValidationException("Medico inexistente o inactivo");

            doctor.IsActive = false;

            return NoContent();
        }
    }

    }
    
    
