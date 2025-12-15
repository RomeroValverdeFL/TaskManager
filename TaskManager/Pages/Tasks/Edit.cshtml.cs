using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManager.Application.DTOs;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Web.Pages.Tasks
{
    public class EditModel : PageModel
    {
        private readonly ITaskService _service;

        public EditModel(ITaskService service)
        {
            _service = service;
        }

        [BindProperty]
        public TaskDto Task { get; set; } = default!;

        public IActionResult OnGet(Guid id)
        {
            var task = _service.GetById(id);
            if (task == null)
                return NotFound();

            Task = task;
            return Page();
        }

        public IActionResult OnPost()
        {
            if (Task.DueDate < DateTime.Today)
            {
                ModelState.AddModelError("Task.DueDate", "La fecha no puede ser menor a hoy");
            }

            if (!ModelState.IsValid)
                return Page();

            _service.Update(Task);
            return RedirectToPage("./Index");
        }
    }
}
