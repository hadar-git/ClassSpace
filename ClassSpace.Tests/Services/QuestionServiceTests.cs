using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClassSpace.Tests.Services
{
    public class QuestionServiceTests
    {
        private readonly Mock<IQuestionRepository> repositoryMock = new();
        private readonly QuestionService service;

        public QuestionServiceTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            IMapper mapper = config.CreateMapper();

            service = new QuestionService(repositoryMock.Object, mapper);
        }

        [Fact]
        public async Task GetQuestionAsync_ReturnsNull_WhenQuestionDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetQuestionAsync(99)).ReturnsAsync((Question?)null);

            var res = await service.GetQuestionAsync(99);

            Assert.Null(res);

        }

        [Fact]
        public async Task GetQuestionAsync_ReturnsDtoWithFlatNames_WhenQuestionExists()
        {
            repositoryMock.Setup(r => r.GetQuestionAsync(1)).ReturnsAsync(MakeQuestion(1, "מה זה מיון מהיר?"));

            var result = await service.GetQuestionAsync(1);

            Assert.NotNull(result);
            Assert.Equal("מה זה מיון מהיר?", result.Title);
            Assert.Equal("תלמידה", result.StudentFullName);
            Assert.Equal("מיונים", result.UnitUnitName);
        }

        [Fact]
        public async Task GetQuestionsAsync_ReturnsAllQuestionsAsDtos()
        {
            repositoryMock.Setup(r => r.GetQuestionsAsync())
                .ReturnsAsync(new List<Question> { MakeQuestion(1, "שאלה ראשונה"), MakeQuestion(2, "שאלה שנייה") });

            var result = await service.GetQuestionsAsync();

            Assert.Equal(2, result.Count);
            Assert.Equal("שאלה ראשונה", result[0].Title);
            Assert.Equal("שאלה שנייה", result[1].Title);
        }

        [Fact]
        public async Task GetQuestionsAsync_ReturnsEmpty_WhenThereAreNoQuestions()
        {
            repositoryMock.Setup(r => r.GetQuestionsAsync()).ReturnsAsync(new List<Question>());

            var result = await service.GetQuestionsAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task AddQuestionAsync_SetsCreatedAtAndSavesQuestion()
        {
            var dto = new QuestionPostDto { Title = "שאלה חדשה", Body = "תוכן", StudentID = 1, TeacherSubjectID = 1, UnitID = 1 };
            repositoryMock.Setup(r => r.GetQuestionAsync(It.IsAny<int>())).ReturnsAsync(MakeQuestion(1, "שאלה חדשה"));

            var result = await service.AddQuestionAsync(dto);

            repositoryMock.Verify(r => r.AddQuestionAsync(It.Is<Question>(q => q.Title == "שאלה חדשה" && q.CreatedAt != default)), Times.Once);
            Assert.Equal("שאלה חדשה", result.Title);
        }

        [Fact]
        public async Task UpdateQuestionAsync_ReturnsFalse_WhenQuestionDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetQuestionAsync(99)).ReturnsAsync((Question?)null);

            var result = await service.UpdateQuestionAsync(99, new QuestionUpdateDto { Title = "כותרת", Body = "תוכן" });

            Assert.False(result);
            repositoryMock.Verify(r => r.UpdateQuestionAsync(It.IsAny<Question>()), Times.Never);
        }

        [Fact]
        public async Task UpdateQuestionAsync_SetsAnsweredAt_WhenTeacherAnswersForTheFirstTime()
        {
            var question = MakeQuestion(1, "מה זה תור?");
            repositoryMock.Setup(r => r.GetQuestionAsync(1)).ReturnsAsync(question);
            var dto = new QuestionUpdateDto { Title = question.Title, Body = question.Body, AnswerText = "מי שנכנס ראשון יוצא ראשון" };

            var result = await service.UpdateQuestionAsync(1, dto);

            Assert.True(result);
            Assert.NotNull(question.AnsweredAt);
            Assert.Equal("מי שנכנס ראשון יוצא ראשון", question.AnswerText);
            repositoryMock.Verify(r => r.UpdateQuestionAsync(question), Times.Once);
        }

        [Fact]
        public async Task UpdateQuestionAsync_KeepsAnsweredAt_WhenQuestionWasAlreadyAnswered()
        {
            var answeredAt = new DateTime(2026, 12, 1, 10, 0, 0);
            var question = MakeQuestion(1, "מה זה תור?");
            question.AnswerText = "תשובה ישנה";
            question.AnsweredAt = answeredAt;
            repositoryMock.Setup(r => r.GetQuestionAsync(1)).ReturnsAsync(question);
            var dto = new QuestionUpdateDto { Title = question.Title, Body = question.Body, AnswerText = "תשובה מעודכנת" };

            await service.UpdateQuestionAsync(1, dto);

            Assert.Equal(answeredAt, question.AnsweredAt);
            Assert.Equal("תשובה מעודכנת", question.AnswerText);
        }

        [Fact]
        public async Task UpdateQuestionAsync_DoesNotSetAnsweredAt_WhenThereIsNoAnswer()
        {
            var question = MakeQuestion(1, "כותרת ישנה");
            repositoryMock.Setup(r => r.GetQuestionAsync(1)).ReturnsAsync(question);
            var dto = new QuestionUpdateDto { Title = "כותרת חדשה", Body = question.Body, AnswerText = null };

            await service.UpdateQuestionAsync(1, dto);

            Assert.Null(question.AnsweredAt);
            Assert.Equal("כותרת חדשה", question.Title);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task DeleteQuestionAsync_ReturnsWhatRepositoryReturns(bool deleted)
        {
            repositoryMock.Setup(r => r.DeleteQuestionAsync(1)).ReturnsAsync(deleted);

            var result = await service.DeleteQuestionAsync(1);

            Assert.Equal(deleted, result);
        }

        [Fact]
        public async Task GetQuestionsByUnitAsync_ReturnsQuestionsOfThatUnit()
        {
            repositoryMock.Setup(r => r.GetQuestionsByUnitAsync(5)).ReturnsAsync(new List<Question> { MakeQuestion(1, "שאלה ביחידה") });

            var result = await service.GetQuestionsByUnitAsync(5);

            Assert.Single(result);
            repositoryMock.Verify(r => r.GetQuestionsByUnitAsync(5), Times.Once);
        }

        [Fact]
        public async Task GetQuestionsByTeacherSubjectAsync_ReturnsQuestionsOfThatTeacherSubject()
        {
            repositoryMock.Setup(r => r.GetQuestionsByTeacherSubjectAsync(3)).ReturnsAsync(new List<Question> { MakeQuestion(1, "שאלה למורה") });

            var result = await service.GetQuestionsByTeacherSubjectAsync(3);

            Assert.Single(result);
            repositoryMock.Verify(r => r.GetQuestionsByTeacherSubjectAsync(3), Times.Once);
        }

        private static Question MakeQuestion(int id, string title) => new Question
        {
            QuestionId = id,
            Title = title,
            Body = "תוכן השאלה",
            CreatedAt = new DateTime(2026, 12, 6),
            StudentID = 1,
            Student = new User { UserID = 1, FullName = "תלמידה" },
            TeacherSubjectID = 1,
            UnitID = 1,
            Unit = new StudyUnit { UnitId = 1, UnitName = "מיונים" }
        };
    }
}
