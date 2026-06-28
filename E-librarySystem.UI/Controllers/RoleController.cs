using E_librarySystem.BLL.DTOs;
using E_librarySystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace E_librarySystem.UI.Controllers
{
    public class RoleController : Controller
    {
        private readonly IAccountService _accountService;

        public RoleController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public async Task<IActionResult> Index()
        {
            var roles=await _accountService.GetRolesAsync();
            return View(roles);
        }
        public IActionResult Create() { 
            return View();
        
        }
        [HttpPost]
        public async Task<IActionResult> Create(RoleDto dto) {

            var result= await _accountService.AddRoleAsync(dto.Name);
            if (result)
            {
                return RedirectToAction("Index");

            }
            return View(dto);
        }
    }
}
