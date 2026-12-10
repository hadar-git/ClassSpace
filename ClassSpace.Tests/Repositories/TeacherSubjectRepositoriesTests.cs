using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClassSpace.Tests.Repositories
{
    public class TeacherSubjectRepositoryTests : IDisposable
    {
        private readonly SqliteConnection connection = null!;
        private readonly ClassSpaceDB context = null!;
        private readonly TeacherSubjectRepository repository = null!;
        private readonly int teacherId;
        private readonly int subjectId;
        private readonly int lessonId;

        public TeacherSubjectRepositoryTests()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ClassSpaceDB>()
                .UseSqlite(connection)
                .Options;

            context = new ClassSpaceDB(options);
            context.Database.EnsureCreated();

            var teacher = new User
            {
                FullName = "מורה לדוגמה",
                Email = "teacher@example.com",
                Password = "Password123!",
                Role = Role.Teacher
            };
            var subject = new Subject { SubjectName = "פיזיקה" };
            var lesson = new Lesson { LessonName = "יא1" };

            context.Set<User>().Add(teacher);
            context.Set<Subject>().Add(subject);
            context.Set<Lesson>().Add(lesson);
            context.SaveChanges();

            teacherId = teacher.UserID;
            subjectId = subject.SubjectId;
            lessonId = lesson.LessonId;

            repository = new TeacherSubjectRepository(context);
        }

        [Fact]
        public async Task AddTeacherSubjectAsync_SavesToDatabase()
        {
            var entity = new TeacherSubject { TeacherID = teacherId, SubjectID = subjectId, LessonID = lessonId };

            var added = await repository.AddTeacherSubjectAsync(entity);
            context.ChangeTracker.Clear();
            var fromDb = await repository.GetTeacherSubjectAsync(added.TeacherSubjectId);

            Assert.NotNull(fromDb);
            Assert.Equal(teacherId, fromDb.TeacherID);
            Assert.Equal(subjectId, fromDb.SubjectID);
            Assert.Equal(lessonId, fromDb.LessonID);
        }

        [Fact]
        public async Task GetTeacherSubjectAsync_ReturnsNull_WhenDoesNotExist()
        {
            var result = await repository.GetTeacherSubjectAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetTeacherSubjectsAsync_ReturnsAll()
        {
            await repository.AddTeacherSubjectAsync(new TeacherSubject { TeacherID = teacherId, SubjectID = subjectId, LessonID = lessonId });
            await repository.AddTeacherSubjectAsync(new TeacherSubject { TeacherID = teacherId, SubjectID = subjectId, LessonID = lessonId });

            var list = await repository.GetTeacherSubjectsAsync();

            Assert.Equal(2, list.Count);
        }

        [Fact]
        public async Task UpdateTeacherSubjectAsync_UpdatesValues()
        {
            var entity = await repository.AddTeacherSubjectAsync(new TeacherSubject { TeacherID = teacherId, SubjectID = subjectId, LessonID = lessonId });

            entity.LessonID = lessonId;
            await repository.UpdateTeacherSubjectAsync(entity);
            context.ChangeTracker.Clear();
            var updated = await repository.GetTeacherSubjectAsync(entity.TeacherSubjectId);

            Assert.NotNull(updated);
            Assert.Equal(lessonId, updated.LessonID);
        }

        [Fact]
        public async Task DeleteTeacherSubjectAsync_Removes_WhenExists()
        {
            var entity = await repository.AddTeacherSubjectAsync(new TeacherSubject { TeacherID = teacherId, SubjectID = subjectId, LessonID = lessonId });

            var deleted = await repository.DeleteTeacherSubjectAsync(entity.TeacherSubjectId);

            Assert.True(deleted);
            Assert.Null(await repository.GetTeacherSubjectAsync(entity.TeacherSubjectId));
        }

        [Fact]
        public async Task DeleteTeacherSubjectAsync_ReturnsFalse_WhenDoesNotExist()
        {
            var deleted = await repository.DeleteTeacherSubjectAsync(999);

            Assert.False(deleted);
        }

        public void Dispose()
        {
            context.Dispose();
            connection.Dispose();
        }
    }
}