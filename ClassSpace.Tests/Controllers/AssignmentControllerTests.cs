using BLL.Services;
using ClassSpace.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClassSpace.Tests.Controllers
{
    public class AssignmentControllerTests
    {
        private readonly Mock<IAssignmentService> serviceMock = new();
        private readonly AssignmentController controller;

        public AssignmentControllerTests()
        {
            controller = new AssignmentController(serviceMock.Object);
        }

        [Fact]
        public async Task GetAssignment_ReturnsNotFound_WhenAssignmentDoesNotExist()
        {
            serviceMock.Setup(s => s.GetAssignmentAsync(99)).ReturnsAsync((AssignmentDto?)null);

            var result = await controller.GetAssignment(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetAssignment_ReturnsAssignment_WhenAssignmentExists()
        {
            serviceMock.Setup(s => s.GetAssignmentAsync(1)).ReturnsAsync(new AssignmentDto { AssignmentId = 1, Description = "תרגיל" });

            var result = await controller.GetAssignment(1);

            Assert.NotNull(result.Value);
            Assert.Equal("תרגיל", result.Value.Description);
        }

        [Fact]
        public async Task GetAssignments_ReturnsAllAssignmentsFromService()
        {
            serviceMock.Setup(s => s.GetAssignmentsAsync()).ReturnsAsync(new List<AssignmentDto> { new AssignmentDto { AssignmentId = 1 }, new AssignmentDto { AssignmentId = 2 } });

            var result = await controller.GetAssignments();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetAssignmentsByTeacherSubject_PassesTeacherSubjectIdToService()
        {
            serviceMock.Setup(s => s.GetAssignmentsByTeacherSubjectAsync(3)).ReturnsAsync(new List<AssignmentDto> { new AssignmentDto { AssignmentId = 1 } });

            var result = await controller.GetAssignmentsByTeacherSubject(3);

            Assert.Single(result);
            serviceMock.Verify(s => s.GetAssignmentsByTeacherSubjectAsync(3), Times.Once);
        }

        [Fact]
        public async Task AddAssignment_ReturnsAssignmentFromService()
        {
            var dto = new AssignmentPostDto { Description = "מטלה חדשה", DueDate = new DateTime(2026, 12, 25), TeacherSubjectID = 3 };
            serviceMock.Setup(s => s.AddAssignmentAsync(dto)).ReturnsAsync(new AssignmentDto { AssignmentId = 8, Description = "מטלה חדשה" });

            var result = await controller.AddAssignment(dto);

            Assert.Equal(8, result.AssignmentId);
        }

        [Fact]
        public async Task UpdateAssignment_ReturnsNotFound_WhenAssignmentDoesNotExist()
        {
            var dto = new AssignmentUpdateDto { DueDate = new DateTime(2026, 12, 27) };
            serviceMock.Setup(s => s.UpdateAssignmentAsync(99, dto)).ReturnsAsync(false);

            var result = await controller.UpdateAssignment(99, dto);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task UpdateAssignment_ReturnsNoContent_WhenAssignmentWasUpdated()
        {
            var dto = new AssignmentUpdateDto { DueDate = new DateTime(2026, 12, 27) };
            serviceMock.Setup(s => s.UpdateAssignmentAsync(1, dto)).ReturnsAsync(true);

            var result = await controller.UpdateAssignment(1, dto);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteAssignment_ReturnsNotFound_WhenAssignmentDoesNotExist()
        {
            serviceMock.Setup(s => s.DeleteAssignmentAsync(99)).ReturnsAsync(false);

            var result = await controller.DeleteAssignment(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteAssignment_ReturnsOk_WhenAssignmentWasDeleted()
        {
            serviceMock.Setup(s => s.DeleteAssignmentAsync(1)).ReturnsAsync(true);

            var result = await controller.DeleteAssignment(1);

            Assert.IsType<OkResult>(result);
        }
    }
}
