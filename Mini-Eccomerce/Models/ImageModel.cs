using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mini_Eccomerce.Models
{
    public class ImageModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public Guid Id { get; set; }

        public string FileName { get; set; }

        public string ContentType { get; set; }

        public byte[] ImageData {  get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ProductColors> productColors { get; set; }
        public ICollection<Product> products { get; set; }
    } 
}
