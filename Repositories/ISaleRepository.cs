using PharmacyApi.Models;

namespace PharmacyApi.Repositories
{
    public interface ISaleRepository
    {
        Task<List<Sale>> GetAllAsync();
        Task<Sale> AddAsync(Sale sale);
    }
}
