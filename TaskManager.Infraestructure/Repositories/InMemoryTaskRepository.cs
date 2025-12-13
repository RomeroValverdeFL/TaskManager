using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Infraestructure.Repositories
{
    public class InMemoryTaskRepository : ITaskRepository
    {
        private static readonly List<TaskItem> _tasks = [];

        public IEnumerable<TaskItem> GetAll() => _tasks;

        public TaskItem? GetById(Guid id)
            => _tasks.FirstOrDefault(t => t.Id == id);

        public void Add(TaskItem task)
            => _tasks.Add(task);

        public void Update(TaskItem task)
        {
            var index = _tasks.FindIndex(t => t.Id == task.Id);
            if (index >= 0)
                _tasks[index] = task;
        }

        public void Delete(Guid id)
        {
            var task = GetById(id);
            if (task != null)
                _tasks.Remove(task);
        }
    }
}
