using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClassSpace.Tests.Repositories
{
    public class VoteRepositoryTests : IDisposable
    {
        private readonly SqliteConnection connection;
        private readonly ClassSpaceDB context;
        private readonly VoteRepository repository;

        public VoteRepositoryTests()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ClassSpaceDB>()
                .UseSqlite(connection)
                .Options;

            context = new ClassSpaceDB(options);
            context.Database.EnsureCreated();

            repository = new VoteRepository(context);
        }

        [Fact]
        public async Task AddVoteAsync_SavesVote()
        {
            var question = await MakeQuestion("מה זה רקורסיה?");
            var student = await MakeStudent("voter@test.com");

            await repository.AddVoteAsync(new Vote { QuestionID = question.QuestionId, StudentID = student.UserID });
            context.ChangeTracker.Clear();

            var saved = await repository.GetVoteAsync(question.QuestionId, student.UserID);

            Assert.NotNull(saved);
        }

        [Theory]
        [InlineData(99, 99)]
        [InlineData(1, 99)]
        [InlineData(99, 1)]
        public async Task GetVoteAsync_ReturnsNull_WhenVoteDoesNotExist(int questionId, int studentId)
        {
            var result = await repository.GetVoteAsync(questionId, studentId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetVotesAsync_ReturnsAllVotes()
        {
            var question = await MakeQuestion("מה זה עץ בינארי?");
            var first = await MakeStudent("first@test.com");
            var second = await MakeStudent("second@test.com");
            await repository.AddVoteAsync(new Vote { QuestionID = question.QuestionId, StudentID = first.UserID });
            await repository.AddVoteAsync(new Vote { QuestionID = question.QuestionId, StudentID = second.UserID });

            var result = await repository.GetVotesAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetVotesAsync_ReturnsEmpty_WhenThereAreNoVotes()
        {
            var result = await repository.GetVotesAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetVotesByQuestionAsync_ReturnsOnlyVotesOfThatQuestion()
        {
            var question = await MakeQuestion("שאלה עם שני סימונים");
            var otherQuestion = await MakeQuestion("שאלה עם סימון אחד");
            var first = await MakeStudent("first@test.com");
            var second = await MakeStudent("second@test.com");
            await repository.AddVoteAsync(new Vote { QuestionID = question.QuestionId, StudentID = first.UserID });
            await repository.AddVoteAsync(new Vote { QuestionID = question.QuestionId, StudentID = second.UserID });
            await repository.AddVoteAsync(new Vote { QuestionID = otherQuestion.QuestionId, StudentID = first.UserID });

            var result = await repository.GetVotesByQuestionAsync(question.QuestionId);

            Assert.Equal(2, result.Count);
            Assert.All(result, v => Assert.Equal(question.QuestionId, v.QuestionID));
        }

        [Fact]
        public async Task GetVotesByQuestionAsync_ReturnsEmpty_WhenQuestionHasNoVotes()
        {
            var question = await MakeQuestion("שאלה בלי סימונים");

            var result = await repository.GetVotesByQuestionAsync(question.QuestionId);

            Assert.Empty(result);
        }

        [Fact]
        public async Task DeleteVoteAsync_RemovesVote_WhenVoteExists()
        {
            var question = await MakeQuestion("שאלה לביטול סימון");
            var student = await MakeStudent("voter@test.com");
            await repository.AddVoteAsync(new Vote { QuestionID = question.QuestionId, StudentID = student.UserID });

            var result = await repository.DeleteVoteAsync(question.QuestionId, student.UserID);

            Assert.True(result);
            Assert.Null(await repository.GetVoteAsync(question.QuestionId, student.UserID));
        }

        [Fact]
        public async Task DeleteVoteAsync_ReturnsFalse_WhenVoteDoesNotExist()
        {
            var result = await repository.DeleteVoteAsync(99, 99);

            Assert.False(result);
        }

        public void Dispose()
        {
            context.Dispose();
            connection.Dispose();
        }

        private async Task<User> MakeStudent(string email)
        {
            var student = new User { FullName = "תלמידה", Email = email, Password = "1234", Role = Role.Student };
            context.Users.Add(student);
            await context.SaveChangesAsync();
            return student;
        }

        private async Task<Question> MakeQuestion(string title)
        {
            var question = new Question
            {
                Title = title,
                Body = "תוכן השאלה",
                CreatedAt = DateTime.Now,
                Student = new User { FullName = "תלמידה ששאלה", Email = "asker@test.com", Password = "1234", Role = Role.Student },
                TeacherSubject = new TeacherSubject
                {
                    Teacher = new User { FullName = "מורה", Email = "teacher@test.com", Password = "1234", Role = Role.Teacher },
                    Subject = new Subject { SubjectName = "אלגוריתמים" },
                    Lesson = new Lesson { LessonName = "יא1" }
                },
                Unit = new StudyUnit { UnitName = "מיונים", OrderIndex = 1, Subject = new Subject { SubjectName = "אלגוריתמים" } }
            };
            context.Questions.Add(question);
            await context.SaveChangesAsync();
            return question;
        }
    }
}
