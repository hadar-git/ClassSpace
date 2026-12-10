using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClassSpace.Tests.Repositories
{
    public class AssignmentUnitRepositoryTests : IDisposable
    {
        private readonly SqliteConnection connection;
        private readonly ClassSpaceDB context;
        private readonly AssignmentUnitRepository repository;

        public AssignmentUnitRepositoryTests()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ClassSpaceDB>()
                .UseSqlite(connection)
                .Options;

            context = new ClassSpaceDB(options);
            context.Database.EnsureCreated();

            repository = new AssignmentUnitRepository(context);
        }

        [Fact]
        public async Task AddAssignmentUnitAsync_SavesLink()
        {
            var assignment = await MakeAssignment();
            var unit = await MakeUnit("מיונים");

            await repository.AddAssignmentUnitAsync(new AssignmentUnit { AssignmentID = assignment.AssignmentId, UnitID = unit.UnitId });
            context.ChangeTracker.Clear();

            var saved = await repository.GetAssignmentUnitAsync(assignment.AssignmentId, unit.UnitId);

            Assert.NotNull(saved);
        }

        [Theory]
        [InlineData(99, 99)]
        [InlineData(1, 99)]
        [InlineData(99, 1)]
        public async Task GetAssignmentUnitAsync_ReturnsNull_WhenLinkDoesNotExist(int assignmentId, int unitId)
        {
            var result = await repository.GetAssignmentUnitAsync(assignmentId, unitId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAssignmentUnitAsync_IncludesAssignmentAndUnit()
        {
            var assignment = await MakeAssignment();
            var unit = await MakeUnit("מיונים");
            await repository.AddAssignmentUnitAsync(new AssignmentUnit { AssignmentID = assignment.AssignmentId, UnitID = unit.UnitId });
            context.ChangeTracker.Clear();

            var result = await repository.GetAssignmentUnitAsync(assignment.AssignmentId, unit.UnitId);

            Assert.NotNull(result.Assignment);
            Assert.NotNull(result.Unit);
        }

        [Fact]
        public async Task GetAssignmentUnitsAsync_ReturnsAllLinks()
        {
            var assignment = await MakeAssignment();
            var first = await MakeUnit("מיונים");
            var second = await MakeUnit("גרפים");
            await repository.AddAssignmentUnitAsync(new AssignmentUnit { AssignmentID = assignment.AssignmentId, UnitID = first.UnitId });
            await repository.AddAssignmentUnitAsync(new AssignmentUnit { AssignmentID = assignment.AssignmentId, UnitID = second.UnitId });

            var result = await repository.GetAssignmentUnitsAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetAssignmentUnitsAsync_ReturnsEmpty_WhenThereAreNoLinks()
        {
            var result = await repository.GetAssignmentUnitsAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetUnitsByAssignmentAsync_ReturnsOnlyUnitsOfThatAssignment()
        {
            var assignment = await MakeAssignment();
            var otherAssignment = await MakeAssignment();
            var first = await MakeUnit("מיונים");
            var second = await MakeUnit("גרפים");
            await repository.AddAssignmentUnitAsync(new AssignmentUnit { AssignmentID = assignment.AssignmentId, UnitID = first.UnitId });
            await repository.AddAssignmentUnitAsync(new AssignmentUnit { AssignmentID = assignment.AssignmentId, UnitID = second.UnitId });
            await repository.AddAssignmentUnitAsync(new AssignmentUnit { AssignmentID = otherAssignment.AssignmentId, UnitID = first.UnitId });
            context.ChangeTracker.Clear();

            var result = await repository.GetUnitsByAssignmentAsync(assignment.AssignmentId);

            Assert.Equal(2, result.Count);
            Assert.All(result, au => Assert.Equal(assignment.AssignmentId, au.AssignmentID));
            Assert.All(result, au => Assert.NotNull(au.Unit));
        }

        [Fact]
        public async Task GetUnitsByAssignmentAsync_ReturnsEmpty_WhenAssignmentHasNoUnits()
        {
            var assignment = await MakeAssignment();

            var result = await repository.GetUnitsByAssignmentAsync(assignment.AssignmentId);

            Assert.Empty(result);
        }

        [Fact]
        public async Task DeleteAssignmentUnitAsync_RemovesLink_WhenLinkExists()
        {
            var assignment = await MakeAssignment();
            var unit = await MakeUnit("מיונים");
            await repository.AddAssignmentUnitAsync(new AssignmentUnit { AssignmentID = assignment.AssignmentId, UnitID = unit.UnitId });

            var result = await repository.DeleteAssignmentUnitAsync(assignment.AssignmentId, unit.UnitId);

            Assert.True(result);
            Assert.Null(await repository.GetAssignmentUnitAsync(assignment.AssignmentId, unit.UnitId));
        }

        [Fact]
        public async Task DeleteAssignmentUnitAsync_ReturnsFalse_WhenLinkDoesNotExist()
        {
            var result = await repository.DeleteAssignmentUnitAsync(99, 99);

            Assert.False(result);
        }

        public void Dispose()
        {
            context.Dispose();
            connection.Dispose();
        }

        private async Task<StudyUnit> MakeUnit(string name)
        {
            var unit = new StudyUnit { UnitName = name, OrderIndex = 1, Subject = new Subject { SubjectName = "אלגוריתמים" } };
            context.StudyUnits.Add(unit);
            await context.SaveChangesAsync();
            return unit;
        }

        private async Task<Assignment> MakeAssignment()
        {
            var assignment = new Assignment
            {
                Description = "תרגיל",
                CreatedAt = DateTime.Now,
                DueDate = new DateTime(2026, 12, 20),
                TeacherSubject = new TeacherSubject
                {
                    Teacher = new User { FullName = "מורה", Email = "teacher@test.com", Password = "1234", Role = Role.Teacher },
                    Subject = new Subject { SubjectName = "אלגוריתמים" },
                    Lesson = new Lesson { LessonName = "יא1" }
                }
            };
            context.Assignments.Add(assignment);
            await context.SaveChangesAsync();
            return assignment;
        }
    }
}
