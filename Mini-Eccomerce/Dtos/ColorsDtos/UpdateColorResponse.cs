using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mini_Eccomerce.Dtos.ColorsDtos
{
    public class UpdateColorResponse
    {

        public Guid colorId { get; set; }

        public string nameEn { get; set; }

        public string nameAr { get; set; }

        public string HexColor { get; set; }
    }
}
