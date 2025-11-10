using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Web.TaskManager.DTO.User;
using Web.TaskManager.Services;

namespace Web.TaskManager.Controllers
{
    public class AuthController : Controller
    {
        private IAuthAPISevice _authApiService;
        public AuthController(IAuthAPISevice authAPISevice)
        {
            _authApiService = authAPISevice;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Signup()
        {
            return View();
        }
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();

            return RedirectToAction("login");
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO model)
        {
            try
            {
                var authenTolenResponse= await _authApiService.Login(model);
                if (!authenTolenResponse.Success)
                {
                    throw new Exception(authenTolenResponse.Message);
                }
                await SignInUser(authenTolenResponse.Data);
                if (model.IsSignUp)
                {
                    TempData["Message"] = "Signup successfully";

                }
                else
                {
                    TempData["Message"] = "Login successfully";

                }

                return RedirectToAction("list","TaskItem");
            }
            catch (Exception ex)
            {
                if (model.IsSignUp)
                {
                    TempData["Message"] = ex.Message;
                    return RedirectToAction("SignUp", "auth");

                }
                else
                {
                    TempData["Message"] = ex.Message;
                    return RedirectToAction("login", "auth");


                }

            }
          
        }
        private async Task SignInUser(string jwtToken)
        {
            var handler= new JwtSecurityTokenHandler();
            var jwt= handler.ReadJwtToken(jwtToken);
            var identity= new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
            identity.AddClaim(new Claim(JwtRegisteredClaimNames.Sub, jwt.Claims.FirstOrDefault(t => t.Type == JwtRegisteredClaimNames.Sub).Value));
            identity.AddClaim(new Claim("UserId", jwt.Claims.FirstOrDefault(t => t.Type == "UserId").Value));
            identity.AddClaim(new Claim("UserName", jwt.Claims.FirstOrDefault(t => t.Type == "Username").Value));
            identity.AddClaim(new Claim("Email", jwt.Claims.FirstOrDefault(t => t.Type == "Email").Value));
            identity.AddClaim(new Claim("FullName", jwt.Claims.FirstOrDefault(t => t.Type == "FullName").Value));
            identity.AddClaim(new Claim("Roles", jwt.Claims.FirstOrDefault(t => t.Type == "Roles").Value));

            var principal= new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }
    }
}
