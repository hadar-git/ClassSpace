using BLL.Services;
using Microsoft.AspNetCore.Http;

namespace ClassSpace.Tests.Services
{
    public class ImageServiceTests : IDisposable
    {
        private readonly string folder;
        private readonly ImageService service;

        public ImageServiceTests()
        {
            folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(folder);
            service = new ImageService(folder);
        }

        private static IFormFile MakeFile(string fileName, long length)
        {
            var stream = new MemoryStream(new byte[] { 1, 2, 3 });
            return new FormFile(stream, 0, length, "File", fileName);
        }

        [Theory]
        [InlineData("photo.jpg")]
        [InlineData("summary.PDF")]
        [InlineData("answers.docx")]
        public async Task SaveAsync_SavesFileWithNewName_WhenExtensionIsAllowed(string fileName)
        {
            var file = MakeFile(fileName, 3);

            var savedName = await service.SaveAsync(file);

            Assert.NotEqual(fileName, savedName);
            Assert.Equal(Path.GetExtension(fileName).ToLower(), Path.GetExtension(savedName));
            Assert.True(File.Exists(Path.Combine(folder, savedName)));
        }

        [Theory]
        [InlineData("virus.exe")]
        [InlineData("notes.txt")]
        [InlineData("noextension")]
        public async Task SaveAsync_Throws_WhenExtensionIsNotAllowed(string fileName)
        {
            var file = MakeFile(fileName, 3);

            await Assert.ThrowsAsync<ArgumentException>(() => service.SaveAsync(file));

            Assert.Empty(Directory.GetFiles(folder));
        }

        [Fact]
        public async Task SaveAsync_Throws_WhenFileIsLargerThan5MB()
        {
            var file = MakeFile("big.png", 5 * 1024 * 1024 + 1);

            await Assert.ThrowsAsync<ArgumentException>(() => service.SaveAsync(file));

            Assert.Empty(Directory.GetFiles(folder));
        }

        [Fact]
        public void Delete_RemovesFile_WhenFileExists()
        {
            var path = Path.Combine(folder, "old.png");
            File.WriteAllText(path, "x");

            service.Delete("old.png");

            Assert.False(File.Exists(path));
        }

        [Fact]
        public void Delete_DoesNotThrow_WhenFileDoesNotExist()
        {
            service.Delete("missing.png");

            Assert.Empty(Directory.GetFiles(folder));
        }

        public void Dispose()
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, true);
        }
    }
}
