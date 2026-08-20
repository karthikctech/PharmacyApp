using PharmacyApi.DTOs;
using PharmacyApi.Models;
using PharmacyApi.Repositories;

namespace PharmacyApi.Services
{
    public class MedicineService : IMedicineService
    {
        private const int ExpiryThresholdDays = 30;
        private const int LowStockThreshold = 10;

        private readonly IMedicineRepository _repository;

        public MedicineService(IMedicineRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<MedicineListDto>> GetAllAsync(string? search)
        {
            var medicines = await _repository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                medicines = medicines
                    .Where(m => m.FullName.Contains(search, StringComparison.OrdinalIgnoreCase)
                             || m.Brand.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return medicines.Select(MapToListDto).ToList();
        }

        public Task<Medicine?> GetByIdAsync(int id)
        {
            return _repository.GetByIdAsync(id);
        }

        public async Task<Medicine> CreateAsync(MedicineCreateDto dto)
        {
            var medicine = new Medicine
            {
                FullName = dto.FullName,
                Notes = dto.Notes,
                ExpiryDate = dto.ExpiryDate,
                Quantity = dto.Quantity,
                Price = dto.Price,
                Brand = dto.Brand
            };

            return await _repository.AddAsync(medicine);
        }

        private static MedicineListDto MapToListDto(Medicine m)
        {
            return new MedicineListDto
            {
                Id = m.Id,
                FullName = m.FullName,
                ExpiryDate = m.ExpiryDate,
                Quantity = m.Quantity,
                Price = m.Price,
                Brand = m.Brand,
                IsExpiringSoon = (m.ExpiryDate.Date - DateTime.Today).TotalDays < ExpiryThresholdDays,
                IsLowStock = m.Quantity < LowStockThreshold
            };
        }
    }
}
