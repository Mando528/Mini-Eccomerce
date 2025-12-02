namespace Mini_Eccomerce.Dtos.AuthDtos
{
    public class ConfirmRegisterRequest
    {

        public Guid requestId { get; set; }

        public string otp { get; set; } = string.Empty;
    }
}
