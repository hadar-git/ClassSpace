using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClassSpace.Tests.Repositories
{
    public class UserRepositoryTests : IDisposable
    {
        private readonly SqliteConnection connection = null!;
        private readonly ClassSpaceDB context = null!;
        private readonly UserRepository repository = null!;

        public UserRepositoryTests()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ClassSpaceDB>()
                .UseSqlite(connection)
                .Options;

            context = new ClassSpaceDB(options);
            context.Database.EnsureCreated();

            repository = new UserRepository(context);
        }

        [Fact]
        public async Task AddUserAsync_SavesUserToDatabase()
        {
            var user = new User
            {
                FullName = "רותי לוי",
                Email = "ruti@example.com",
                Password = "Password123!",
                Role = Role.Student
            };

            var added = await repository.AddUserAsync(user);
            context.ChangeTracker.Clear();
            var fromDb = await repository.GetUserAsync(added.UserID);

            Assert.NotNull(fromDb);
            Assert.Equal("רותי לוי", fromDb.FullName);
            Assert.Equal("ruti@example.com", fromDb.Email);
            Assert.Equal(Role.Student, fromDb.Role);
        }

        [Fact]
        public async Task GetUserAsync_ReturnsNull_WhenUserDoesNotExist()
        {
            var result = await repository.GetUserAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUsersAsync_ReturnsAllUsers()
        {
            await repository.AddUserAsync(new User
            {
                FullName = "משתמש א",
                Email = "a@example.com",
                Password = "Password123!",
                Role = Role.Student
            });
            await repository.AddUserAsync(new User
            {
                FullName = "משתמש ב",
                Email = "b@example.com",
                Password = "Password123!",
                Role = Role.Teacher
            });

            var users = await repository.GetUsersAsync();

            Assert.Equal(2, users.Count);
        }

        [Fact]
        public async Task UpdateUserAsync_UpdatesUserDetails()
        {
            var user = await repository.AddUserAsync(new User
            {
                FullName = "שם ישן",
                Email = "old@example.com",
                Password = "Password123!",
                Role = Role.Student
            });

            user.FullName = "שם חדש";
            await repository.UpdateUserAsync(user);
            context.ChangeTracker.Clear();
            var updated = await repository.GetUserAsync(user.UserID);

            Assert.NotNull(updated);
            Assert.Equal("שם חדש", updated.FullName);
        }

        [Fact]
        public async Task DeleteUserAsync_RemovesUser_WhenExists()
        {
            var user = await repository.AddUserAsync(new User
            {
                FullName = "למחיקה",
                Email = "delete@example.com",
                Password = "Password123!",
                Role = Role.Admin
            });

            var deleted = await repository.DeleteUserAsync(user.UserID);

            Assert.True(deleted);
            Assert.Null(await repository.GetUserAsync(user.UserID));
        }

        [Fact]
        public async Task DeleteUserAsync_ReturnsFalse_WhenDoesNotExist()
        {
            var deleted = await repository.DeleteUserAsync(999);

            Assert.False(deleted);
        }

        public void Dispose()
        {
            context.Dispose();
            connection.Dispose();
        }
    }
}