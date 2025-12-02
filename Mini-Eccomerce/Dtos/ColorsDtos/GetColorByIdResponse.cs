namespace Mini_Eccomerce.Dtos.ColorsDtos
{
    public class GetColorByIdResponse
    {
        public Guid colorId { get; set; }

        public string nameEn { get; set; }

        public string nameAr { get; set; }

        public string HexColor { get; set; }
    }
}
