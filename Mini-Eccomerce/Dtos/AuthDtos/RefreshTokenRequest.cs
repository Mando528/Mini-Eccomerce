namespace Mini_Eccomerce.Dtos.AuthDtos
{
    public class RefreshTokenRequest
    {

        public Guid userId { get; set; }

        public string refreshToken { get; set; } = string.Empty;

    }
}
