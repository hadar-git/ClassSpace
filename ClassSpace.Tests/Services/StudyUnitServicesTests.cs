using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClassSpace.Tests.Services
{
    public class StudyUnitServiceTests
    {
        private readonly Mock<IStudyUnitRepository> repositoryMock = new();
        private readonly StudyUnitService service;

        public StudyUnitServiceTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            IMapper mapper = config.CreateMapper();

            service = new StudyUnitService(repositoryMock.Object, mapper);
        }

        [Fact]
        public async Task GetStudyUnitsAsync_ReturnsMappedDtos()
        {
            var entities = new List<StudyUnit>
            {
                new StudyUnit { UnitId = 1, UnitName = "יחידה 1", OrderIndex = 1, SubjectID = 1 },
                new StudyUnit { UnitId = 2, UnitName = "יחידה 2", OrderIndex = 2, SubjectID = 1 }
            };
            repositoryMock.Setup(r => r.GetStudyUnitsAsync()).ReturnsAsync(entities);

            var result = await service.GetStudyUnitsAsync();

            Assert.Equal(2, result.Count);
            Assert.Equal("יחידה 1", result[0].UnitName);
        }

        [Fact]
        public async Task GetStudyUnitAsync_ReturnsNull_WhenDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetStudyUnitAsync(99)).ReturnsAsync((StudyUnit?)null);

            var result = await service.GetStudyUnitAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetStudyUnitAsync_ReturnsMappedDto_WhenExists()
        {
            repositoryMock.Setup(r => r.GetStudyUnitAsync(1))
                .ReturnsAsync(new StudyUnit { UnitId = 1, UnitName = "יחידה 1", OrderIndex = 1, SubjectID = 1 });

            var result = await service.GetStudyUnitAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.UnitId);
            Assert.Equal("יחידה 1", result.UnitName);
        }

        [Fact]
        public async Task AddStudyUnitAsync_MapsDtoCallsRepositoryAndReturnsDto()
        {
            var postDto = new StudyUnitPostDto { UnitName = "יחידה חדשה", OrderIndex = 4, SubjectID = 2 };

            var result = await service.AddStudyUnitAsync(postDto);

            Assert.NotNull(result);
            Assert.Equal("יחידה חדשה", result.UnitName);
            repositoryMock.Verify(r => r.AddStudyUnitAsync(It.Is<StudyUnit>(u => u.UnitName == "יחידה חדשה")), Times.Once);
        }

        [Fact]
        public async Task UpdateStudyUnitAsync_ReturnsFalse_WhenDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetStudyUnitAsync(99)).ReturnsAsync((StudyUnit?)null);

            var updated = await service.UpdateStudyUnitAsync(99, new StudyUnitUpdateDto { UnitName = "שם", OrderIndex = 1 });

            Assert.False(updated);
            repositoryMock.Verify(r => r.UpdateStudyUnitAsync(It.IsAny<StudyUnit>()), Times.Never);
        }

        [Fact]
        public async Task UpdateStudyUnitAsync_UpdatesAndReturnsTrue_WhenExists()
        {
            var existing = new StudyUnit { UnitId = 3, UnitName = "ישן", OrderIndex = 1, SubjectID = 1 };
            repositoryMock.Setup(r => r.GetStudyUnitAsync(3)).ReturnsAsync(existing);

            var updated = await service.UpdateStudyUnitAsync(3, new StudyUnitUpdateDto { UnitName = "מעודכן", OrderIndex = 5 });

            Assert.True(updated);
            Assert.Equal("מעודכן", existing.UnitName);
            Assert.Equal(5, existing.OrderIndex);
            repositoryMock.Verify(r => r.UpdateStudyUnitAsync(existing), Times.Once);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task DeleteStudyUnitAsync_ReturnsRepositoryResult(bool repoResult)
        {
            repositoryMock.Setup(r => r.DeleteStudyUnitAsync(1)).ReturnsAsync(repoResult);

            var result = await service.DeleteStudyUnitAsync(1);

            Assert.Equal(repoResult, result);
        }
    }
}