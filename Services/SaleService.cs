using PharmacyApi.DTOs;
using PharmacyApi.Models;
using PharmacyApi.Repositories;

namespace PharmacyApi.Services
{
    public class SaleService : ISaleService
    {
        private readonly ISaleRepository _saleRepository;
        private readonly IMedicineRepository _medicineRepository;

        public SaleService(ISaleRepository saleRepository, IMedicineRepository medicineRepository)
        {
            _saleRepository = saleRepository;
            _medicineRepository = medicineRepository;
        }

        public Task<List<Sale>> GetAllAsync()
        {
            return _saleRepository.GetAllAsync();
        }

        public async Task<(bool Success, string? Error, Sale? Sale)> RecordSaleAsync(SaleCreateDto dto)
        {
            var medicine = await _medicineRepository.GetByIdAsync(dto.MedicineId);
            if (medicine == null)
                return (false, "Medicine not found", null);

            if (medicine.Quantity < dto.QuantitySold)
                return (false, "Not enough stock available", null);

            medicine.Quantity -= dto.QuantitySold;
            await _medicineRepository.UpdateAsync(medicine);

            var sale = new Sale
            {
                MedicineId = dto.MedicineId,
                QuantitySold = dto.QuantitySold,
                TotalAmount = medicine.Price * dto.QuantitySold,
                SaleDate = DateTime.UtcNow
            };

            var created = await _saleRepository.AddAsync(sale);
            return (true, null, created);
        }
    }
}
