using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClassSpace.Tests.Services
{
    public class TeacherSubjectServiceTests
    {
        private readonly Mock<ITeacherSubjectRepository> repositoryMock = new();
        private readonly TeacherSubjectService service;

        public TeacherSubjectServiceTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            IMapper mapper = config.CreateMapper();

            service = new TeacherSubjectService(repositoryMock.Object, mapper);
        }

        [Fact]
        public async Task GetTeacherSubjectsAsync_ReturnsMappedDtos()
        {
            var entities = new List<TeacherSubject>
            {
                new TeacherSubject { TeacherSubjectId = 1, TeacherID = 1, SubjectID = 2, LessonID = 3 },
                new TeacherSubject { TeacherSubjectId = 2, TeacherID = 2, SubjectID = 3, LessonID = 4 }
            };
            repositoryMock.Setup(r => r.GetTeacherSubjectsAsync()).ReturnsAsync(entities);

            var result = await service.GetTeacherSubjectsAsync();

            Assert.Equal(2, result.Count);
            Assert.Equal(1, result[0].TeacherID);
        }

        [Fact]
        public async Task GetTeacherSubjectAsync_ReturnsNull_WhenDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetTeacherSubjectAsync(99)).ReturnsAsync((TeacherSubject?)null);

            var result = await service.GetTeacherSubjectAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetTeacherSubjectAsync_ReturnsMappedDto_WhenExists()
        {
            repositoryMock.Setup(r => r.GetTeacherSubjectAsync(1))
                .ReturnsAsync(new TeacherSubject { TeacherSubjectId = 1, TeacherID = 1, SubjectID = 2, LessonID = 3 });

            var result = await service.GetTeacherSubjectAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.TeacherSubjectId);
            Assert.Equal(2, result.SubjectID);
        }

        [Fact]
        public async Task AddTeacherSubjectAsync_MapsDtoCallsRepositoryAndReturnsDto()
        {
            var postDto = new TeacherSubjectPostDto { TeacherID = 3, SubjectID = 4, LessonID = 5 };

            var result = await service.AddTeacherSubjectAsync(postDto);

            Assert.NotNull(result);
            Assert.Equal(3, result.TeacherID);
            Assert.Equal(4, result.SubjectID);
            repositoryMock.Verify(r => r.AddTeacherSubjectAsync(It.Is<TeacherSubject>(t => t.TeacherID == 3 && t.SubjectID == 4)), Times.Once);
        }

        [Fact]
        public async Task UpdateTeacherSubjectAsync_ReturnsFalse_WhenDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetTeacherSubjectAsync(99)).ReturnsAsync((TeacherSubject?)null);

            var updated = await service.UpdateTeacherSubjectAsync(99, new TeacherSubjectUpdateDto { TeacherID = 1, SubjectID = 1, LessonID = 1 });

            Assert.False(updated);
            repositoryMock.Verify(r => r.UpdateTeacherSubjectAsync(It.IsAny<TeacherSubject>()), Times.Never);
        }

        [Fact]
        public async Task UpdateTeacherSubjectAsync_UpdatesAndReturnsTrue_WhenExists()
        {
            var existing = new TeacherSubject { TeacherSubjectId = 3, TeacherID = 1, SubjectID = 1, LessonID = 1 };
            repositoryMock.Setup(r => r.GetTeacherSubjectAsync(3)).ReturnsAsync(existing);

            var updated = await service.UpdateTeacherSubjectAsync(3, new TeacherSubjectUpdateDto { TeacherID = 7, SubjectID = 8, LessonID = 9 });

            Assert.True(updated);
            Assert.Equal(7, existing.TeacherID);
            Assert.Equal(8, existing.SubjectID);
            repositoryMock.Verify(r => r.UpdateTeacherSubjectAsync(existing), Times.Once);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task DeleteTeacherSubjectAsync_ReturnsRepositoryResult(bool repoResult)
        {
            repositoryMock.Setup(r => r.DeleteTeacherSubjectAsync(1)).ReturnsAsync(repoResult);

            var result = await service.DeleteTeacherSubjectAsync(1);

            Assert.Equal(repoResult, result);
        }
    }
}