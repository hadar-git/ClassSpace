using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClassSpace.Tests.Services
{
    public class SubjectServiceTests
    {
        private readonly Mock<ISubjectRepository> repositoryMock = new();
        private readonly SubjectService service;

        public SubjectServiceTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            IMapper mapper = config.CreateMapper();

            service = new SubjectService(repositoryMock.Object, mapper);
        }

        [Fact]
        public async Task GetSubjectsAsync_ReturnsMappedSubjectDtos()
        {
            var entities = new List<Subject>
            {
                new Subject { SubjectId = 1, SubjectName = "מתמטיקה" },
                new Subject { SubjectId = 2, SubjectName = "אנגלית" }
            };
            repositoryMock.Setup(r => r.GetSubjectsAsync()).ReturnsAsync(entities);

            var result = await service.GetSubjectsAsync();

            Assert.Equal(2, result.Count);
            Assert.Equal("מתמטיקה", result[0].SubjectName);
        }

        [Fact]
        public async Task GetSubjectAsync_ReturnsNull_WhenSubjectDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetSubjectAsync(99)).ReturnsAsync((Subject?)null);

            var result = await service.GetSubjectAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetSubjectAsync_ReturnsMappedDto_WhenSubjectExists()
        {
            repositoryMock.Setup(r => r.GetSubjectAsync(1))
                .ReturnsAsync(new Subject { SubjectId = 1, SubjectName = "מדעי המחשב" });

            var result = await service.GetSubjectAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.SubjectId);
            Assert.Equal("מדעי המחשב", result.SubjectName);
        }

        [Fact]
        public async Task AddSubjectAsync_MapsDtoCallsRepositoryAndReturnsDto()
        {
            var postDto = new SubjectPostDto { SubjectName = "ביולוגיה" };

            var result = await service.AddSubjectAsync(postDto);

            Assert.NotNull(result);
            Assert.Equal("ביולוגיה", result.SubjectName);
            repositoryMock.Verify(r => r.AddSubjectAsync(It.Is<Subject>(s => s.SubjectName == "ביולוגיה")), Times.Once);
        }

        [Fact]
        public async Task UpdateSubjectAsync_ReturnsFalse_WhenSubjectDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetSubjectAsync(99)).ReturnsAsync((Subject?)null);

            var updated = await service.UpdateSubjectAsync(99, new SubjectPostDto { SubjectName = "חדש" });

            Assert.False(updated);
            repositoryMock.Verify(r => r.UpdateSubjectAsync(It.IsAny<Subject>()), Times.Never);
        }

        [Fact]
        public async Task UpdateSubjectAsync_UpdatesNameAndReturnsTrue_WhenSubjectExists()
        {
            var existing = new Subject { SubjectId = 3, SubjectName = "ישן" };
            repositoryMock.Setup(r => r.GetSubjectAsync(3)).ReturnsAsync(existing);

            var updated = await service.UpdateSubjectAsync(3, new SubjectPostDto { SubjectName = "מעודכן" });

            Assert.True(updated);
            Assert.Equal("מעודכן", existing.SubjectName);
            repositoryMock.Verify(r => r.UpdateSubjectAsync(existing), Times.Once);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task DeleteSubjectAsync_ReturnsRepositoryResult(bool repoResult)
        {
            repositoryMock.Setup(r => r.DeleteSubjectAsync(1)).ReturnsAsync(repoResult);

            var result = await service.DeleteSubjectAsync(1);

            Assert.Equal(repoResult, result);
        }
    }
}