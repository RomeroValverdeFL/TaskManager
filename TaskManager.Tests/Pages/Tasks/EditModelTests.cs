using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;
using TaskManager.Web.Pages.Tasks;
using Xunit;
using Moq;
using System;
using TaskManager.Application.Services;
using TaskManager.Application.DTOs;

namespace TaskManager.Tests.Pages.Tasks
{
    public class EditModelTests
    {
        private readonly Mock<ITaskService> _service;
        private readonly EditModel _editModel;

        public EditModelTests()
        {
            _service = new Mock<ITaskService>();
            _editModel = new EditModel(_service.Object);
        }

        [Fact]
        public void OnGet_WhenTaskExists_ShouldReturnPage()
        {
            // Arrange
            var taskId = Guid.NewGuid();
            var task = new TaskDto
            {
                Id = taskId,
                Title = "Test",
                Status = EnumTaskStatus.Pending
            };

            _service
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

            _service
                .Setup(r => r.GetById(taskId))
                .Returns((TaskDto?)null);

            // Act
            var result = _editModel.OnGet(taskId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void OnPost_WhenDueDateIsInPast_ShouldReturnPageWithModelError()
        {
            // Arrange
            _editModel.Task = new TaskDto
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
            var task = new TaskDto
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
            _service.Verify(r => r.Update(task), Times.Once);
            Assert.IsType<RedirectToPageResult>(result);
        }
    }
}