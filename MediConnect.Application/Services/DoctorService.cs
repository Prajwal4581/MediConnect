using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediConnect.Application.DTOs.Doctor;
using MediConnect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MediConnect.Application.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly AppDbContext _context;

        public DoctorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DoctorDto> GetDoctorByIdAsync(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null)
                throw new Exception("Doctor not found.");

            return MapToDto(doctor);
        }

        public async Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync()
        {
            var doctors = await _context.Doctors
                .Include(d => d.User)
                .ToListAsync();

            return doctors.Select(MapToDto);
        }

        public async Task<IEnumerable<DoctorDto>> GetDoctorsBySpecializationAsync(string specialization)
        {
            var doctors = await _context.Doctors
                .Include(d => d.User)
                .Where(d => d.Specialization.ToLower() == specialization.ToLower())
                .ToListAsync();

            return doctors.Select(MapToDto);
        }

        public async Task<DoctorDto> UpdateDoctorAsync(int userId, UpdateDoctorDto updateDto)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (doctor == null)
                throw new Exception("Doctor not found.");

            doctor.Specialization = updateDto.Specialization;
            doctor.Qualification = updateDto.Qualification;
            doctor.ExperienceYears = updateDto.ExperienceYears;
            doctor.ConsultationFee = updateDto.ConsultationFee;

            await _context.SaveChangesAsync();

            return MapToDto(doctor);
        }

        private static DoctorDto MapToDto(MediConnect.Core.Entities.Doctor doctor)
        {
            return new DoctorDto
            {
                Id = doctor.Id,
                FullName = doctor.User!.FullName,
                Email = doctor.User.Email,
                Specialization = doctor.Specialization,
                Qualification = doctor.Qualification,
                ExperienceYears = doctor.ExperienceYears,
                ConsultationFee = doctor.ConsultationFee
            };
        }
    }
}