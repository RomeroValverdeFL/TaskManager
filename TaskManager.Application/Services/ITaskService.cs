using TaskManager.Application.DTOs;

namespace TaskManager.Application.Services
{
    public interface ITaskService
    {
        IEnumerable<TaskDto> GetTasks();
        TaskDto? GetById(Guid id);
        void Create(TaskDto dto);
        void Update(TaskDto dto);
        void Delete(Guid id);
    }
}
