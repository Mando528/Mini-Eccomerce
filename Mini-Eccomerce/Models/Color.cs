using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mini_Eccomerce.Models
{
    public class Color
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid colorId { get; set; }

        public string nameEn { get; set; } = string.Empty;

        public string nameAr { get; set; } = string.Empty;

        
        public string HexColor { get; set; }

        public ICollection<ProductColors> productColors { get; set; } = new List<ProductColors>();
    }
}
