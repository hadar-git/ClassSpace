using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClassSpace.Tests.Repositories
{
    public class StudyUnitRepositoryTests : IDisposable
    {
        private readonly SqliteConnection connection = null!;
        private readonly ClassSpaceDB context = null!;
        private readonly StudyUnitRepository repository = null!;
        private readonly int subjectId;

        public StudyUnitRepositoryTests()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ClassSpaceDB>()
                .UseSqlite(connection)
                .Options;

            context = new ClassSpaceDB(options);
            context.Database.EnsureCreated();

            var subject = new Subject { SubjectName = "מתמטיקה" };
            context.Set<Subject>().Add(subject);
            context.SaveChanges();
            subjectId = subject.SubjectId;

            repository = new StudyUnitRepository(context);
        }

        [Fact]
        public async Task AddStudyUnitAsync_SavesStudyUnitToDatabase()
        {
            var unit = new StudyUnit { UnitName = "יחידה 1", OrderIndex = 1, SubjectID = subjectId };

            var added = await repository.AddStudyUnitAsync(unit);
            context.ChangeTracker.Clear();
            var fromDb = await repository.GetStudyUnitAsync(added.UnitId);

            Assert.NotNull(fromDb);
            Assert.Equal("יחידה 1", fromDb.UnitName);
            Assert.Equal(1, fromDb.OrderIndex);
        }

        [Fact]
        public async Task GetStudyUnitAsync_ReturnsNull_WhenDoesNotExist()
        {
            var result = await repository.GetStudyUnitAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetStudyUnitsAsync_ReturnsAllStudyUnits()
        {
            await repository.AddStudyUnitAsync(new StudyUnit { UnitName = "יחידה 1", OrderIndex = 1, SubjectID = subjectId });
            await repository.AddStudyUnitAsync(new StudyUnit { UnitName = "יחידה 2", OrderIndex = 2, SubjectID = subjectId });

            var units = await repository.GetStudyUnitsAsync();

            Assert.Equal(2, units.Count);
        }

        [Fact]
        public async Task UpdateStudyUnitAsync_UpdatesStudyUnit()
        {
            var unit = await repository.AddStudyUnitAsync(new StudyUnit { UnitName = "ישן", OrderIndex = 1, SubjectID = subjectId });

            unit.UnitName = "מעודכן";
            unit.OrderIndex = 3;
            await repository.UpdateStudyUnitAsync(unit);
            context.ChangeTracker.Clear();
            var updated = await repository.GetStudyUnitAsync(unit.UnitId);

            Assert.NotNull(updated);
            Assert.Equal("מעודכן", updated.UnitName);
            Assert.Equal(3, updated.OrderIndex);
        }

        [Fact]
        public async Task DeleteStudyUnitAsync_RemovesStudyUnit_WhenExists()
        {
            var unit = await repository.AddStudyUnitAsync(new StudyUnit { UnitName = "למחיקה", OrderIndex = 1, SubjectID = subjectId });

            var deleted = await repository.DeleteStudyUnitAsync(unit.UnitId);

            Assert.True(deleted);
            Assert.Null(await repository.GetStudyUnitAsync(unit.UnitId));
        }

        [Fact]
        public async Task DeleteStudyUnitAsync_ReturnsFalse_WhenDoesNotExist()
        {
            var deleted = await repository.DeleteStudyUnitAsync(999);

            Assert.False(deleted);
        }

        public void Dispose()
        {
            context.Dispose();
            connection.Dispose();
        }
    }
}