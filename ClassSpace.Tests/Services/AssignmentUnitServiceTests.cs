using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClassSpace.Tests.Services
{
    public class AssignmentUnitServiceTests
    {
        private readonly Mock<IAssignmentUnitRepository> repositoryMock = new();
        private readonly AssignmentUnitService service;

        public AssignmentUnitServiceTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            IMapper mapper = config.CreateMapper();

            service = new AssignmentUnitService(repositoryMock.Object, mapper);
        }

        [Fact]
        public async Task GetAssignmentUnitAsync_ReturnsNull_WhenLinkDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetAssignmentUnitAsync(99, 99)).ReturnsAsync((AssignmentUnit?)null);

            var result = await service.GetAssignmentUnitAsync(99, 99);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAssignmentUnitAsync_ReturnsDtoWithUnitName_WhenLinkExists()
        {
            repositoryMock.Setup(r => r.GetAssignmentUnitAsync(1, 2)).ReturnsAsync(MakeAssignmentUnit(1, 2, "מיונים"));

            var result = await service.GetAssignmentUnitAsync(1, 2);

            Assert.NotNull(result);
            Assert.Equal("מיונים", result.UnitUnitName);
        }

        [Fact]
        public async Task GetAssignmentUnitsAsync_ReturnsAllLinksAsDtos()
        {
            repositoryMock.Setup(r => r.GetAssignmentUnitsAsync())
                .ReturnsAsync(new List<AssignmentUnit> { MakeAssignmentUnit(1, 2, "מיונים"), MakeAssignmentUnit(1, 3, "גרפים") });

            var result = await service.GetAssignmentUnitsAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetUnitsByAssignmentAsync_ReturnsUnitsOfThatAssignment()
        {
            repositoryMock.Setup(r => r.GetUnitsByAssignmentAsync(1))
                .ReturnsAsync(new List<AssignmentUnit> { MakeAssignmentUnit(1, 2, "מיונים"), MakeAssignmentUnit(1, 3, "גרפים") });

            var result = await service.GetUnitsByAssignmentAsync(1);

            Assert.Equal(2, result.Count);
            Assert.Equal("מיונים", result[0].UnitUnitName);
            Assert.Equal("גרפים", result[1].UnitUnitName);
        }

        [Fact]
        public async Task AddAssignmentUnitAsync_SavesLinkAndReturnsDto()
        {
            repositoryMock.Setup(r => r.GetAssignmentUnitAsync(1, 2)).ReturnsAsync(MakeAssignmentUnit(1, 2, "מיונים"));

            var result = await service.AddAssignmentUnitAsync(new AssignmentUnitPostDto { AssignmentID = 1, UnitID = 2 });

            Assert.Equal("מיונים", result.UnitUnitName);
            repositoryMock.Verify(r => r.AddAssignmentUnitAsync(It.Is<AssignmentUnit>(au => au.AssignmentID == 1 && au.UnitID == 2)), Times.Once);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task DeleteAssignmentUnitAsync_ReturnsWhatRepositoryReturns(bool deleted)
        {
            repositoryMock.Setup(r => r.DeleteAssignmentUnitAsync(1, 2)).ReturnsAsync(deleted);

            var result = await service.DeleteAssignmentUnitAsync(1, 2);

            Assert.Equal(deleted, result);
        }

        private static AssignmentUnit MakeAssignmentUnit(int assignmentId, int unitId, string unitName) => new AssignmentUnit
        {
            AssignmentID = assignmentId,
            UnitID = unitId,
            Unit = new StudyUnit { UnitId = unitId, UnitName = unitName }
        };
    }
}
