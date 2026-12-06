using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClassSpace.Tests.Repositories
{
    public class QuestionRepositoryTests : IDisposable
    {
        private readonly SqliteConnection connection;
        private readonly ClassSpaceDB context;
        private readonly QuestionRepository repository;



        public QuestionRepositoryTests()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ClassSpaceDB>()
                .UseSqlite(connection)
                .Options;

            context = new ClassSpaceDB(options);
            context.Database.EnsureCreated();

            repository = new QuestionRepository(context);
        }

        [Fact]
        public async Task DeleteQuestionAsync_ReturnsFalse_WhenQuestionDoesNotExist()
        {
            var result = await repository.DeleteQuestionAsync(99);

            Assert.False(result);
        }
        public void Dispose()
        {
            context.Dispose();
            connection.Dispose();
        }

    }

}