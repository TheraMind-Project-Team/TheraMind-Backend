using SharedDTO.DataTransferObjects;

namespace ServiceAbstraction
{
    public interface IDoctorService
    {
        Task<DoctorDTO?> GetDoctorByIdAsync(int id);
        Task<IEnumerable<DoctorSearchDTO>> GetDoctorsForSearchAsync();
    }
}