namespace Mini_Eccomerce.Models
{
    public class ProductSize
    {

        public Guid productId { get; set; }
        public Product Product { get; set; }
        public Guid sizeId { get; set; }
        public Size Size { get; set; }

    }
}
