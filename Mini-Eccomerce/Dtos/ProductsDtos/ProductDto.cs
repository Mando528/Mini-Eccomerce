using Mini_Eccomerce.Dtos.SizesDtos;
using Mini_Eccomerce.Models;

namespace Mini_Eccomerce.Dtos.ProductsDtos
{
    public class ProductDto
    {
        public Guid id { get; set; }
        public string nameEn { get; set; } = string.Empty;

        public string nameAr { get; set; } = string.Empty;

        public string descriptionEn { get; set; } = string.Empty;

        public string descriptionAr { get; set; } = string.Empty;

        public decimal price { get; set; }

        public int quantity { get; set; }

        public Guid categoryId { get; set; }

        public Guid ImageId { get; set; }

        public ICollection<ProductColorImageDto> productColors { get; set; } = new List<ProductColorImageDto>();

        public ICollection<SizeDto> productSizes { get; set; } = new List<SizeDto>();
    }
}
