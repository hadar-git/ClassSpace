using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClassSpace.Tests.Repositories
{
    public class LessonRepositoryTests : IDisposable
    {
        private readonly SqliteConnection connection = null!;
        private readonly ClassSpaceDB context = null!;
        private readonly LessonRepository repository = null!;

        public LessonRepositoryTests()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ClassSpaceDB>()
                .UseSqlite(connection)
                .Options;

            context = new ClassSpaceDB(options);
            context.Database.EnsureCreated();

            repository = new LessonRepository(context);
        }

        [Fact]
        public async Task AddLessonAsync_SavesLessonToDatabase()
        {
            var lesson = new Lesson { LessonName = "יא1" };

            var added = await repository.AddLessonAsync(lesson);
            context.ChangeTracker.Clear();
            var fromDb = await repository.GetLessonAsync(added.LessonId);

            Assert.NotNull(fromDb);
            Assert.Equal("יא1", fromDb.LessonName);
        }

        [Fact]
        public async Task GetLessonAsync_ReturnsNull_WhenLessonDoesNotExist()
        {
            var result = await repository.GetLessonAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetLessonsAsync_ReturnsAllLessons()
        {
            await repository.AddLessonAsync(new Lesson { LessonName = "יא1" });
            await repository.AddLessonAsync(new Lesson { LessonName = "יא2" });

            var lessons = await repository.GetLessonsAsync();

            Assert.Equal(2, lessons.Count);
        }

        [Fact]
        public async Task UpdateLessonAsync_UpdatesLessonName()
        {
            var lesson = await repository.AddLessonAsync(new Lesson { LessonName = "יב1" });

            lesson.LessonName = "יב2";
            await repository.UpdateLessonAsync(lesson);
            context.ChangeTracker.Clear();
            var updated = await repository.GetLessonAsync(lesson.LessonId);

            Assert.NotNull(updated);
            Assert.Equal("יב2", updated.LessonName);
        }

        [Fact]
        public async Task DeleteLessonAsync_RemovesLesson_WhenExists()
        {
            var lesson = await repository.AddLessonAsync(new Lesson { LessonName = "ט1" });

            var deleted = await repository.DeleteLessonAsync(lesson.LessonId);

            Assert.True(deleted);
            Assert.Null(await repository.GetLessonAsync(lesson.LessonId));
        }

        [Fact]
        public async Task DeleteLessonAsync_ReturnsFalse_WhenDoesNotExist()
        {
            var deleted = await repository.DeleteLessonAsync(999);

            Assert.False(deleted);
        }

        public void Dispose()
        {
            context.Dispose();
            connection.Dispose();
        }
    }
}