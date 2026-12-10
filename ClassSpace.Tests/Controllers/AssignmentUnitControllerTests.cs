using BLL.Services;
using ClassSpace.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClassSpace.Tests.Controllers
{
    public class AssignmentUnitControllerTests
    {
        private readonly Mock<IAssignmentUnitService> serviceMock = new();
        private readonly AssignmentUnitController controller;

        public AssignmentUnitControllerTests()
        {
            controller = new AssignmentUnitController(serviceMock.Object);
        }

        [Fact]
        public async Task GetAssignmentUnit_ReturnsNotFound_WhenLinkDoesNotExist()
        {
            serviceMock.Setup(s => s.GetAssignmentUnitAsync(99, 99)).ReturnsAsync((AssignmentUnitDto?)null);

            var result = await controller.GetAssignmentUnit(99, 99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetAssignmentUnit_ReturnsLink_WhenLinkExists()
        {
            serviceMock.Setup(s => s.GetAssignmentUnitAsync(1, 2)).ReturnsAsync(new AssignmentUnitDto { AssignmentID = 1, UnitID = 2, UnitUnitName = "מיונים" });

            var result = await controller.GetAssignmentUnit(1, 2);

            Assert.NotNull(result.Value);
            Assert.Equal("מיונים", result.Value.UnitUnitName);
        }

        [Fact]
        public async Task GetAssignmentUnits_ReturnsAllLinksFromService()
        {
            serviceMock.Setup(s => s.GetAssignmentUnitsAsync()).ReturnsAsync(new List<AssignmentUnitDto> { new AssignmentUnitDto { AssignmentID = 1, UnitID = 2 }, new AssignmentUnitDto { AssignmentID = 1, UnitID = 3 } });

            var result = await controller.GetAssignmentUnits();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetUnitsByAssignment_PassesAssignmentIdToService()
        {
            serviceMock.Setup(s => s.GetUnitsByAssignmentAsync(1)).ReturnsAsync(new List<AssignmentUnitDto> { new AssignmentUnitDto { AssignmentID = 1, UnitID = 2 } });

            var result = await controller.GetUnitsByAssignment(1);

            Assert.Single(result);
            serviceMock.Verify(s => s.GetUnitsByAssignmentAsync(1), Times.Once);
        }

        [Fact]
        public async Task AddAssignmentUnit_ReturnsLinkFromService()
        {
            var dto = new AssignmentUnitPostDto { AssignmentID = 1, UnitID = 2 };
            serviceMock.Setup(s => s.AddAssignmentUnitAsync(dto)).ReturnsAsync(new AssignmentUnitDto { AssignmentID = 1, UnitID = 2 });

            var result = await controller.AddAssignmentUnit(dto);

            Assert.Equal(2, result.UnitID);
        }

        [Fact]
        public async Task DeleteAssignmentUnit_ReturnsNotFound_WhenLinkDoesNotExist()
        {
            serviceMock.Setup(s => s.DeleteAssignmentUnitAsync(99, 99)).ReturnsAsync(false);

            var result = await controller.DeleteAssignmentUnit(99, 99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteAssignmentUnit_ReturnsOk_WhenLinkWasDeleted()
        {
            serviceMock.Setup(s => s.DeleteAssignmentUnitAsync(1, 2)).ReturnsAsync(true);

            var result = await controller.DeleteAssignmentUnit(1, 2);

            Assert.IsType<OkResult>(result);
        }
    }
}
