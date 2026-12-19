using BLL.Services;
using ClassSpace.Controllers;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClassSpace.Tests.Controllers
{
    public class MaterialControllerTests
    {
        private readonly Mock<IMaterialService> serviceMock = new();
        private readonly MaterialController controller;

        public MaterialControllerTests()
        {
            controller = new MaterialController(serviceMock.Object);
        }

        [Fact]
        public async Task GetMaterial_ReturnsNotFound_WhenMaterialDoesNotExist()
        {
            serviceMock.Setup(s => s.GetMaterialAsync(99)).ReturnsAsync((MaterialDto?)null);

            var result = await controller.GetMaterial(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetMaterial_ReturnsMaterial_WhenMaterialExists()
        {
            serviceMock.Setup(s => s.GetMaterialAsync(1)).ReturnsAsync(new MaterialDto { MaterialId = 1, Title = "סיכום" });

            var result = await controller.GetMaterial(1);

            Assert.NotNull(result.Value);
            Assert.Equal("סיכום", result.Value.Title);
        }

        [Fact]
        public async Task GetMaterials_ReturnsAllMaterialsFromService()
        {
            serviceMock.Setup(s => s.GetMaterialsAsync()).ReturnsAsync(new List<MaterialDto> { new MaterialDto { MaterialId = 1 }, new MaterialDto { MaterialId = 2 } });

            var result = await controller.GetMaterials();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetMaterialsByUnit_PassesUnitIdToService()
        {
            serviceMock.Setup(s => s.GetMaterialsByUnitAsync(5)).ReturnsAsync(new List<MaterialDto> { new MaterialDto { MaterialId = 1 } });

            var result = await controller.GetMaterialsByUnit(5);

            Assert.Single(result);
            serviceMock.Verify(s => s.GetMaterialsByUnitAsync(5), Times.Once);
        }

        [Fact]
        public async Task GetMaterialsByAssignment_PassesAssignmentIdToService()
        {
            serviceMock.Setup(s => s.GetMaterialsByAssignmentAsync(4)).ReturnsAsync(new List<MaterialDto> { new MaterialDto { MaterialId = 1 } });

            var result = await controller.GetMaterialsByAssignment(4);

            Assert.Single(result);
            serviceMock.Verify(s => s.GetMaterialsByAssignmentAsync(4), Times.Once);
        }

        [Fact]
        public async Task GetMaterialsByQuestion_PassesQuestionIdToService()
        {
            serviceMock.Setup(s => s.GetMaterialsByQuestionAsync(7)).ReturnsAsync(new List<MaterialDto> { new MaterialDto { MaterialId = 1 } });

            var result = await controller.GetMaterialsByQuestion(7);

            Assert.Single(result);
            serviceMock.Verify(s => s.GetMaterialsByQuestionAsync(7), Times.Once);
        }

        [Fact]
        public async Task AddMaterial_ReturnsOkWithMaterial_WhenFileIsValid()
        {
            var dto = new MaterialPostDto { Title = "קובץ חדש", File = new Mock<IFormFile>().Object, UploadedByID = 1, UnitID = 1 };
            serviceMock.Setup(s => s.AddMaterialAsync(dto)).ReturnsAsync(new MaterialDto { MaterialId = 9, Title = "קובץ חדש", FilePath = "abc.pdf" });

            var result = await controller.AddMaterial(dto);

            var ok = Assert.IsType<OkObjectResult>(result);
            var material = Assert.IsType<MaterialDto>(ok.Value);
            Assert.Equal(9, material.MaterialId);
            Assert.Equal("abc.pdf", material.FilePath);
        }

        [Fact]
        public async Task AddMaterial_ReturnsBadRequest_WhenFileIsInvalid()
        {
            var dto = new MaterialPostDto { Title = "קובץ חדש", File = new Mock<IFormFile>().Object, UploadedByID = 1, UnitID = 1 };
            serviceMock.Setup(s => s.AddMaterialAsync(dto)).ThrowsAsync(new ArgumentException("הקובץ גדול מדי"));

            var result = await controller.AddMaterial(dto);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("הקובץ גדול מדי", badRequest.Value);
        }

        [Fact]
        public async Task UpdateMaterial_ReturnsNotFound_WhenMaterialDoesNotExist()
        {
            var dto = new MaterialUpdateDto { Title = "שם", FilePath = "files/a.pdf" };
            serviceMock.Setup(s => s.UpdateMaterialAsync(99, dto)).ReturnsAsync(false);

            var result = await controller.UpdateMaterial(99, dto);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task UpdateMaterial_ReturnsNoContent_WhenMaterialWasUpdated()
        {
            var dto = new MaterialUpdateDto { Title = "שם", FilePath = "files/a.pdf" };
            serviceMock.Setup(s => s.UpdateMaterialAsync(1, dto)).ReturnsAsync(true);

            var result = await controller.UpdateMaterial(1, dto);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteMaterial_ReturnsNotFound_WhenMaterialDoesNotExist()
        {
            serviceMock.Setup(s => s.DeleteMaterialAsync(99)).ReturnsAsync(false);

            var result = await controller.DeleteMaterial(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteMaterial_ReturnsOk_WhenMaterialWasDeleted()
        {
            serviceMock.Setup(s => s.DeleteMaterialAsync(1)).ReturnsAsync(true);

            var result = await controller.DeleteMaterial(1);

            Assert.IsType<OkResult>(result);
        }
    }
}
