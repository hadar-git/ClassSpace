using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClassSpace.Tests.Services
{
    public class AssignmentServiceTests
    {
        private readonly Mock<IAssignmentRepository> repositoryMock = new();
        private readonly AssignmentService service;

        public AssignmentServiceTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            IMapper mapper = config.CreateMapper();

            service = new AssignmentService(repositoryMock.Object, mapper);
        }

        [Fact]
        public async Task GetAssignmentAsync_ReturnsNull_WhenAssignmentDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetAssignmentAsync(99)).ReturnsAsync((Assignment?)null);

            var result = await service.GetAssignmentAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAssignmentAsync_ReturnsDto_WhenAssignmentExists()
        {
            repositoryMock.Setup(r => r.GetAssignmentAsync(1)).ReturnsAsync(MakeAssignment(1, "תרגיל במיונים"));

            var result = await service.GetAssignmentAsync(1);

            Assert.NotNull(result);
            Assert.Equal("תרגיל במיונים", result.Description);
            Assert.Equal(new DateTime(2026, 12, 20), result.DueDate);
        }

        [Fact]
        public async Task GetAssignmentsAsync_ReturnsAllAssignmentsAsDtos()
        {
            repositoryMock.Setup(r => r.GetAssignmentsAsync()).ReturnsAsync(new List<Assignment> { MakeAssignment(1, "ראשונה"), MakeAssignment(2, "שנייה") });

            var result = await service.GetAssignmentsAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task AddAssignmentAsync_SetsCreatedAtAndSavesAssignment()
        {
            var dto = new AssignmentPostDto { Description = "מטלה חדשה", DueDate = new DateTime(2026, 12, 25), TeacherSubjectID = 3 };

            var result = await service.AddAssignmentAsync(dto);

            Assert.NotEqual(default(DateTime), result.CreatedAt);
            Assert.Equal("מטלה חדשה", result.Description);
            Assert.Equal(3, result.TeacherSubjectID);
            repositoryMock.Verify(r => r.AddAssignmentAsync(It.Is<Assignment>(a => a.DueDate == new DateTime(2026, 12, 25))), Times.Once);
        }

        [Fact]
        public async Task UpdateAssignmentAsync_ReturnsFalse_WhenAssignmentDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetAssignmentAsync(99)).ReturnsAsync((Assignment?)null);

            var result = await service.UpdateAssignmentAsync(99, new AssignmentUpdateDto { DueDate = new DateTime(2026, 12, 27) });

            Assert.False(result);
            repositoryMock.Verify(r => r.UpdateAssignmentAsync(It.IsAny<Assignment>()), Times.Never);
        }

        [Fact]
        public async Task UpdateAssignmentAsync_PostponesDueDate_AndKeepsTeacherSubject()
        {
            var assignment = MakeAssignment(1, "תרגיל");
            repositoryMock.Setup(r => r.GetAssignmentAsync(1)).ReturnsAsync(assignment);

            var result = await service.UpdateAssignmentAsync(1, new AssignmentUpdateDto { Description = "תרגיל", DueDate = new DateTime(2026, 12, 27) });

            Assert.True(result);
            Assert.Equal(new DateTime(2026, 12, 27), assignment.DueDate);
            Assert.Equal(3, assignment.TeacherSubjectID);
            repositoryMock.Verify(r => r.UpdateAssignmentAsync(assignment), Times.Once);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task DeleteAssignmentAsync_ReturnsWhatRepositoryReturns(bool deleted)
        {
            repositoryMock.Setup(r => r.DeleteAssignmentAsync(1)).ReturnsAsync(deleted);

            var result = await service.DeleteAssignmentAsync(1);

            Assert.Equal(deleted, result);
        }

        [Fact]
        public async Task GetAssignmentsByTeacherSubjectAsync_ReturnsAssignmentsOfThatTeacherSubject()
        {
            repositoryMock.Setup(r => r.GetAssignmentsByTeacherSubjectAsync(3)).ReturnsAsync(new List<Assignment> { MakeAssignment(1, "תרגיל") });

            var result = await service.GetAssignmentsByTeacherSubjectAsync(3);

            Assert.Single(result);
            repositoryMock.Verify(r => r.GetAssignmentsByTeacherSubjectAsync(3), Times.Once);
        }

        private static Assignment MakeAssignment(int id, string description) => new Assignment
        {
            AssignmentId = id,
            Description = description,
            CreatedAt = new DateTime(2026, 12, 6),
            DueDate = new DateTime(2026, 12, 20),
            TeacherSubjectID = 3
        };
    }
}
