namespace Mini_Eccomerce.Dtos.AuthDtos
{
    public class UserDto
    {
        public Guid userId { get; set; }

        public string userName { get; set; } = string.Empty;

        public string email { get; set; } = string.Empty;

        public string phoneNumber { get; set; } = string.Empty;
    }
}
