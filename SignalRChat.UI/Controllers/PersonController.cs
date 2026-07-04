using Microsoft.AspNetCore.Mvc;
using SignalRChat.DTOs;
using SignalRChat.Services.Interfaces;

namespace SignalRChat.UI.Controllers
{
    public class PersonController : Controller
    {
        private readonly IPersonService _personService;

        public PersonController(IPersonService personService)
        {
            _personService = personService;
        }

        public async Task< IActionResult> Index()
        {
            var model = await _personService.GetAllAsync();
            return View(model);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PersonDto dto)
        {
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                await _personService.AddAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            return View(dto);
        }
        public async Task<IActionResult> Details(Guid id)
        {
            var model = await _personService.GetByIdAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _personService.GetByIdAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PersonDto dto)
        {
            ModelState.Remove("UserId");
            if (ModelState.IsValid)
            {
                await _personService.UpdateAsync(dto);

                return RedirectToAction(nameof(Index));
            }

            return View(dto);
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _personService.GetByIdAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _personService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
