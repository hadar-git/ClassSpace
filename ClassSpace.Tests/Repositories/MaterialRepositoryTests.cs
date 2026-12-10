using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClassSpace.Tests.Repositories
{
    public class MaterialRepositoryTests : IDisposable
    {
        private readonly SqliteConnection connection;
        private readonly ClassSpaceDB context;
        private readonly MaterialRepository repository;

        public MaterialRepositoryTests()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ClassSpaceDB>()
                .UseSqlite(connection)
                .Options;

            context = new ClassSpaceDB(options);
            context.Database.EnsureCreated();

            repository = new MaterialRepository(context);
        }

        [Fact]
        public async Task AddMaterialAsync_SavesMaterial()
        {
            var user = await MakeUser(Role.Teacher);
            var unit = await MakeUnit("מיונים");
            var material = NewMaterial("סיכום מיונים", user.UserID, unit.UnitId);

            await repository.AddMaterialAsync(material);
            context.ChangeTracker.Clear();

            var saved = await repository.GetMaterialAsync(material.MaterialId);

            Assert.Equal("סיכום מיונים", saved.Title);
        }

        [Fact]
        public async Task AddMaterialAsync_SavesMaterial_WithoutAssignmentAndQuestion()
        {
            var user = await MakeUser(Role.Student);
            var unit = await MakeUnit("מיונים");
            var material = NewMaterial("קובץ כללי", user.UserID, unit.UnitId);

            await repository.AddMaterialAsync(material);
            context.ChangeTracker.Clear();

            var saved = await repository.GetMaterialAsync(material.MaterialId);

            Assert.Null(saved.AssignmentID);
            Assert.Null(saved.QuestionID);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(99)]
        [InlineData(-1)]
        public async Task GetMaterialAsync_ReturnsNull_WhenMaterialDoesNotExist(int id)
        {
            var result = await repository.GetMaterialAsync(id);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetMaterialAsync_IncludesUploaderAndUnit()
        {
            var user = await MakeUser(Role.Teacher);
            var unit = await MakeUnit("מיונים");
            var material = NewMaterial("סיכום", user.UserID, unit.UnitId);
            await repository.AddMaterialAsync(material);
            context.ChangeTracker.Clear();

            var result = await repository.GetMaterialAsync(material.MaterialId);

            Assert.NotNull(result.UploadedBy);
            Assert.NotNull(result.Unit);
        }

        [Fact]
        public async Task GetMaterialsAsync_ReturnsAllMaterials()
        {
            var user = await MakeUser(Role.Teacher);
            var unit = await MakeUnit("מיונים");
            await repository.AddMaterialAsync(NewMaterial("סיכום", user.UserID, unit.UnitId));
            await repository.AddMaterialAsync(NewMaterial("סרטון", user.UserID, unit.UnitId));

            var result = await repository.GetMaterialsAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetMaterialsAsync_ReturnsEmpty_WhenThereAreNoMaterials()
        {
            var result = await repository.GetMaterialsAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task UpdateMaterialAsync_ChangesTitle()
        {
            var user = await MakeUser(Role.Teacher);
            var unit = await MakeUnit("מיונים");
            var material = NewMaterial("שם ישן", user.UserID, unit.UnitId);
            await repository.AddMaterialAsync(material);

            material.Title = "שם חדש";
            await repository.UpdateMaterialAsync(material);
            context.ChangeTracker.Clear();

            var result = await repository.GetMaterialAsync(material.MaterialId);

            Assert.Equal("שם חדש", result.Title);
        }

        [Fact]
        public async Task DeleteMaterialAsync_RemovesMaterial_WhenMaterialExists()
        {
            var user = await MakeUser(Role.Teacher);
            var unit = await MakeUnit("מיונים");
            var material = NewMaterial("חומר למחיקה", user.UserID, unit.UnitId);
            await repository.AddMaterialAsync(material);

            var result = await repository.DeleteMaterialAsync(material.MaterialId);

            Assert.True(result);
            Assert.Null(await repository.GetMaterialAsync(material.MaterialId));
        }

        [Fact]
        public async Task DeleteMaterialAsync_ReturnsFalse_WhenMaterialDoesNotExist()
        {
            var result = await repository.DeleteMaterialAsync(99);

            Assert.False(result);
        }

        [Fact]
        public async Task GetMaterialsByUnitAsync_ReturnsOnlyMaterialsOfThatUnit()
        {
            var user = await MakeUser(Role.Teacher);
            var unit = await MakeUnit("מיונים");
            var otherUnit = await MakeUnit("גרפים");
            await repository.AddMaterialAsync(NewMaterial("מיונים 1", user.UserID, unit.UnitId));
            await repository.AddMaterialAsync(NewMaterial("מיונים 2", user.UserID, unit.UnitId));
            await repository.AddMaterialAsync(NewMaterial("גרפים", user.UserID, otherUnit.UnitId));

            var result = await repository.GetMaterialsByUnitAsync(unit.UnitId);

            Assert.Equal(2, result.Count);
            Assert.All(result, m => Assert.Equal(unit.UnitId, m.UnitID));
        }

        [Fact]
        public async Task GetMaterialsByUnitAsync_ReturnsEmpty_WhenUnitHasNoMaterials()
        {
            var result = await repository.GetMaterialsByUnitAsync(99);

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetMaterialsByAssignmentAsync_ReturnsOnlyMaterialsOfThatAssignment()
        {
            var teacher = await MakeUser(Role.Teacher);
            var unit = await MakeUnit("מיונים");
            var assignment = await MakeAssignment();
            var linked = NewMaterial("קובץ של המטלה", teacher.UserID, unit.UnitId);
            linked.AssignmentID = assignment.AssignmentId;
            await repository.AddMaterialAsync(linked);
            await repository.AddMaterialAsync(NewMaterial("קובץ בלי מטלה", teacher.UserID, unit.UnitId));

            var result = await repository.GetMaterialsByAssignmentAsync(assignment.AssignmentId);

            Assert.Single(result);
            Assert.Equal("קובץ של המטלה", result[0].Title);
        }

        [Fact]
        public async Task GetMaterialsByQuestionAsync_ReturnsOnlyMaterialsOfThatQuestion()
        {
            var student = await MakeUser(Role.Student);
            var unit = await MakeUnit("מיונים");
            var question = await MakeQuestion("שאלה עם קובץ");
            var linked = NewMaterial("צילום של התרגיל", student.UserID, unit.UnitId);
            linked.QuestionID = question.QuestionId;
            await repository.AddMaterialAsync(linked);
            await repository.AddMaterialAsync(NewMaterial("קובץ בלי שאלה", student.UserID, unit.UnitId));

            var result = await repository.GetMaterialsByQuestionAsync(question.QuestionId);

            Assert.Single(result);
            Assert.Equal("צילום של התרגיל", result[0].Title);
        }

        public void Dispose()
        {
            context.Dispose();
            connection.Dispose();
        }

        private async Task<User> MakeUser(Role role)
        {
            var user = new User { FullName = "משתמשת", Email = "user@test.com", Password = "1234", Role = role };
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }

        private async Task<StudyUnit> MakeUnit(string name)
        {
            var unit = new StudyUnit { UnitName = name, OrderIndex = 1, Subject = new Subject { SubjectName = "אלגוריתמים" } };
            context.StudyUnits.Add(unit);
            await context.SaveChangesAsync();
            return unit;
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

        private async Task<Assignment> MakeAssignment()
        {
            var teacherSubject = await MakeTeacherSubject();
            var assignment = new Assignment
            {
                Description = "תרגיל",
                CreatedAt = DateTime.Now,
                DueDate = new DateTime(2026, 12, 20),
                TeacherSubjectID = teacherSubject.TeacherSubjectId
            };
            context.Assignments.Add(assignment);
            await context.SaveChangesAsync();
            return assignment;
        }

        private async Task<Question> MakeQuestion(string title)
        {
            var student = await MakeUser(Role.Student);
            var teacherSubject = await MakeTeacherSubject();
            var unit = await MakeUnit("מיונים");
            var question = new Question
            {
                Title = title,
                Body = "תוכן השאלה",
                CreatedAt = DateTime.Now,
                StudentID = student.UserID,
                TeacherSubjectID = teacherSubject.TeacherSubjectId,
                UnitID = unit.UnitId
            };
            context.Questions.Add(question);
            await context.SaveChangesAsync();
            return question;
        }

        private static Material NewMaterial(string title, int uploadedById, int unitId)
        {
            return new Material
            {
                Title = title,
                FilePath = "files/test.pdf",
                UploadedAt = DateTime.Now,
                UploadedByID = uploadedById,
                UnitID = unitId
            };
        }
    }
}
