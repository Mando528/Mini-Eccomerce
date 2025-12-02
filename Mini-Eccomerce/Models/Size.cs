using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mini_Eccomerce.Models
{
    public class Size
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid sizeId { get; set; }

        public string name { get; set; } = string.Empty;


        public ICollection<ProductSize> productSizes { get; set; } = new List<ProductSize>();
    }
}
