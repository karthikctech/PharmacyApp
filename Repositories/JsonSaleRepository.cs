using System.Text.Json;
using PharmacyApi.Models;

namespace PharmacyApi.Repositories
{
    public class JsonSaleRepository : ISaleRepository
    {
        private readonly string _filePath;
        private readonly SemaphoreSlim _lock = new(1, 1);
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public JsonSaleRepository(IWebHostEnvironment env)
        {
            var dataFolder = Path.Combine(env.ContentRootPath, "Data");
            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            _filePath = Path.Combine(dataFolder, "sales.json");

            if (!File.Exists(_filePath))
                File.WriteAllText(_filePath, "[]");
        }

        public async Task<List<Sale>> GetAllAsync()
        {
            await _lock.WaitAsync();
            try
            {
                return await ReadFileAsync();
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<Sale> AddAsync(Sale sale)
        {
            await _lock.WaitAsync();
            try
            {
                var sales = await ReadFileAsync();
                sale.Id = sales.Count == 0 ? 1 : sales.Max(s => s.Id) + 1;
                sales.Add(sale);
                await WriteFileAsync(sales);
                return sale;
            }
            finally
            {
                _lock.Release();
            }
        }

        private async Task<List<Sale>> ReadFileAsync()
        {
            using var stream = File.OpenRead(_filePath);
            var sales = await JsonSerializer.DeserializeAsync<List<Sale>>(stream, _jsonOptions);
            return sales ?? new List<Sale>();
        }

        private async Task WriteFileAsync(List<Sale> sales)
        {
            using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, sales, _jsonOptions);
        }
    }
}
