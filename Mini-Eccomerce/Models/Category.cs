using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mini_Eccomerce.Models
{
    public class Category
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid categoryId { get; set; }

        public string nameEn { get; set; } = string.Empty;  

        public string nameAr { get; set; } = string.Empty;

        public ICollection<Product> products { get; set; } = new List<Product>();
    }
}
