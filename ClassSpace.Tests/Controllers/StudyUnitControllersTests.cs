using BLL.Services;
using ClassSpace.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClassSpace.Tests.Controllers
{
    public class StudyUnitControllerTests
    {
        private readonly Mock<IStudyUnitService> serviceMock = new();
        private readonly StudyUnitController controller;

        public StudyUnitControllerTests()
        {
            controller = new StudyUnitController(serviceMock.Object);
        }

        [Fact]
        public async Task Get_ReturnsOkWithStudyUnits()
        {
            serviceMock.Setup(s => s.GetStudyUnitsAsync()).ReturnsAsync(new List<StudyUnitDto>
            {
                new StudyUnitDto { UnitId = 1, UnitName = "יחידה 1", OrderIndex = 1, SubjectID = 1 }
            });

            var actionResult = await controller.Get();

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var list = Assert.IsType<List<StudyUnitDto>>(okResult.Value);
            Assert.Single(list);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenDoesNotExist()
        {
            serviceMock.Setup(s => s.GetStudyUnitAsync(99)).ReturnsAsync((StudyUnitDto?)null);

            var actionResult = await controller.Get(99);

            Assert.IsType<NotFoundResult>(actionResult.Result);
        }

        [Fact]
        public async Task GetById_ReturnsOkWithStudyUnit_WhenExists()
        {
            serviceMock.Setup(s => s.GetStudyUnitAsync(1))
                .ReturnsAsync(new StudyUnitDto { UnitId = 1, UnitName = "יחידה 1", OrderIndex = 1, SubjectID = 1 });

            var actionResult = await controller.Get(1);

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var dto = Assert.IsType<StudyUnitDto>(okResult.Value);
            Assert.Equal("יחידה 1", dto.UnitName);
        }

        [Fact]
        public async Task Post_ReturnsCreatedAtAction_WithCreatedStudyUnit()
        {
            var postDto = new StudyUnitPostDto { UnitName = "יחידה 2", OrderIndex = 2, SubjectID = 1 };
            serviceMock.Setup(s => s.AddStudyUnitAsync(postDto))
                .ReturnsAsync(new StudyUnitDto { UnitId = 5, UnitName = "יחידה 2", OrderIndex = 2, SubjectID = 1 });

            var actionResult = await controller.Post(postDto);

            var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var dto = Assert.IsType<StudyUnitDto>(createdResult.Value);
            Assert.Equal(5, dto.UnitId);
            Assert.Equal("יחידה 2", dto.UnitName);
        }

        [Fact]
        public async Task Put_ReturnsNotFound_WhenUpdateFails()
        {
            serviceMock.Setup(s => s.UpdateStudyUnitAsync(99, It.IsAny<StudyUnitUpdateDto>())).ReturnsAsync(false);

            var result = await controller.Put(99, new StudyUnitUpdateDto { UnitName = "שם", OrderIndex = 1 });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Put_ReturnsNoContent_WhenUpdateSucceeds()
        {
            serviceMock.Setup(s => s.UpdateStudyUnitAsync(1, It.IsAny<StudyUnitUpdateDto>())).ReturnsAsync(true);

            var result = await controller.Put(1, new StudyUnitUpdateDto { UnitName = "שם חדש", OrderIndex = 2 });

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenDeleteFails()
        {
            serviceMock.Setup(s => s.DeleteStudyUnitAsync(99)).ReturnsAsync(false);

            var result = await controller.Delete(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenDeleteSucceeds()
        {
            serviceMock.Setup(s => s.DeleteStudyUnitAsync(1)).ReturnsAsync(true);

            var result = await controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }
    }
}