using TaskManager.Domain.Enums;

namespace TaskManager.Web.Extensions
{
    public static class EnumTaskStatusExtensions
    {
        public static string ToSpanish(this EnumTaskStatus status)
        {
            return status switch
            {
                EnumTaskStatus.Pending => "Pendiente",
                EnumTaskStatus.InProgress => "En progreso",
                EnumTaskStatus.Completed => "Completada",
                _ => status.ToString()
            };
        }
    }
}
