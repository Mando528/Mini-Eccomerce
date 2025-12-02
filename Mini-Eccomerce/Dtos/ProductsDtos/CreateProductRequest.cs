using Mini_Eccomerce.Models;

namespace Mini_Eccomerce.Dtos.ProductsDtos
{
    public class CreateProductRequest
    {
        public string nameEn { get; set; } = string.Empty;

        public string nameAr { get; set; } = string.Empty;

        public string descriptionEn { get; set; } = string.Empty;

        public string descriptionAr { get; set; } = string.Empty;

        public decimal price { get; set; }

        public int quantity { get; set; }

        public Guid categoryId { get; set; }

        public Guid ImageId { get; set; }

        public List<ProductColorDto> colors { get; set; } = new List<ProductColorDto>();

        public List<Guid> sizes { get; set; } = new List<Guid>();
    }
}
