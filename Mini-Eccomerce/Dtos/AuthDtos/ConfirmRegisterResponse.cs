using Mini_Eccomerce.Models;

namespace Mini_Eccomerce.Dtos.AuthDtos
{
    public class ConfirmRegisterResponse
    {

        public AuthModel AuthModel { get; set; }

        public UserDto UserDto { get; set; }


    }
}
