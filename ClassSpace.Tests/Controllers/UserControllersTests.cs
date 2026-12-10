using BLL.Services;
using ClassSpace.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClassSpace.Tests.Controllers
{
    public class UserControllerTests
    {
        private readonly Mock<IUserService> serviceMock = new();
        private readonly UserController controller;

        public UserControllerTests()
        {
            controller = new UserController(serviceMock.Object);
        }

        [Fact]
        public async Task Get_ReturnsOkWithUsers()
        {
            serviceMock.Setup(s => s.GetUsersAsync()).ReturnsAsync(new List<UserDto>
            {
                new UserDto { UserID = 1, FullName = "משתמש 1", Email = "u1@example.com", Role = 1 }
            });

            var actionResult = await controller.Get();

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var list = Assert.IsType<List<UserDto>>(okResult.Value);
            Assert.Single(list);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenUserDoesNotExist()
        {
            serviceMock.Setup(s => s.GetUserAsync(99)).ReturnsAsync((UserDto?)null);

            var actionResult = await controller.Get(99);

            Assert.IsType<NotFoundResult>(actionResult.Result);
        }

        [Fact]
        public async Task GetById_ReturnsOkWithUser_WhenUserExists()
        {
            serviceMock.Setup(s => s.GetUserAsync(1))
                .ReturnsAsync(new UserDto { UserID = 1, FullName = "רותי", Email = "ruti@example.com", Role = 1 });

            var actionResult = await controller.Get(1);

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var dto = Assert.IsType<UserDto>(okResult.Value);
            Assert.Equal("רותי", dto.FullName);
        }

        [Fact]
        public async Task Post_ReturnsCreatedAtAction_WithCreatedUser()
        {
            var postDto = new UserPostDto
            {
                FullName = "חדש",
                Email = "new@example.com",
                Password = "Password123!",
                Role = 1
            };
            serviceMock.Setup(s => s.AddUserAsync(postDto))
                .ReturnsAsync(new UserDto { UserID = 5, FullName = "חדש", Email = "new@example.com", Role = 1 });

            var actionResult = await controller.Post(postDto);

            var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var dto = Assert.IsType<UserDto>(createdResult.Value);
            Assert.Equal(5, dto.UserID);
            Assert.Equal("חדש", dto.FullName);
        }

        [Fact]
        public async Task Put_ReturnsNotFound_WhenUpdateFails()
        {
            serviceMock.Setup(s => s.UpdateUserAsync(99, It.IsAny<UserUpdateDto>())).ReturnsAsync(false);

            var result = await controller.Put(99, new UserUpdateDto { FullName = "שם", Email = "e@example.com" });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Put_ReturnsNoContent_WhenUpdateSucceeds()
        {
            serviceMock.Setup(s => s.UpdateUserAsync(1, It.IsAny<UserUpdateDto>())).ReturnsAsync(true);

            var result = await controller.Put(1, new UserUpdateDto { FullName = "שם חדש", Email = "e@example.com" });

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenDeleteFails()
        {
            serviceMock.Setup(s => s.DeleteUserAsync(99)).ReturnsAsync(false);

            var result = await controller.Delete(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenDeleteSucceeds()
        {
            serviceMock.Setup(s => s.DeleteUserAsync(1)).ReturnsAsync(true);

            var result = await controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }
    }
}