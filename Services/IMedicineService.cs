using PharmacyApi.DTOs;
using PharmacyApi.Models;

namespace PharmacyApi.Services
{
    public interface IMedicineService
    {
        Task<List<MedicineListDto>> GetAllAsync(string? search);
        Task<Medicine?> GetByIdAsync(int id);
        Task<Medicine> CreateAsync(MedicineCreateDto dto);
    }
}
