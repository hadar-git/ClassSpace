using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ClassSpace.Tests.Repositories
{
    public class SubjectRepositoryTests : IDisposable
    {
        private readonly SqliteConnection connection = null!;
        private readonly ClassSpaceDB context = null!;
        private readonly SubjectRepository repository = null!;

        public SubjectRepositoryTests()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ClassSpaceDB>()
                .UseSqlite(connection)
                .Options;

            context = new ClassSpaceDB(options);
            context.Database.EnsureCreated();

            repository = new SubjectRepository(context);
        }

        [Fact]
        public async Task AddSubjectAsync_SavesSubjectToDatabase()
        {
            var subject = new Subject { SubjectName = "מתמטיקה" };

            var added = await repository.AddSubjectAsync(subject);
            context.ChangeTracker.Clear();
            var fromDb = await repository.GetSubjectAsync(added.SubjectId);

            Assert.NotNull(fromDb);
            Assert.Equal("מתמטיקה", fromDb.SubjectName);
        }

        [Fact]
        public async Task GetSubjectAsync_ReturnsNull_WhenSubjectDoesNotExist()
        {
            var result = await repository.GetSubjectAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetSubjectsAsync_ReturnsAllSubjects()
        {
            await repository.AddSubjectAsync(new Subject { SubjectName = "מתמטיקה" });
            await repository.AddSubjectAsync(new Subject { SubjectName = "אנגלית" });

            var subjects = await repository.GetSubjectsAsync();

            Assert.Equal(2, subjects.Count);
        }

        [Fact]
        public async Task UpdateSubjectAsync_UpdatesSubjectName()
        {
            var subject = await repository.AddSubjectAsync(new Subject { SubjectName = "פיזיקה" });

            subject.SubjectName = "כימיה";
            await repository.UpdateSubjectAsync(subject);
            context.ChangeTracker.Clear();
            var updated = await repository.GetSubjectAsync(subject.SubjectId);

            Assert.NotNull(updated);
            Assert.Equal("כימיה", updated.SubjectName);
        }

        [Fact]
        public async Task DeleteSubjectAsync_RemovesSubject_WhenExists()
        {
            var subject = await repository.AddSubjectAsync(new Subject { SubjectName = "היסטוריה" });

            var deleted = await repository.DeleteSubjectAsync(subject.SubjectId);

            Assert.True(deleted);
            Assert.Null(await repository.GetSubjectAsync(subject.SubjectId));
        }

        [Fact]
        public async Task DeleteSubjectAsync_ReturnsFalse_WhenDoesNotExist()
        {
            var deleted = await repository.DeleteSubjectAsync(999);

            Assert.False(deleted);
        }

        public void Dispose()
        {
            context.Dispose();
            connection.Dispose();
        }
    }
}