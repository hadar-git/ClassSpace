using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClassSpace.Tests.Repositories
{
    public class QuestionRepositoryTests : IDisposable
    {
        private readonly SqliteConnection connection;
        private readonly ClassSpaceDB context;
        private readonly QuestionRepository repository;



        public QuestionRepositoryTests()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ClassSpaceDB>()
                .UseSqlite(connection)
                .Options;

            context = new ClassSpaceDB(options);
            context.Database.EnsureCreated();

            repository = new QuestionRepository(context);
        }

        [Fact]
        public async Task DeleteQuestionAsync_ReturnsFalse_WhenQuestionDoesNotExist()
        {
            var result = await repository.DeleteQuestionAsync(99);

            Assert.False(result);
        }
        [Fact]
        public async Task GetQuestionAsync_ReturnsNull_WhenQuestionDoesNotExist()
        {
            var result = await repository.GetQuestionAsync(99);

            Assert.Null(result);
        }


        [Fact]
        public async Task AddQuestionAsync_SavesQuestion()
        {
            var question = await MakeQuestion("מה זה מיון מהיר?");
            await repository.AddQuestionAsync(question);

            var saved = await repository.GetQuestionAsync(question.QuestionId);

            Assert.Equal("מה זה מיון מהיר?", saved.Title);
        }
        [Fact]
        public async Task GetQuestionsAsync_ReturnsAllQuestions()
        {
            var first = await MakeQuestion("שאלה ראשונה");
            var second = await MakeQuestion("שאלה שנייה");
            await repository.AddQuestionAsync(first);
            await repository.AddQuestionAsync(second);

            var result = await repository.GetQuestionsAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetQuestionsAsync_ReturnsEmpty_WhenThereAreNoQuestions()
        {
            var result = await repository.GetQuestionsAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetQuestionAsync_IncludesStudentTeacherSubjectAndUnit()
        {
            var question = await MakeQuestion("מה זה מחסנית?");
            await repository.AddQuestionAsync(question);
            context.ChangeTracker.Clear();

            var result = await repository.GetQuestionAsync(question.QuestionId);

            Assert.NotNull(result.Student);
            Assert.NotNull(result.TeacherSubject);
            Assert.NotNull(result.Unit);
        }

        [Fact]
        public async Task UpdateQuestionAsync_SavesTeacherAnswer()
        {
            var question = await MakeQuestion("מה זה תור?");
            await repository.AddQuestionAsync(question);

            question.AnswerText = "מבנה נתונים שבו מי שנכנס ראשון יוצא ראשון";
            await repository.UpdateQuestionAsync(question);
            context.ChangeTracker.Clear();

            var result = await repository.GetQuestionAsync(question.QuestionId);

            Assert.Equal("מבנה נתונים שבו מי שנכנס ראשון יוצא ראשון", result.AnswerText);
        }

        [Fact]
        public async Task DeleteQuestionAsync_RemovesQuestion_WhenQuestionExists()
        {
            var question = await MakeQuestion("שאלה למחיקה");
            await repository.AddQuestionAsync(question);

            var result = await repository.DeleteQuestionAsync(question.QuestionId);

            Assert.True(result);
            Assert.Null(await repository.GetQuestionAsync(question.QuestionId));
        }

        [Fact]
        public async Task GetQuestionsByUnitAsync_ReturnsOnlyQuestionsOfThatUnit()
        {
            var inUnit = await MakeQuestion("שאלה ביחידה");
            var otherUnit = await MakeQuestion("שאלה ביחידה אחרת");
            await repository.AddQuestionAsync(inUnit);
            await repository.AddQuestionAsync(otherUnit);

            var result = await repository.GetQuestionsByUnitAsync(inUnit.UnitID);

            Assert.Single(result);
            Assert.Equal("שאלה ביחידה", result[0].Title);
        }

        [Fact]
        public async Task GetQuestionsByUnitAsync_ReturnsEmpty_WhenUnitHasNoQuestions()
        {
            var result = await repository.GetQuestionsByUnitAsync(99);

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetQuestionsByTeacherSubjectAsync_ReturnsOnlyQuestionsOfThatTeacherSubject()
        {
            var mine = await MakeQuestion("שאלה למורה שלי");
            var other = await MakeQuestion("שאלה למורה אחרת");
            await repository.AddQuestionAsync(mine);
            await repository.AddQuestionAsync(other);

            var result = await repository.GetQuestionsByTeacherSubjectAsync(mine.TeacherSubjectID);

            Assert.Single(result);
            Assert.Equal("שאלה למורה שלי", result[0].Title);
        }

        [Fact]
        public async Task GetQuestionsByTeacherSubjectAsync_ReturnsEmpty_WhenTeacherSubjectHasNoQuestions()
        {
            var result = await repository.GetQuestionsByTeacherSubjectAsync(99);

            Assert.Empty(result);
        }

        public void Dispose()
        {
            context.Dispose();
            connection.Dispose();
        }
        private async Task<Question> MakeQuestion(string title)
        {
            var lesson = new Lesson { LessonName = "יא1" };
            var subject = new Subject { SubjectName = "אלגוריתמים" };
            var teacher = new User { FullName = "מורה", Email = "teacher@test.com", Password = "1234", Role = Role.Teacher, Lesson = lesson };
            var student = new User { FullName = "תלמידה", Email = "student@test.com", Password = "1234", Role = Role.Student, Lesson = lesson };
            var teacherSubject = new TeacherSubject { Teacher = teacher, Subject = subject, Lesson = lesson };
            var unit = new StudyUnit { UnitName = "מיונים", OrderIndex = 1, Subject = subject };

            context.AddRange(lesson, subject, teacher, student, teacherSubject, unit);
            await context.SaveChangesAsync();

            return new Question
            {
                Title = title,
                Body = "תוכן השאלה",
                CreatedAt = DateTime.Now,
                StudentID = student.UserID,
                TeacherSubjectID = teacherSubject.TeacherSubjectId,
                UnitID = unit.UnitId
            };
        }

    }

}