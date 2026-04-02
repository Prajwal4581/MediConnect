using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediConnect.Application.DTOs.Patient;

namespace MediConnect.Application.Services
{
    public interface IPatientService
    {
        Task<PatientDto> GetPatientByIdAsync(int id);
        Task<PatientDto> UpdatePatientAsync(int userId, UpdatePatientDto updateDto);
        Task<IEnumerable<PatientDto>> GetAllPatientsAsync();
    }
}
