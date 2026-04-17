using SharedDTO.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAbstraction
{
    public interface IPatientService
    {
        Task<PatientDTO?> GetPatientByIdAsync(int id);

    }
}
