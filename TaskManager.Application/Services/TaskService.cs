using TaskManager.Application.DTOs;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<TaskDto> GetTasks()
            => _repository.GetAll().Select(MapToDto);

        public TaskDto? GetById(Guid id)
        {
            var task = _repository.GetById(id);
            return task == null ? null : MapToDto(task);
        }

        public void Create(TaskDto dto)
        {
            var entity = MapToEntity(dto);
            _repository.Add(entity);
        }

        public void Update(TaskDto dto)
        {
            var entity = MapToEntity(dto);
            _repository.Update(entity);
        }

        public void Delete(Guid id) => _repository.Delete(id);

        private static TaskDto MapToDto(TaskItem task) => new()
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            AssignedUser = task.AssignedUser,
            Status = task.Status
        };

        private static TaskItem MapToEntity(TaskDto dto) => new()
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            AssignedUser = dto.AssignedUser,
            Status = dto.Status
        };
    }
}
