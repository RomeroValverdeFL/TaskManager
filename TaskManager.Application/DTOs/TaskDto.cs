using System;
using System.ComponentModel.DataAnnotations;
using TaskManager.Application.Validators;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs
{
    public class TaskDto
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [FutureOrTodayDate(ErrorMessage = "La fecha de vencimiento no puede ser menor a la fecha actual.")]
        public DateTime? DueDate { get; set; }

        [Required]
        public string AssignedUser { get; set; } = string.Empty;

        public EnumTaskStatus Status { get; set; } = EnumTaskStatus.Pending;
    }
}
