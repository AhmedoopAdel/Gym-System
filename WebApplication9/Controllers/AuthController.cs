using Microsoft.AspNetCore.Mvc;
using WebApplication9.Models;
using WebApplication9.Services;


namespace WebApplication9.Controllers
{
        public class AuthController : Controller
        {
            private readonly AuthService _authService;

            public AuthController(AuthService authService)
            {
                _authService = authService;
            }

        // صفحة التسجيل
        public IActionResult Register()
        {
            // ما فيش View للعرض
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "البيانات غير صالحة!";
                return RedirectToAction("Index", "Home");
            }

            bool success = _authService.Register(dto);
            if (!success)
            {
                TempData["Error"] = "البريد الإلكتروني مستخدم بالفعل!";
                return RedirectToAction("Index", "Home");
            }

            TempData["Message"] = "تم التسجيل بنجاح! يمكنك تسجيل الدخول الآن.";
            return RedirectToAction("Index", "Home");
        }

        // صفحة تسجيل الدخول
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

            [HttpPost]
            public IActionResult Login(LoginDto dto)
            {
            var user = _authService.Login(dto);
            if (user == null)
            {
                TempData["Error"] = "بيانات الدخول غير صحيحة!";
                return RedirectToAction("Index", "Home");
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserRole", user.Role);

            return RedirectToAction("Index", "Home");
        }

            public IActionResult Logout()
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Home");
            }
        }
    

}
