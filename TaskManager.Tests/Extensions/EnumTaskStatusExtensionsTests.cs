using TaskManager.Domain.Enums;
using TaskManager.Web.Extensions;
using Xunit;

namespace TaskManager.Tests.Extensions
{
    public class EnumTaskStatusExtensionsTests
    {
        [Theory]
        [InlineData(EnumTaskStatus.Pending, "Pendiente")]
        [InlineData(EnumTaskStatus.InProgress, "En progreso")]
        [InlineData(EnumTaskStatus.Completed, "Completada")]
        public void ToSpanish_ShouldReturnSpanishText(EnumTaskStatus status, string expected)
        {
            // Act
            var result = status.ToSpanish();

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
