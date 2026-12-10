using BLL.Services;
using ClassSpace.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClassSpace.Tests.Controllers
{
    public class LessonControllerTests
    {
        private readonly Mock<ILessonService> serviceMock = new();
        private readonly LessonController controller;

        public LessonControllerTests()
        {
            controller = new LessonController(serviceMock.Object);
        }

        [Fact]
        public async Task Get_ReturnsOkWithLessons()
        {
            serviceMock.Setup(s => s.GetLessonsAsync()).ReturnsAsync(new List<LessonDto>
            {
                new LessonDto { LessonId = 1, LessonName = "יא1" }
            });

            var actionResult = await controller.Get();

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var list = Assert.IsType<List<LessonDto>>(okResult.Value);
            Assert.Single(list);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenLessonDoesNotExist()
        {
            serviceMock.Setup(s => s.GetLessonAsync(99)).ReturnsAsync((LessonDto?)null);

            var actionResult = await controller.Get(99);

            Assert.IsType<NotFoundResult>(actionResult.Result);
        }

        [Fact]
        public async Task GetById_ReturnsOkWithLesson_WhenLessonExists()
        {
            serviceMock.Setup(s => s.GetLessonAsync(1))
                .ReturnsAsync(new LessonDto { LessonId = 1, LessonName = "יא1" });

            var actionResult = await controller.Get(1);

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var dto = Assert.IsType<LessonDto>(okResult.Value);
            Assert.Equal("יא1", dto.LessonName);
        }

        [Fact]
        public async Task Post_ReturnsCreatedAtAction_WithCreatedLesson()
        {
            var postDto = new LessonPostDto { LessonName = "יא2" };
            serviceMock.Setup(s => s.AddLessonAsync(postDto))
                .ReturnsAsync(new LessonDto { LessonId = 5, LessonName = "יא2" });

            var actionResult = await controller.Post(postDto);

            var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var dto = Assert.IsType<LessonDto>(createdResult.Value);
            Assert.Equal(5, dto.LessonId);
            Assert.Equal("יא2", dto.LessonName);
        }

        [Fact]
        public async Task Put_ReturnsNotFound_WhenUpdateFails()
        {
            serviceMock.Setup(s => s.UpdateLessonAsync(99, It.IsAny<LessonPostDto>())).ReturnsAsync(false);

            var result = await controller.Put(99, new LessonPostDto { LessonName = "שם" });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Put_ReturnsNoContent_WhenUpdateSucceeds()
        {
            serviceMock.Setup(s => s.UpdateLessonAsync(1, It.IsAny<LessonPostDto>())).ReturnsAsync(true);

            var result = await controller.Put(1, new LessonPostDto { LessonName = "שם חדש" });

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenDeleteFails()
        {
            serviceMock.Setup(s => s.DeleteLessonAsync(99)).ReturnsAsync(false);

            var result = await controller.Delete(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenDeleteSucceeds()
        {
            serviceMock.Setup(s => s.DeleteLessonAsync(1)).ReturnsAsync(true);

            var result = await controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }
    }
}