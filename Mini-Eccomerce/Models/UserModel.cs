using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mini_Eccomerce.Models
{
    public class UserModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public Guid userId { get; set; }

        public string userName { get; set; } = string.Empty;

        public string email { get; set; } = string.Empty;

        public string phoneNumber { get; set; } = string.Empty;

        [Column("passwordHash")]
        public string passwordHasher { get; set; } = string.Empty;

        public string refreshToken { get; set; } = string.Empty;

        public DateTime refreshTokenExpiryTime { get; set; } = DateTime.Now.AddDays(7);
    }
}
