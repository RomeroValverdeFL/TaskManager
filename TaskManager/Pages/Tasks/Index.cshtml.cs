using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManager.Application.DTOs;
using TaskManager.Application.Services;
using TaskManager.Domain.Enums;

namespace TaskManager.Web.Pages.Tasks
{
    public class IndexModel : PageModel
    {
        private readonly ITaskService _service;

        public IndexModel(ITaskService service)
        {
            _service = service;
        }

        public IEnumerable<TaskDto> Tasks { get; set; } = [];

        [BindProperty(SupportsGet = true)]
        public EnumTaskStatus? StatusFilter { get; set; }

        public void OnGet()
        {
            Tasks = _service.GetTasks();

            if (StatusFilter.HasValue)
                Tasks = Tasks.Where(t => t.Status == StatusFilter.Value);
        }

        public IActionResult OnPostChangeStatus([FromBody] ChangeStatusRequest request)
        {
            var task = _service.GetById(request.TaskId);
            if (task == null)
                return NotFound();

            task.Status = request.Status;
            _service.Update(task);

            return new JsonResult(true);
        }

        public record ChangeStatusRequest(Guid TaskId, EnumTaskStatus Status);
    }
}
