using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.Cookies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace BlazorApp
{
    [Route("admin")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult> Login([FromForm] string account)
        {
            var role = account switch
            {
                "user" => "user",
                "admin" => "admin",
                _ => null
            };
            if (role == null)
            {
                return BadRequest("Enter either 'user' or 'admin'.");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Role, role)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            return LocalRedirect("/adminpage");
        }
    }
}
