using MediConnect.Application.DTOs.Doctor;
using MediConnect.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediConnect.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllDoctors()
        {
            var doctors = await _doctorService.GetAllDoctorsAsync();
            return Ok(doctors);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetDoctor(int id)
        {
            try
            {
                var doctor = await _doctorService.GetDoctorByIdAsync(id);
                return Ok(doctor);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("specialization/{specialization}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBySpecialization(string specialization)
        {
            var doctors = await _doctorService
                .GetDoctorsBySpecializationAsync(specialization);
            return Ok(doctors);
        }

        [HttpPut("{userId}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> UpdateDoctor(int userId,
            [FromBody] UpdateDoctorDto updateDto)
        {
            try
            {
                var doctor = await _doctorService.UpdateDoctorAsync(userId, updateDto);
                return Ok(doctor);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}