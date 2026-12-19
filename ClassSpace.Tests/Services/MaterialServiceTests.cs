using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Microsoft.AspNetCore.Http;
using Moq;

namespace ClassSpace.Tests.Services
{
    public class MaterialServiceTests
    {
        private readonly Mock<IMaterialRepository> repositoryMock = new();
        private readonly Mock<IImageService> imageServiceMock = new();
        private readonly MaterialService service;

        public MaterialServiceTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            IMapper mapper = config.CreateMapper();

            service = new MaterialService(repositoryMock.Object, mapper, imageServiceMock.Object);
        }

        [Fact]
        public async Task GetMaterialAsync_ReturnsNull_WhenMaterialDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetMaterialAsync(99)).ReturnsAsync((Material?)null);

            var result = await service.GetMaterialAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetMaterialAsync_ReturnsDtoWithFlatNames_WhenMaterialExists()
        {
            repositoryMock.Setup(r => r.GetMaterialAsync(1)).ReturnsAsync(MakeMaterial(1, "סיכום מיונים"));

            var result = await service.GetMaterialAsync(1);

            Assert.NotNull(result);
            Assert.Equal("סיכום מיונים", result.Title);
            Assert.Equal("מורה", result.UploadedByFullName);
            Assert.Equal("מיונים", result.UnitUnitName);
        }

        [Fact]
        public async Task GetMaterialsAsync_ReturnsAllMaterialsAsDtos()
        {
            repositoryMock.Setup(r => r.GetMaterialsAsync()).ReturnsAsync(new List<Material> { MakeMaterial(1, "סיכום"), MakeMaterial(2, "סרטון") });

            var result = await service.GetMaterialsAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task AddMaterialAsync_SavesFileAndMaterialWithNewFileName()
        {
            var dto = new MaterialPostDto { Title = "קובץ חדש", File = new Mock<IFormFile>().Object, UploadedByID = 1, UnitID = 1 };
            imageServiceMock.Setup(i => i.SaveAsync(dto.File)).ReturnsAsync("abc.pdf");
            repositoryMock.Setup(r => r.GetMaterialAsync(It.IsAny<int>())).ReturnsAsync(MakeMaterial(1, "קובץ חדש"));

            var result = await service.AddMaterialAsync(dto);

            imageServiceMock.Verify(i => i.SaveAsync(dto.File), Times.Once);
            repositoryMock.Verify(r => r.AddMaterialAsync(It.Is<Material>(m => m.Title == "קובץ חדש" && m.FilePath == "abc.pdf" && m.UploadedAt != default)), Times.Once);
            Assert.Equal("קובץ חדש", result.Title);
        }

        [Fact]
        public async Task AddMaterialAsync_DoesNotSaveMaterial_WhenFileIsInvalid()
        {
            var dto = new MaterialPostDto { Title = "קובץ חדש", File = new Mock<IFormFile>().Object, UploadedByID = 1, UnitID = 1 };
            imageServiceMock.Setup(i => i.SaveAsync(dto.File)).ThrowsAsync(new ArgumentException("הקובץ גדול מדי"));

            await Assert.ThrowsAsync<ArgumentException>(() => service.AddMaterialAsync(dto));

            repositoryMock.Verify(r => r.AddMaterialAsync(It.IsAny<Material>()), Times.Never);
        }

        [Fact]
        public async Task UpdateMaterialAsync_ReturnsFalse_WhenMaterialDoesNotExist()
        {
            repositoryMock.Setup(r => r.GetMaterialAsync(99)).ReturnsAsync((Material?)null);

            var result = await service.UpdateMaterialAsync(99, new MaterialUpdateDto { Title = "שם", FilePath = "files/a.pdf" });

            Assert.False(result);
            repositoryMock.Verify(r => r.UpdateMaterialAsync(It.IsAny<Material>()), Times.Never);
        }

        [Fact]
        public async Task UpdateMaterialAsync_ChangesTitleAndFilePath_WhenMaterialExists()
        {
            var material = MakeMaterial(1, "שם ישן");
            repositoryMock.Setup(r => r.GetMaterialAsync(1)).ReturnsAsync(material);

            var result = await service.UpdateMaterialAsync(1, new MaterialUpdateDto { Title = "שם חדש", FilePath = "files/new.pdf" });

            Assert.True(result);
            Assert.Equal("שם חדש", material.Title);
            Assert.Equal("files/new.pdf", material.FilePath);
            repositoryMock.Verify(r => r.UpdateMaterialAsync(material), Times.Once);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task DeleteMaterialAsync_ReturnsWhatRepositoryReturns(bool deleted)
        {
            repositoryMock.Setup(r => r.DeleteMaterialAsync(1)).ReturnsAsync(deleted);

            var result = await service.DeleteMaterialAsync(1);

            Assert.Equal(deleted, result);
        }

        [Fact]
        public async Task GetMaterialsByUnitAsync_ReturnsMaterialsOfThatUnit()
        {
            repositoryMock.Setup(r => r.GetMaterialsByUnitAsync(5)).ReturnsAsync(new List<Material> { MakeMaterial(1, "סיכום") });

            var result = await service.GetMaterialsByUnitAsync(5);

            Assert.Single(result);
            repositoryMock.Verify(r => r.GetMaterialsByUnitAsync(5), Times.Once);
        }

        [Fact]
        public async Task GetMaterialsByAssignmentAsync_ReturnsMaterialsOfThatAssignment()
        {
            repositoryMock.Setup(r => r.GetMaterialsByAssignmentAsync(4)).ReturnsAsync(new List<Material> { MakeMaterial(1, "קובץ מטלה") });

            var result = await service.GetMaterialsByAssignmentAsync(4);

            Assert.Single(result);
            repositoryMock.Verify(r => r.GetMaterialsByAssignmentAsync(4), Times.Once);
        }

        [Fact]
        public async Task GetMaterialsByQuestionAsync_ReturnsMaterialsOfThatQuestion()
        {
            repositoryMock.Setup(r => r.GetMaterialsByQuestionAsync(7)).ReturnsAsync(new List<Material> { MakeMaterial(1, "צילום תרגיל") });

            var result = await service.GetMaterialsByQuestionAsync(7);

            Assert.Single(result);
            repositoryMock.Verify(r => r.GetMaterialsByQuestionAsync(7), Times.Once);
        }

        private static Material MakeMaterial(int id, string title) => new Material
        {
            MaterialId = id,
            Title = title,
            FilePath = "files/test.pdf",
            UploadedAt = new DateTime(2026, 12, 6),
            UploadedByID = 1,
            UploadedBy = new User { UserID = 1, FullName = "מורה" },
            UnitID = 1,
            Unit = new StudyUnit { UnitId = 1, UnitName = "מיונים" }
        };
    }
}
