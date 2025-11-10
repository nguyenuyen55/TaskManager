using Microsoft.IdentityModel.Tokens;
using Service.AuthAPI.Core;
using Service.AuthAPI.Core.Constants;
using Service.AuthAPI.Core.Entities;
using Service.AuthAPI.Core.Helper;
using Service.AuthAPI.DTO;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Service.AuthAPI.Services
{
    public interface IAuthenticationService
    {
        Task<string> Login(LoginDTO model);
    }
    public class AuthenticationService : IAuthenticationService
    {
        private readonly AppSettings _appSettings;
        private readonly IUserService _userService;
        private readonly IdentityContext _identityContext;
        public AuthenticationService(AppSettings appSettings, IUserService userService, IdentityContext identityContext)
        {
            _appSettings = appSettings;
            _userService = userService;
            _identityContext = identityContext;
        }
        public async Task<string> Login(LoginDTO model)
        {
            User user = null;
            if (model.IsSignUp)
            {
                user = await _userService.SignUp(model);
            }
            else
            {
                user= await _userService.GetByEmail(model.Email);
            }
            if(user == null)
            {
                throw new ApplicationException(MessageConstant.NOT_FOUND);
            }
            var saltBytes=Convert.FromBase64String(user.PasswordSalt);
            var password= _userService.CombineSaltAndPassword(saltBytes, model.Password);
            if(!CryptoHelper.VerifyHashedPassword(user.Password, Encoding.Unicode.GetString(password)))
            {
                throw new ApplicationException(UserMessage.LOGIN_FAILED);
            }
            if (user != null) {
                var authenToken = GenerateJwtToke(user);
                return authenToken; 
            }
            return String.Empty;
            
        }
        private string GenerateJwtToke(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_appSettings.JwtSecurityKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var jwtTokenHandler= new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new[]
                {
                    new System.Security.Claims.Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new System.Security.Claims.Claim("UserId", user.Id.ToString()),
                    new System.Security.Claims.Claim("Username", user.UserName.ToString()),
                    new System.Security.Claims.Claim("Email", user.Email.ToString()),
                    new System.Security.Claims.Claim("FullName", user.FullName??String.Empty),
                    new System.Security.Claims.Claim("Roles", user.Role.ToString())
                }),
                TokenType="at*jwt",
                Expires = DateTime.UtcNow.AddHours(72),
                SigningCredentials = credentials
            };
            var token = jwtTokenHandler.CreateJwtSecurityToken(tokenDescriptor);
            return jwtTokenHandler.WriteToken(token);
        }
    }
}
