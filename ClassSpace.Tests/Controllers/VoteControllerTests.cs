using BLL.Services;
using ClassSpace.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClassSpace.Tests.Controllers
{
    public class VoteControllerTests
    {
        private readonly Mock<IVoteService> serviceMock = new();
        private readonly VoteController controller;

        public VoteControllerTests()
        {
            controller = new VoteController(serviceMock.Object);
        }

        [Fact]
        public async Task GetVote_ReturnsNotFound_WhenVoteDoesNotExist()
        {
            serviceMock.Setup(s => s.GetVoteAsync(99, 99)).ReturnsAsync((VoteDto?)null);

            var result = await controller.GetVote(99, 99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetVote_ReturnsVote_WhenVoteExists()
        {
            serviceMock.Setup(s => s.GetVoteAsync(1, 2)).ReturnsAsync(new VoteDto { QuestionID = 1, StudentID = 2 });

            var result = await controller.GetVote(1, 2);

            Assert.NotNull(result.Value);
            Assert.Equal(2, result.Value.StudentID);
        }

        [Fact]
        public async Task GetVotes_ReturnsAllVotesFromService()
        {
            serviceMock.Setup(s => s.GetVotesAsync()).ReturnsAsync(new List<VoteDto> { new VoteDto { QuestionID = 1, StudentID = 2 }, new VoteDto { QuestionID = 1, StudentID = 3 } });

            var result = await controller.GetVotes();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetVotesByQuestion_PassesQuestionIdToService()
        {
            serviceMock.Setup(s => s.GetVotesByQuestionAsync(1)).ReturnsAsync(new List<VoteDto> { new VoteDto { QuestionID = 1, StudentID = 2 } });

            var result = await controller.GetVotesByQuestion(1);

            Assert.Single(result);
            serviceMock.Verify(s => s.GetVotesByQuestionAsync(1), Times.Once);
        }

        [Fact]
        public async Task AddVote_ReturnsBadRequest_WhenStudentAlreadyVoted()
        {
            var dto = new VotePostDto { QuestionID = 1, StudentID = 2 };
            serviceMock.Setup(s => s.AddVoteAsync(dto)).ReturnsAsync((VoteDto?)null);

            var result = await controller.AddVote(dto);

            Assert.IsType<BadRequestResult>(result.Result);
        }

        [Fact]
        public async Task AddVote_ReturnsVote_WhenVoteWasAdded()
        {
            var dto = new VotePostDto { QuestionID = 1, StudentID = 2 };
            serviceMock.Setup(s => s.AddVoteAsync(dto)).ReturnsAsync(new VoteDto { QuestionID = 1, StudentID = 2 });

            var result = await controller.AddVote(dto);

            Assert.NotNull(result.Value);
            Assert.Equal(1, result.Value.QuestionID);
        }

        [Fact]
        public async Task DeleteVote_ReturnsNotFound_WhenVoteDoesNotExist()
        {
            serviceMock.Setup(s => s.DeleteVoteAsync(99, 99)).ReturnsAsync(false);

            var result = await controller.DeleteVote(99, 99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteVote_ReturnsOk_WhenVoteWasDeleted()
        {
            serviceMock.Setup(s => s.DeleteVoteAsync(1, 2)).ReturnsAsync(true);

            var result = await controller.DeleteVote(1, 2);

            Assert.IsType<OkResult>(result);
        }
    }
}
