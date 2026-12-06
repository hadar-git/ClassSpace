using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClassSpace.Tests.Services
{
    public class VoteServiceTests
    {
        private readonly Mock<IVoteRepository> repositoryMock = new();
        private readonly VoteService service;

        public VoteServiceTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            IMapper mapper = config.CreateMapper();

            service = new VoteService(repositoryMock.Object, mapper);
        }

        [Fact]
        public async Task GetVoteAsync_ReturnsNull_WhenVoteDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetVoteAsync(99, 99)).ReturnsAsync((Vote?)null);

            var result = await service.GetVoteAsync(99, 99);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetVoteAsync_ReturnsDtoWithStudentName_WhenVoteExists()
        {
            repositoryMock.Setup(r => r.GetVoteAsync(1, 2)).ReturnsAsync(MakeVote(1, 2));

            var result = await service.GetVoteAsync(1, 2);

            Assert.NotNull(result);
            Assert.Equal(1, result.QuestionID);
            Assert.Equal("תלמידה", result.StudentFullName);
        }

        [Fact]
        public async Task GetVotesAsync_ReturnsAllVotesAsDtos()
        {
            repositoryMock.Setup(r => r.GetVotesAsync()).ReturnsAsync(new List<Vote> { MakeVote(1, 2), MakeVote(1, 3) });

            var result = await service.GetVotesAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetVotesByQuestionAsync_ReturnsVotesOfThatQuestion()
        {
            repositoryMock.Setup(r => r.GetVotesByQuestionAsync(1)).ReturnsAsync(new List<Vote> { MakeVote(1, 2), MakeVote(1, 3) });

            var result = await service.GetVotesByQuestionAsync(1);

            Assert.Equal(2, result.Count);
            Assert.All(result, v => Assert.Equal(1, v.QuestionID));
        }

        [Fact]
        public async Task AddVoteAsync_ReturnsNull_WhenStudentAlreadyVoted()
        {
            repositoryMock.Setup(r => r.GetVoteAsync(1, 2)).ReturnsAsync(MakeVote(1, 2));

            var result = await service.AddVoteAsync(new VotePostDto { QuestionID = 1, StudentID = 2 });

            Assert.Null(result);
            repositoryMock.Verify(r => r.AddVoteAsync(It.IsAny<Vote>()), Times.Never);
        }

        [Fact]
        public async Task AddVoteAsync_SavesVote_WhenStudentHasNotVotedYet()
        {
            repositoryMock.SetupSequence(r => r.GetVoteAsync(1, 2))
                .ReturnsAsync((Vote?)null)
                .ReturnsAsync(MakeVote(1, 2));

            var result = await service.AddVoteAsync(new VotePostDto { QuestionID = 1, StudentID = 2 });

            Assert.NotNull(result);
            Assert.Equal("תלמידה", result.StudentFullName);
            repositoryMock.Verify(r => r.AddVoteAsync(It.Is<Vote>(v => v.QuestionID == 1 && v.StudentID == 2)), Times.Once);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task DeleteVoteAsync_ReturnsWhatRepositoryReturns(bool deleted)
        {
            repositoryMock.Setup(r => r.DeleteVoteAsync(1, 2)).ReturnsAsync(deleted);

            var result = await service.DeleteVoteAsync(1, 2);

            Assert.Equal(deleted, result);
        }

        private static Vote MakeVote(int questionId, int studentId) => new Vote
        {
            QuestionID = questionId,
            StudentID = studentId,
            Student = new User { UserID = studentId, FullName = "תלמידה" }
        };
    }
}
