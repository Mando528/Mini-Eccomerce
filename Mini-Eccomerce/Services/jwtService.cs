using Microsoft.IdentityModel.Tokens;
using Mini_Eccomerce.Data;
using Mini_Eccomerce.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Mini_Eccomerce.Services
{
    public class jwtService
    {

        public readonly EccomerceDbContext _context;
        public readonly IConfiguration _configuration;
        public readonly IHttpContextAccessor _httpContextAccessor;


        public jwtService(EccomerceDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }   


        public string CreateToken (UserModel user)
        {

            var claims = new List<Claim>
            {
                new Claim("userId" ,user.userId.ToString()),
            };


            var key  = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuration.GetValue<string>("Jwt:Token")));


            var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescript = new JwtSecurityToken(
             
                claims: claims,
                issuer:_configuration.GetValue<string>("Jwt:Issuer"),
                audience:_configuration.GetValue<string>("Jwt:Audience"),
                signingCredentials : cred,
                expires: DateTime.Now.AddMinutes(10)

                );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenDescript);


            return token;
        }



        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[30];
            var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }


        public async Task<string> CreateAndSaveRefreshToken(UserModel user)
        {

            var refreshToken = GenerateRefreshToken();
            user.refreshToken = refreshToken;
            user.refreshTokenExpiryTime = DateTime.Now.AddDays(7);
            await _context.SaveChangesAsync();
            return refreshToken;

        }

        public Guid GetUserIdFromToken()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue("userId");

            if(Guid.TryParse(userIdClaim, out var userId))
            {
                return userId;
            }

            return Guid.Empty;
        }

    }
}
