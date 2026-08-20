using System.Text.Json;
using PharmacyApi.Models;

namespace PharmacyApi.Repositories
{
    public class JsonMedicineRepository : IMedicineRepository
    {
        private readonly string _filePath;
        private readonly SemaphoreSlim _lock = new(1, 1);
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public JsonMedicineRepository(IWebHostEnvironment env)
        {
            var dataFolder = Path.Combine(env.ContentRootPath, "Data");
            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            _filePath = Path.Combine(dataFolder, "medicines.json");

            if (!File.Exists(_filePath))
                File.WriteAllText(_filePath, "[]");
        }

        public async Task<List<Medicine>> GetAllAsync()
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

        public async Task<Medicine?> GetByIdAsync(int id)
        {
            var medicines = await GetAllAsync();
            return medicines.FirstOrDefault(m => m.Id == id);
        }

        public async Task<Medicine> AddAsync(Medicine medicine)
        {
            await _lock.WaitAsync();
            try
            {
                var medicines = await ReadFileAsync();
                medicine.Id = medicines.Count == 0 ? 1 : medicines.Max(m => m.Id) + 1;
                medicines.Add(medicine);
                await WriteFileAsync(medicines);
                return medicine;
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<bool> UpdateAsync(Medicine medicine)
        {
            await _lock.WaitAsync();
            try
            {
                var medicines = await ReadFileAsync();
                var index = medicines.FindIndex(m => m.Id == medicine.Id);
                if (index == -1)
                    return false;

                medicines[index] = medicine;
                await WriteFileAsync(medicines);
                return true;
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await _lock.WaitAsync();
            try
            {
                var medicines = await ReadFileAsync();
                var removed = medicines.RemoveAll(m => m.Id == id);
                if (removed == 0)
                    return false;

                await WriteFileAsync(medicines);
                return true;
            }
            finally
            {
                _lock.Release();
            }
        }

        private async Task<List<Medicine>> ReadFileAsync()
        {
            using var stream = File.OpenRead(_filePath);
            var medicines = await JsonSerializer.DeserializeAsync<List<Medicine>>(stream, _jsonOptions);
            return medicines ?? new List<Medicine>();
        }

        private async Task WriteFileAsync(List<Medicine> medicines)
        {
            using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, medicines, _jsonOptions);
        }
    }
}
