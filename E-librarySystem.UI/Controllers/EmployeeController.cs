using E_librarySystem.BLL.DTOs;
using E_librarySystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_librarySystem.UI.Controllers
{
    [Authorize(Roles = "Employer")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        public async Task< IActionResult> Index()
        {
            var models = await _service.GetAllAsync();
            return View(models);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeDto dto)
        {
            ModelState.Remove("Id");
            if (ModelState.IsValid)
            {
                await _service.AddAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            return View(dto);
        }




    }
}
