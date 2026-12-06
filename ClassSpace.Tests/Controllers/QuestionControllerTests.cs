using BLL.Services;
using ClassSpace.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClassSpace.Tests.Controllers
{
    public class QuestionControllerTests
    {
        private readonly Mock<IQuestionService> serviceMock = new();
        private readonly QuestionController controller;

        public QuestionControllerTests()
        {
            controller = new QuestionController(serviceMock.Object);
        }

        [Fact]
        public async Task DeleteQuestion_ReturnsNotFound_WhenQuestionDoesNotExist()
        {
            serviceMock.Setup(s => s.DeleteQuestionAsync(99)).ReturnsAsync(false);

            var result = await controller.DeleteQuestion(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteQuestion_ReturnsOk_WhenQuestionWasDeleted()
        {
            serviceMock.Setup(s => s.DeleteQuestionAsync(1)).ReturnsAsync(true);

            var result = await controller.DeleteQuestion(1);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task GetQuestion_ReturnsNotFound_WhenQuestionDoesNotExist()
        {
            serviceMock.Setup(s => s.GetQuestionAsync(99)).ReturnsAsync((QuestionDto?)null);

            var result = await controller.GetQuestion(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetQuestion_ReturnsQuestion_WhenQuestionExists()
        {
            serviceMock.Setup(s => s.GetQuestionAsync(1)).ReturnsAsync(new QuestionDto { QuestionId = 1, Title = "מה זה מיון מהיר?" });

            var result = await controller.GetQuestion(1);

            Assert.NotNull(result.Value);
            Assert.Equal("מה זה מיון מהיר?", result.Value.Title);
        }

        [Fact]
        public async Task GetQuestions_ReturnsAllQuestionsFromService()
        {
            serviceMock.Setup(s => s.GetQuestionsAsync()).ReturnsAsync(new List<QuestionDto> { new QuestionDto { QuestionId = 1 }, new QuestionDto { QuestionId = 2 } });

            var result = await controller.GetQuestions();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetQuestionsByUnit_PassesUnitIdToService()
        {
            serviceMock.Setup(s => s.GetQuestionsByUnitAsync(5)).ReturnsAsync(new List<QuestionDto> { new QuestionDto { QuestionId = 1 } });

            var result = await controller.GetQuestionsByUnit(5);

            Assert.Single(result);
            serviceMock.Verify(s => s.GetQuestionsByUnitAsync(5), Times.Once);
        }

        [Fact]
        public async Task GetQuestionsByTeacherSubject_PassesTeacherSubjectIdToService()
        {
            serviceMock.Setup(s => s.GetQuestionsByTeacherSubjectAsync(3)).ReturnsAsync(new List<QuestionDto> { new QuestionDto { QuestionId = 1 } });

            var result = await controller.GetQuestionsByTeacherSubject(3);

            Assert.Single(result);
            serviceMock.Verify(s => s.GetQuestionsByTeacherSubjectAsync(3), Times.Once);
        }

        [Fact]
        public async Task AddQuestion_ReturnsQuestionFromService()
        {
            var dto = new QuestionPostDto { Title = "שאלה חדשה", Body = "תוכן" };
            serviceMock.Setup(s => s.AddQuestionAsync(dto)).ReturnsAsync(new QuestionDto { QuestionId = 7, Title = "שאלה חדשה" });

            var result = await controller.AddQuestion(dto);

            Assert.Equal(7, result.QuestionId);
        }

        [Fact]
        public async Task UpdateQuestion_ReturnsNotFound_WhenQuestionDoesNotExist()
        {
            var dto = new QuestionUpdateDto { Title = "כותרת", Body = "תוכן" };
            serviceMock.Setup(s => s.UpdateQuestionAsync(99, dto)).ReturnsAsync(false);

            var result = await controller.UpdateQuestion(99, dto);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task UpdateQuestion_ReturnsNoContent_WhenQuestionWasUpdated()
        {
            var dto = new QuestionUpdateDto { Title = "כותרת", Body = "תוכן", AnswerText = "תשובה" };
            serviceMock.Setup(s => s.UpdateQuestionAsync(1, dto)).ReturnsAsync(true);

            var result = await controller.UpdateQuestion(1, dto);

            Assert.IsType<NoContentResult>(result);
        }
    }
}