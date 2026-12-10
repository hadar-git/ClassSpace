using BLL.Services;
using ClassSpace.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClassSpace.Tests.Controllers
{
    public class TeacherSubjectControllerTests
    {
        private readonly Mock<ITeacherSubjectService> serviceMock = new();
        private readonly TeacherSubjectController controller;

        public TeacherSubjectControllerTests()
        {
            controller = new TeacherSubjectController(serviceMock.Object);
        }

        [Fact]
        public async Task Get_ReturnsOkWithTeacherSubjects()
        {
            serviceMock.Setup(s => s.GetTeacherSubjectsAsync()).ReturnsAsync(new List<TeacherSubjectDto>
            {
                new TeacherSubjectDto { TeacherSubjectId = 1, TeacherID = 1, SubjectID = 2, LessonID = 3 }
            });

            var actionResult = await controller.Get();

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var list = Assert.IsType<List<TeacherSubjectDto>>(okResult.Value);
            Assert.Single(list);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenDoesNotExist()
        {
            serviceMock.Setup(s => s.GetTeacherSubjectAsync(99)).ReturnsAsync((TeacherSubjectDto?)null);

            var actionResult = await controller.Get(99);

            Assert.IsType<NotFoundResult>(actionResult.Result);
        }

        [Fact]
        public async Task GetById_ReturnsOkWithTeacherSubject_WhenExists()
        {
            serviceMock.Setup(s => s.GetTeacherSubjectAsync(1))
                .ReturnsAsync(new TeacherSubjectDto { TeacherSubjectId = 1, TeacherID = 1, SubjectID = 2, LessonID = 3 });

            var actionResult = await controller.Get(1);

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var dto = Assert.IsType<TeacherSubjectDto>(okResult.Value);
            Assert.Equal(1, dto.TeacherID);
            Assert.Equal(2, dto.SubjectID);
        }

        [Fact]
        public async Task Post_ReturnsCreatedAtAction_WithCreatedTeacherSubject()
        {
            var postDto = new TeacherSubjectPostDto { TeacherID = 2, SubjectID = 3, LessonID = 4 };
            serviceMock.Setup(s => s.AddTeacherSubjectAsync(postDto))
                .ReturnsAsync(new TeacherSubjectDto { TeacherSubjectId = 5, TeacherID = 2, SubjectID = 3, LessonID = 4 });

            var actionResult = await controller.Post(postDto);

            var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var dto = Assert.IsType<TeacherSubjectDto>(createdResult.Value);
            Assert.Equal(5, dto.TeacherSubjectId);
            Assert.Equal(2, dto.TeacherID);
        }

        [Fact]
        public async Task Put_ReturnsNotFound_WhenUpdateFails()
        {
            serviceMock.Setup(s => s.UpdateTeacherSubjectAsync(99, It.IsAny<TeacherSubjectUpdateDto>())).ReturnsAsync(false);

            var result = await controller.Put(99, new TeacherSubjectUpdateDto { TeacherID = 1, SubjectID = 1, LessonID = 1 });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Put_ReturnsNoContent_WhenUpdateSucceeds()
        {
            serviceMock.Setup(s => s.UpdateTeacherSubjectAsync(1, It.IsAny<TeacherSubjectUpdateDto>())).ReturnsAsync(true);

            var result = await controller.Put(1, new TeacherSubjectUpdateDto { TeacherID = 2, SubjectID = 3, LessonID = 4 });

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenDeleteFails()
        {
            serviceMock.Setup(s => s.DeleteTeacherSubjectAsync(99)).ReturnsAsync(false);

            var result = await controller.Delete(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenDeleteSucceeds()
        {
            serviceMock.Setup(s => s.DeleteTeacherSubjectAsync(1)).ReturnsAsync(true);

            var result = await controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }
    }
}