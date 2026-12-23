using Domain_Services.Features.UserFeature;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MVC_Testing.Controllers
{
    public class LoginController : Controller
    {
        private readonly UserServices _userServices;

        public LoginController(UserServices userServices)
        {
            _userServices = userServices;
        }

       
        public IActionResult Index()
        {
            return View();
        }
       
        [HttpPost]
        public async Task<IActionResult> Login(LoginRequestModel request)
        {
            var result = await _userServices.login(request);
            if (result.IsSuccess)
            {

                var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, request.Username),
                new Claim(ClaimTypes.Role, request.Username),
                new Claim("LastLogin", DateTime.UtcNow.ToString())
            };

                var claimsIdentity = new ClaimsIdentity(
                    claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true, // "Remember me" option
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);
                // Redirect to the home page or any other page after successful login
                return RedirectToAction("Index", "Home");
            }
            else
            { 
                return View("Index");
            }
        }
    }
}
