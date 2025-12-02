using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mini_Eccomerce.Models
{
    public class PendingRegisterRequests
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public Guid requestId { get; set; }

        public string userName { get; set; } = string.Empty;    

        public string email { get; set; } = string.Empty;

        public string phoneNumber { get; set; } = string.Empty;

        public string passwordHash { get; set; } = string.Empty;

        public string otp { get; set; } = string.Empty;

        public DateTime otpExpiryTime { get; set;  } = DateTime.Now.AddMinutes(5);



    }
}
