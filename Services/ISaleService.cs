using PharmacyApi.DTOs;
using PharmacyApi.Models;

namespace PharmacyApi.Services
{
    public interface ISaleService
    {
        Task<List<Sale>> GetAllAsync();
        Task<(bool Success, string? Error, Sale? Sale)> RecordSaleAsync(SaleCreateDto dto);
    }
}
