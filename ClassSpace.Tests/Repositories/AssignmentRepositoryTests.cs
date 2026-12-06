using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClassSpace.Tests.Repositories
{
    public class AssignmentRepositoryTests : IDisposable
    {
        private readonly SqliteConnection connection;
        private readonly ClassSpaceDB context;
        private readonly AssignmentRepository repository;

        public AssignmentRepositoryTests()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ClassSpaceDB>()
                .UseSqlite(connection)
                .Options;

            context = new ClassSpaceDB(options);
            context.Database.EnsureCreated();

            repository = new AssignmentRepository(context);
        }

        [Fact]
        public async Task AddAssignmentAsync_SavesAssignment()
        {
            var teacherSubject = await MakeTeacherSubject();
            var assignment = NewAssignment(teacherSubject.TeacherSubjectId, new DateTime(2026, 12, 20), "תרגיל במיונים");

            await repository.AddAssignmentAsync(assignment);
            context.ChangeTracker.Clear();

            var saved = await repository.GetAssignmentAsync(assignment.AssignmentId);

            Assert.Equal("תרגיל במיונים", saved.Description);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(99)]
        [InlineData(-1)]
        public async Task GetAssignmentAsync_ReturnsNull_WhenAssignmentDoesNotExist(int id)
        {
            var result = await repository.GetAssignmentAsync(id);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAssignmentAsync_IncludesTeacherSubject()
        {
            var teacherSubject = await MakeTeacherSubject();
            var assignment = NewAssignment(teacherSubject.TeacherSubjectId, new DateTime(2026, 12, 20), "תרגיל");
            await repository.AddAssignmentAsync(assignment);
            context.ChangeTracker.Clear();

            var result = await repository.GetAssignmentAsync(assignment.AssignmentId);

            Assert.NotNull(result.TeacherSubject);
        }

        [Fact]
        public async Task GetAssignmentsAsync_ReturnsAssignmentsOrderedByDueDate()
        {
            var teacherSubject = await MakeTeacherSubject();
            await repository.AddAssignmentAsync(NewAssignment(teacherSubject.TeacherSubjectId, new DateTime(2026, 12, 30), "מאוחרת"));
            await repository.AddAssignmentAsync(NewAssignment(teacherSubject.TeacherSubjectId, new DateTime(2026, 12, 10), "מוקדמת"));

            var result = await repository.GetAssignmentsAsync();

            Assert.Equal(2, result.Count);
            Assert.Equal("מוקדמת", result[0].Description);
            Assert.Equal("מאוחרת", result[1].Description);
        }

        [Fact]
        public async Task GetAssignmentsAsync_ReturnsEmpty_WhenThereAreNoAssignments()
        {
            var result = await repository.GetAssignmentsAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task UpdateAssignmentAsync_PostponesDueDate()
        {
            var teacherSubject = await MakeTeacherSubject();
            var assignment = NewAssignment(teacherSubject.TeacherSubjectId, new DateTime(2026, 12, 20), "תרגיל");
            await repository.AddAssignmentAsync(assignment);

            assignment.DueDate = new DateTime(2026, 12, 27);
            await repository.UpdateAssignmentAsync(assignment);
            context.ChangeTracker.Clear();

            var result = await repository.GetAssignmentAsync(assignment.AssignmentId);

            Assert.Equal(new DateTime(2026, 12, 27), result.DueDate);
        }

        [Fact]
        public async Task DeleteAssignmentAsync_RemovesAssignment_WhenAssignmentExists()
        {
            var teacherSubject = await MakeTeacherSubject();
            var assignment = NewAssignment(teacherSubject.TeacherSubjectId, new DateTime(2026, 12, 20), "תרגיל למחיקה");
            await repository.AddAssignmentAsync(assignment);

            var result = await repository.DeleteAssignmentAsync(assignment.AssignmentId);

            Assert.True(result);
            Assert.Null(await repository.GetAssignmentAsync(assignment.AssignmentId));
        }

        [Fact]
        public async Task DeleteAssignmentAsync_ReturnsFalse_WhenAssignmentDoesNotExist()
        {
            var result = await repository.DeleteAssignmentAsync(99);

            Assert.False(result);
        }

        [Fact]
        public async Task GetAssignmentsByTeacherSubjectAsync_ReturnsOnlyAssignmentsOfThatTeacherSubject()
        {
            var mine = await MakeTeacherSubject();
            var other = await MakeTeacherSubject();
            await repository.AddAssignmentAsync(NewAssignment(mine.TeacherSubjectId, new DateTime(2026, 12, 20), "שלי 1"));
            await repository.AddAssignmentAsync(NewAssignment(mine.TeacherSubjectId, new DateTime(2026, 12, 25), "שלי 2"));
            await repository.AddAssignmentAsync(NewAssignment(other.TeacherSubjectId, new DateTime(2026, 12, 22), "של מורה אחרת"));

            var result = await repository.GetAssignmentsByTeacherSubjectAsync(mine.TeacherSubjectId);

            Assert.Equal(2, result.Count);
            Assert.All(result, a => Assert.Equal(mine.TeacherSubjectId, a.TeacherSubjectID));
        }

        [Fact]
        public async Task GetAssignmentsByTeacherSubjectAsync_ReturnsAssignmentsOrderedByDueDate()
        {
            var teacherSubject = await MakeTeacherSubject();
            await repository.AddAssignmentAsync(NewAssignment(teacherSubject.TeacherSubjectId, new DateTime(2026, 12, 30), "מאוחרת"));
            await repository.AddAssignmentAsync(NewAssignment(teacherSubject.TeacherSubjectId, new DateTime(2026, 12, 10), "מוקדמת"));

            var result = await repository.GetAssignmentsByTeacherSubjectAsync(teacherSubject.TeacherSubjectId);

            Assert.Equal("מוקדמת", result[0].Description);
            Assert.Equal("מאוחרת", result[1].Description);
        }

        [Fact]
        public async Task GetAssignmentsByTeacherSubjectAsync_ReturnsEmpty_WhenTeacherSubjectHasNoAssignments()
        {
            var result = await repository.GetAssignmentsByTeacherSubjectAsync(99);

            Assert.Empty(result);
        }

        public void Dispose()
        {
            context.Dispose();
            connection.Dispose();
        }

        private async Task<TeacherSubject> MakeTeacherSubject()
        {
            var teacherSubject = new TeacherSubject
            {
                Teacher = new User { FullName = "מורה", Email = "teacher@test.com", Password = "1234", Role = Role.Teacher },
                Subject = new Subject { SubjectName = "אלגוריתמים" },
                Lesson = new Lesson { LessonName = "יא1" }
            };
            context.TeacherSubjects.Add(teacherSubject);
            await context.SaveChangesAsync();
            return teacherSubject;
        }

        private static Assignment NewAssignment(int teacherSubjectId, DateTime dueDate, string description)
        {
            return new Assignment
            {
                Description = description,
                CreatedAt = DateTime.Now,
                DueDate = dueDate,
                TeacherSubjectID = teacherSubjectId
            };
        }
    }
}
