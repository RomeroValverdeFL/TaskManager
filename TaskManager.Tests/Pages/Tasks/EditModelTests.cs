using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;
using TaskManager.Web.Pages.Tasks;
using Xunit;
using Moq;
using System;

namespace TaskManager.Tests.Pages.Tasks
{
    public class EditModelTests
    {
        private readonly Mock<ITaskRepository> _taskRepositoryMock;
        private readonly EditModel _editModel;

        public EditModelTests()
        {
            _taskRepositoryMock = new Mock<ITaskRepository>();
            _editModel = new EditModel(_taskRepositoryMock.Object);
        }

        [Fact]
        public void OnGet_WhenTaskExists_ShouldReturnPage()
        {
            // Arrange
            var taskId = Guid.NewGuid();
            var task = new TaskItem
            {
                Id = taskId,
                Title = "Test",
                Status = EnumTaskStatus.Pending
            };

            _taskRepositoryMock
                .Setup(r => r.GetById(taskId))
                .Returns(task);

            // Act
            var result = _editModel.OnGet(taskId);

            // Assert
            Assert.IsType<PageResult>(result);
            Assert.Equal(task, _editModel.Task);
        }

        [Fact]
        public void OnGet_WhenTaskDoesNotExist_ShouldReturnNotFound()
        {
            // Arrange
            var taskId = Guid.NewGuid();

            _taskRepositoryMock
                .Setup(r => r.GetById(taskId))
                .Returns((TaskItem?)null);

            // Act
            var result = _editModel.OnGet(taskId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void OnPost_WhenDueDateIsInPast_ShouldReturnPageWithModelError()
        {
            // Arrange
            _editModel.Task = new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Task",
                DueDate = DateTime.Today.AddDays(-1)
            };

            // Act
            var result = _editModel.OnPost();

            // Assert
            Assert.IsType<PageResult>(result);
            Assert.False(_editModel.ModelState.IsValid);
        }

        [Fact]
        public void OnPost_WhenModelIsValid_ShouldUpdateTaskAndRedirect()
        {
            // Arrange
            var task = new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Valid Task",
                DueDate = DateTime.Today.AddDays(1),
                Status = EnumTaskStatus.Pending
            };

            _editModel.Task = task;

            // Act
            var result = _editModel.OnPost();

            // Assert
            _taskRepositoryMock.Verify(r => r.Update(task), Times.Once);
            Assert.IsType<RedirectToPageResult>(result);
        }
    }
}