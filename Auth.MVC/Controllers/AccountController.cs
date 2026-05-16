using Auth.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Auth.MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        public AccountController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _baseUrl = configuration["ApiSettings:ApiUrl"];
        }
         
        // LOGIN PAGE
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(User user)
        {
            var loginObj = new
            {
                email = user.Email,
                password = user.Password
            };

            var json = JsonConvert.SerializeObject(loginObj);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}login", content);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();

                var obj = JsonConvert.DeserializeObject<dynamic>(result);

                Response.Cookies.Delete("JWT");

                Response.Cookies.Append("JWT", (string)obj.token, new CookieOptions
                {
                    HttpOnly = true,

                    // 🔥 CHANGE THIS
                    Secure = false,

                    SameSite = SameSiteMode.Lax,

                    Expires = DateTimeOffset.UtcNow.AddMinutes(60)
                });

                return RedirectToAction("DisplayStudent");
            }

            ViewBag.Message = "Invalid Login";

            return View();
        }
        // REGISTER PAGE
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            var jsonData = JsonConvert.SerializeObject(user);

            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                _baseUrl + "Register", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Login");
            }

            ViewBag.Message = "Registration Failed";
            return View();
        }


        public async Task<IActionResult> DisplayStudent()
        {
            // ✅ GET TOKEN FROM COOKIE
            var token = Request.Cookies["JWT"];

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login");
            }

            // ✅ DECODE TOKEN
            var handler = new JwtSecurityTokenHandler();

            var jwtToken = handler.ReadJwtToken(token);

            // ✅ GET CLAIM VALUES
            var userId = jwtToken.Claims
                .First(x => x.Type == ClaimTypes.NameIdentifier).Value;

            var userName = jwtToken.Claims
                .First(x => x.Type == ClaimTypes.Name).Value;

            var email = jwtToken.Claims
                .First(x => x.Type == ClaimTypes.Email).Value;
            var Studphno = jwtToken.Claims
     .First(x => x.Type == "Studphno").Value;

            // ✅ SEND TO VIEW
            ViewBag.UserId = userId;
            ViewBag.UserName = token;
            ViewBag.Email = email;

            // ✅ CLEAR OLD HEADER
            _httpClient.DefaultRequestHeaders.Clear();

            // ✅ ATTACH NEW TOKEN
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync($"{_baseUrl}GetUserDetails");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<List<UserDetails>>(json);

                return View(data);
            }

            return View(new List<UserDetails>());
        }
    }
}