using System.Collections;

namespace Mini_Eccomerce.Dtos.ColorsDtos
{
    public class GetAllColorsResponse
    {
        public ICollection<ColorDto> colors { get; set; }
    }
}
