using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mini_Eccomerce.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid productId { get; set; }

        public string nameEn { get; set; } = string.Empty;

        public string nameAr { get; set; } = string.Empty;

        public string descriptionEn { get; set; } = string.Empty;   

        public string descriptionAr { get; set; } = string.Empty;

        public decimal price { get; set; }

        public int quantity { get; set; }

        public Guid categoryId { get; set; }

        public Category category { get; set; }

        public ICollection<ProductColors> productColors { get; set; } = new List<ProductColors>();

        public ICollection<ProductSize> productSizes { get; set; } = new List<ProductSize>();

        public Guid ImageId { get; set; }

        public ImageModel  Image { get; set; }
    }
}
