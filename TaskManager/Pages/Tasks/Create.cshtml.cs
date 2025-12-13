using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManager.Application.DTOs;
using TaskManager.Application.Services;

namespace TaskManager.Web.Pages.Tasks
{
    public class CreateModel : PageModel
    {
        private readonly ITaskService _service;

        public CreateModel(ITaskService service)
        {
            _service = service;
        }

        [BindProperty]
        public TaskDto Task { get; set; } = new();

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(new { success = false });
            }

            _service.Create(Task);

            return new JsonResult(new { success = true });
        }


    }
}
