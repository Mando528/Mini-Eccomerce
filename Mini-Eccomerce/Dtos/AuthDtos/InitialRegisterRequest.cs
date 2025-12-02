namespace Mini_Eccomerce.Dtos.AuthDtos
{
    public class InitialRegisterRequest
    {

        public string userName { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string phoneNumber { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;

    }
}
