using System.ComponentModel.DataAnnotations;

namespace TaskManager.Application.Validators
{
    public class FutureOrTodayDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is null)
                return true;

            var date = (DateTime)value;
            return date.Date >= DateTime.Today;
        }
    }
}
