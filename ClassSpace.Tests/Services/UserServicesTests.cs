using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClassSpace.Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> repositoryMock = new();
        private readonly UserService service;

        public UserServiceTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            IMapper mapper = config.CreateMapper();

            service = new UserService(repositoryMock.Object, mapper);
        }

        [Fact]
        public async Task GetUsersAsync_ReturnsMappedUserDtos()
        {
            var entities = new List<User>
            {
                new User { UserID = 1, FullName = "משתמש 1", Email = "u1@example.com", Password = "123", Role = Role.Student },
                new User { UserID = 2, FullName = "משתמש 2", Email = "u2@example.com", Password = "123", Role = Role.Teacher }
            };
            repositoryMock.Setup(r => r.GetUsersAsync()).ReturnsAsync(entities);

            var result = await service.GetUsersAsync();

            Assert.Equal(2, result.Count);
            Assert.Equal("משתמש 1", result[0].FullName);
        }

        [Fact]
        public async Task GetUserAsync_ReturnsNull_WhenUserDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetUserAsync(99)).ReturnsAsync((User?)null);

            var result = await service.GetUserAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUserAsync_ReturnsMappedDto_WhenUserExists()
        {
            repositoryMock.Setup(r => r.GetUserAsync(1))
                .ReturnsAsync(new User { UserID = 1, FullName = "רותי", Email = "ruti@example.com", Password = "123", Role = Role.Student });

            var result = await service.GetUserAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.UserID);
            Assert.Equal("רותי", result.FullName);
        }

        [Fact]
        public async Task AddUserAsync_MapsDtoCallsRepositoryAndReturnsDto()
        {
            var postDto = new UserPostDto
            {
                FullName = "חדש",
                Email = "new@example.com",
                Password = "Password123!",
                Role = 1
            };

            var result = await service.AddUserAsync(postDto);

            Assert.NotNull(result);
            Assert.Equal("חדש", result.FullName);
            repositoryMock.Verify(r => r.AddUserAsync(It.Is<User>(u => u.Email == "new@example.com")), Times.Once);
        }

        [Fact]
        public async Task UpdateUserAsync_ReturnsFalse_WhenUserDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetUserAsync(99)).ReturnsAsync((User?)null);

            var updated = await service.UpdateUserAsync(99, new UserUpdateDto { FullName = "שם", Email = "e@example.com" });

            Assert.False(updated);
            repositoryMock.Verify(r => r.UpdateUserAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task UpdateUserAsync_UpdatesDetailsAndReturnsTrue_WhenUserExists()
        {
            var existing = new User { UserID = 3, FullName = "ישן", Email = "old@example.com", Password = "123", Role = Role.Student };
            repositoryMock.Setup(r => r.GetUserAsync(3)).ReturnsAsync(existing);

            var updated = await service.UpdateUserAsync(3, new UserUpdateDto { FullName = "מעודכן", Email = "new@example.com" });

            Assert.True(updated);
            Assert.Equal("מעודכן", existing.FullName);
            repositoryMock.Verify(r => r.UpdateUserAsync(existing), Times.Once);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task DeleteUserAsync_ReturnsRepositoryResult(bool repoResult)
        {
            repositoryMock.Setup(r => r.DeleteUserAsync(1)).ReturnsAsync(repoResult);

            var result = await service.DeleteUserAsync(1);

            Assert.Equal(repoResult, result);
        }
    }
}