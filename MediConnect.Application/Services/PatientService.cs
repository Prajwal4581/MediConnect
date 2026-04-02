using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediConnect.Application.DTOs.Patient;
using MediConnect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MediConnect.Application.Services
{
    public class PatientService : IPatientService
    {
        private readonly AppDbContext _context;

        public PatientService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PatientDto> GetPatientByIdAsync(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
                throw new Exception("Patient not found.");

            return new PatientDto
            {
                Id = patient.Id,
                FullName = patient.User!.FullName,
                Email = patient.User.Email,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                BloodGroup = patient.BloodGroup,
                Phone = patient.Phone
            };
        }

        public async Task<PatientDto> UpdatePatientAsync(int userId, UpdatePatientDto updateDto)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (patient == null)
                throw new Exception("Patient not found.");

            patient.DateOfBirth = updateDto.DateOfBirth;
            patient.Gender = updateDto.Gender;
            patient.BloodGroup = updateDto.BloodGroup;
            patient.Phone = updateDto.Phone;

            await _context.SaveChangesAsync();

            return new PatientDto
            {
                Id = patient.Id,
                FullName = patient.User!.FullName,
                Email = patient.User.Email,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                BloodGroup = patient.BloodGroup,
                Phone = patient.Phone
            };
        }

        public async Task<IEnumerable<PatientDto>> GetAllPatientsAsync()
        {
            var patients = await _context.Patients
                .Include(p => p.User)
                .ToListAsync();

            return patients.Select(patient => new PatientDto
            {
                Id = patient.Id,
                FullName = patient.User!.FullName,
                Email = patient.User.Email,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                BloodGroup = patient.BloodGroup,
                Phone = patient.Phone
            });
        }
    }
}
