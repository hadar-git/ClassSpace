using BLL.Services;
using ClassSpace.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClassSpace.Tests.Controllers
{
    public class SubjectControllerTests
    {
        private readonly Mock<ISubjectService> serviceMock = new();
        private readonly SubjectController controller;

        public SubjectControllerTests()
        {
            controller = new SubjectController(serviceMock.Object);
        }

        [Fact]
        public async Task Get_ReturnsOkWithSubjects()
        {
            serviceMock.Setup(s => s.GetSubjectsAsync()).ReturnsAsync(new List<SubjectDto>
            {
                new SubjectDto { SubjectId = 1, SubjectName = "מתמטיקה" }
            });

            var actionResult = await controller.Get();

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var list = Assert.IsType<List<SubjectDto>>(okResult.Value);
            Assert.Single(list);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenSubjectDoesNotExist()
        {
            serviceMock.Setup(s => s.GetSubjectAsync(99)).ReturnsAsync((SubjectDto?)null);

            var actionResult = await controller.Get(99);

            Assert.IsType<NotFoundResult>(actionResult.Result);
        }

        [Fact]
        public async Task GetById_ReturnsOkWithSubject_WhenSubjectExists()
        {
            serviceMock.Setup(s => s.GetSubjectAsync(1))
                .ReturnsAsync(new SubjectDto { SubjectId = 1, SubjectName = "כימיה" });

            var actionResult = await controller.Get(1);

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var dto = Assert.IsType<SubjectDto>(okResult.Value);
            Assert.Equal("כימיה", dto.SubjectName);
        }

        [Fact]
        public async Task Post_ReturnsCreatedAtAction_WithCreatedSubject()
        {
            var postDto = new SubjectPostDto { SubjectName = "ספרות" };
            serviceMock.Setup(s => s.AddSubjectAsync(postDto))
                .ReturnsAsync(new SubjectDto { SubjectId = 5, SubjectName = "ספרות" });

            var actionResult = await controller.Post(postDto);

            var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var dto = Assert.IsType<SubjectDto>(createdResult.Value);
            Assert.Equal(5, dto.SubjectId);
            Assert.Equal("ספרות", dto.SubjectName);
        }

        [Fact]
        public async Task Put_ReturnsNotFound_WhenUpdateFails()
        {
            serviceMock.Setup(s => s.UpdateSubjectAsync(99, It.IsAny<SubjectPostDto>())).ReturnsAsync(false);

            var result = await controller.Put(99, new SubjectPostDto { SubjectName = "שם" });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Put_ReturnsNoContent_WhenUpdateSucceeds()
        {
            serviceMock.Setup(s => s.UpdateSubjectAsync(1, It.IsAny<SubjectPostDto>())).ReturnsAsync(true);

            var result = await controller.Put(1, new SubjectPostDto { SubjectName = "שם חדש" });

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenDeleteFails()
        {
            serviceMock.Setup(s => s.DeleteSubjectAsync(99)).ReturnsAsync(false);

            var result = await controller.Delete(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenDeleteSucceeds()
        {
            serviceMock.Setup(s => s.DeleteSubjectAsync(1)).ReturnsAsync(true);

            var result = await controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }
    }
}