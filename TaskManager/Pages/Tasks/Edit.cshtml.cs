using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Web.Pages.Tasks
{
    public class EditModel : PageModel
    {
        private readonly ITaskRepository _taskRepository;

        public EditModel(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        [BindProperty]
        public TaskItem Task { get; set; } = default!;

        public IActionResult OnGet(Guid id)
        {
            var task = _taskRepository.GetById(id);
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

            _taskRepository.Update(Task);
            return RedirectToPage("./Index");
        }
    }
}
