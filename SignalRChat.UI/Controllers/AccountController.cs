using Microsoft.AspNetCore.Mvc;
using SignalRChat.DTOs;
using SignalRChat.Services.Interfaces;

namespace SignalRChat.UI.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public async Task< IActionResult> Index()
        {
            var model = await _accountService.GetAllUsersAsync();
            return View(model);
        }
        public async Task<IActionResult> Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _accountService.LoginAsync(dto);

            if (result != null)
            {
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Login failed");
            return View(dto);
        }
    }
}
