namespace Mini_Eccomerce.Models
{
    public class ProductColors
    {

        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public Guid ColorId { get; set; }
        public Color Color { get; set; }

        public Guid ImageId { get; set; }
        public ImageModel Image { get; set; }
    }
}
