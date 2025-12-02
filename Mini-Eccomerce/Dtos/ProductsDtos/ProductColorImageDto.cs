namespace Mini_Eccomerce.Dtos.ProductsDtos
{
    public class ProductColorImageDto
    {

        public Guid colorId { get; set; }

        public string nameEn { get; set; } = string.Empty;

        public string nameAr { get; set; } = string.Empty;


        public string HexColor { get; set; }

        public Guid ImageId { get; set; }
    }
}
