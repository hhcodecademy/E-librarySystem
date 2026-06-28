using E_librarySystem.BLL.DTOs;
using E_librarySystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace E_librarySystem.UI.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public IActionResult LogIn() { 
        
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> LogIn(LogInDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var result = await _accountService.LogInAsync(dto);

            if (result)
            {
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "İstifadəçi adı və ya şifrə yanlışdır.");

            return View(dto);
        }

        public async Task<IActionResult> User()
        {
            var userModels=await _accountService.GetUsersAsync();
            return View(userModels);
        }
        public async Task<IActionResult> ExternalUser()
        {
            var userModels = await _accountService.GetExternalUsersAsync();
            return View(userModels);
        }

        public async Task<IActionResult> AssignRole(string id) {

            var model = new UserRoleDto();
            model.Id = id;
            model.Roles=(await _accountService.GetRolesAsync()).Select(x=>x.Name).ToList();
            model.SelectedRoles = await _accountService.GetRolesByUserIdAsync(id);

        return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> AssignRole(UserRoleDto model)
        {
            await _accountService.UpdateUserRolesAsync(model.Id, model.SelectedRoles.ToList());

            return RedirectToAction(nameof(User));
        }
    }
}
