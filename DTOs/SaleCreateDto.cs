using System.ComponentModel.DataAnnotations;

namespace PharmacyApi.DTOs
{
    public class SaleCreateDto
    {
        [Required]
        public int MedicineId { get; set; }

        [Range(1, int.MaxValue)]
        public int QuantitySold { get; set; }
    }
}
