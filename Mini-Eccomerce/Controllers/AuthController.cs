using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mini_Eccomerce.Data;
using Mini_Eccomerce.Dtos.AuthDtos;
using Mini_Eccomerce.Models;
using Mini_Eccomerce.Services;

namespace Mini_Eccomerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        public readonly EccomerceDbContext _context;
        public readonly jwtService _jwtService;


        public AuthController(EccomerceDbContext context, jwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;

        }


        [HttpPost("Login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {

            var user = await _context.Users.FirstOrDefaultAsync(u => u.userName == request.userName);

            if (user == null) { 
                return BadRequest("Invalid username or password");
            }

            if (new PasswordHasher<UserModel>().VerifyHashedPassword(user, user.passwordHasher, request.password) == PasswordVerificationResult.Failed)
            {
                return BadRequest("Invalid username or password");
            }

            var token = _jwtService.CreateToken(user);
            var refreshToken = await _jwtService.CreateAndSaveRefreshToken(user);


            var response = new LoginResponse
            {
                AuthModel = new AuthModel
                {
                    token = token,
                    refreshToken = refreshToken
                },
                UserDto = new UserDto
                {
                    userId = user.userId,
                    userName = user.userName,
                    email = user.email,
                    phoneNumber = user.phoneNumber
                }
            };

            return Ok(response);
        }



        [HttpPost("Initial-Register")]
        
        public async Task<ActionResult<InitialRegisterResponse>> InitialRegister([FromBody] InitialRegisterRequest request)
        {

            if(string.IsNullOrEmpty(request.userName) || string.IsNullOrEmpty(request.email) || string.IsNullOrEmpty(request.phoneNumber) || string.IsNullOrEmpty(request.password))
            {
                return BadRequest("All fields are required");
            }

            var user = _context.Users.FirstOrDefault(u => u.userName == request.userName);

            if (user != null) { 
                return BadRequest("Username already exists");
            }

            var email = _context.Users.FirstOrDefault(u => u.email == request.email);

            if (email != null)
            {
                return BadRequest("Email already exists");
            }

            var phoneNumber = _context.Users.FirstOrDefault(u => u.phoneNumber == request.phoneNumber);

            if (phoneNumber != null)
            {
                return BadRequest("Phone number already exists");
            }


            var passwordHasher = new PasswordHasher<UserModel>().HashPassword(user,request.password);

            var pendingRequest = new PendingRegisterRequests
            {
                userName = request.userName,
                email = request.email,
                phoneNumber = request.phoneNumber,
                passwordHash = passwordHasher,
                otp = "1111",
            };

            await _context.PendingRegisterRequests.AddAsync(pendingRequest);
            await _context.SaveChangesAsync();

            var response = new InitialRegisterResponse
            {
                requestId = pendingRequest.requestId
            };

            return Ok(response);

        }


        [HttpPost("Confirm-Register")]
        public async Task<ActionResult<ConfirmRegisterResponse>> ConfirmRegister([FromBody] ConfirmRegisterRequest request)
        {
            if(request.requestId == Guid.Empty || string.IsNullOrEmpty(request.otp))
            {
                return BadRequest("Request ID and OTP are required");
            }

            var pendingRequest = await _context.PendingRegisterRequests.FirstOrDefaultAsync(p => p.requestId == request.requestId);
            if (pendingRequest == null)
            {
                return BadRequest("Invalid request ID");
            }
            if(pendingRequest.otp != request.otp)
            {
                return BadRequest("Invalid OTP");
            }
            if(pendingRequest.otpExpiryTime <= DateTime.UtcNow)
            {
                return BadRequest("OTP has expired");
            }


            var newUser = new UserModel
            {
                userName = pendingRequest.userName,
                email = pendingRequest.email,
                phoneNumber = pendingRequest.phoneNumber,
                passwordHasher = pendingRequest.passwordHash,
            };

            await _context.Users.AddAsync(newUser);
            await _context.SaveChangesAsync();

            var token = _jwtService.CreateToken(newUser);

            var refreshToken = await _jwtService.CreateAndSaveRefreshToken(newUser);

            var response = new ConfirmRegisterResponse
            {
                AuthModel = new AuthModel
                {
                    token = token,
                    refreshToken = refreshToken
                },
                UserDto = new UserDto
                {
                    userId = newUser.userId,
                    userName = newUser.userName,
                    email = newUser.email,
                    phoneNumber = newUser.phoneNumber
                }
            };

            return Ok(response);
        }


        [HttpPost("Refresh-Token")]
        public async Task<ActionResult<RefreshTokenResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
        {
                
            if(request.userId == Guid.Empty || string.IsNullOrEmpty(request.refreshToken))
            {
                return BadRequest("User ID and refresh token are required");
            }

            var userId = _jwtService.GetUserIdFromToken();

            var user  = await _context.Users.FirstOrDefaultAsync(u => u.userId == request.userId);

            if (user == null) {

                return BadRequest("User Doesn't exist");
            
            }

            if(user.refreshToken != request.refreshToken)
            {
                return BadRequest("Invalid refresh token");
            }

            if(user.refreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return BadRequest("Refresh token has expired");
            }

            var token = _jwtService.CreateToken(user);
            
            var response = new RefreshTokenResponse
            {
                Token = token,
                refreshToken = user.refreshToken
            };

            return Ok(response);
        }
        }
}
