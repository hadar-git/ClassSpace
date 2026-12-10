using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClassSpace.Tests.Services
{
    public class LessonServiceTests
    {
        private readonly Mock<ILessonRepository> repositoryMock = new();
        private readonly LessonService service;

        public LessonServiceTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            IMapper mapper = config.CreateMapper();

            service = new LessonService(repositoryMock.Object, mapper);
        }

        [Fact]
        public async Task GetLessonsAsync_ReturnsMappedLessonDtos()
        {
            var entities = new List<Lesson>
            {
                new Lesson { LessonId = 1, LessonName = "יא1" },
                new Lesson { LessonId = 2, LessonName = "יא2" }
            };
            repositoryMock.Setup(r => r.GetLessonsAsync()).ReturnsAsync(entities);

            var result = await service.GetLessonsAsync();

            Assert.Equal(2, result.Count);
            Assert.Equal("יא1", result[0].LessonName);
        }

        [Fact]
        public async Task GetLessonAsync_ReturnsNull_WhenLessonDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetLessonAsync(99)).ReturnsAsync((Lesson?)null);

            var result = await service.GetLessonAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetLessonAsync_ReturnsMappedDto_WhenLessonExists()
        {
            repositoryMock.Setup(r => r.GetLessonAsync(1))
                .ReturnsAsync(new Lesson { LessonId = 1, LessonName = "יא1" });

            var result = await service.GetLessonAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.LessonId);
            Assert.Equal("יא1", result.LessonName);
        }

        [Fact]
        public async Task AddLessonAsync_MapsDtoCallsRepositoryAndReturnsDto()
        {
            var postDto = new LessonPostDto { LessonName = "י1" };

            var result = await service.AddLessonAsync(postDto);

            Assert.NotNull(result);
            Assert.Equal("י1", result.LessonName);
            repositoryMock.Verify(r => r.AddLessonAsync(It.Is<Lesson>(l => l.LessonName == "י1")), Times.Once);
        }

        [Fact]
        public async Task UpdateLessonAsync_ReturnsFalse_WhenLessonDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetLessonAsync(99)).ReturnsAsync((Lesson?)null);

            var updated = await service.UpdateLessonAsync(99, new LessonPostDto { LessonName = "חדש" });

            Assert.False(updated);
            repositoryMock.Verify(r => r.UpdateLessonAsync(It.IsAny<Lesson>()), Times.Never);
        }

        [Fact]
        public async Task UpdateLessonAsync_UpdatesNameAndReturnsTrue_WhenLessonExists()
        {
            var existing = new Lesson { LessonId = 3, LessonName = "ישן" };
            repositoryMock.Setup(r => r.GetLessonAsync(3)).ReturnsAsync(existing);

            var updated = await service.UpdateLessonAsync(3, new LessonPostDto { LessonName = "מעודכן" });

            Assert.True(updated);
            Assert.Equal("מעודכן", existing.LessonName);
            repositoryMock.Verify(r => r.UpdateLessonAsync(existing), Times.Once);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task DeleteLessonAsync_ReturnsRepositoryResult(bool repoResult)
        {
            repositoryMock.Setup(r => r.DeleteLessonAsync(1)).ReturnsAsync(repoResult);

            var result = await service.DeleteLessonAsync(1);

            Assert.Equal(repoResult, result);
        }
    }
}