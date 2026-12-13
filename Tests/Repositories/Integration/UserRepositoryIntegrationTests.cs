using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositorys;
using Tests.TestData;

namespace Tests.Repositories.Integration
{
    public class UserRepositoryIntegrationTests : IDisposable
    {
        private readonly DbContextOptions<estyUsersContext> _options = TestDatabase.CreateSeeded();
        private readonly estyUsersContext _context;
        private readonly UserRepository _repository;

        public UserRepositoryIntegrationTests()
        {
            _context = new estyUsersContext(_options);
            _repository = new UserRepository(_context);
        }

        public void Dispose() => _context.Dispose();

        [Fact]
        public async Task GetById_ExistingId_ReturnsUserFromDatabase()
        {
            User user = await _repository.Get(TestEntities.SaraId);

            Assert.Equal("Sara", user.Firstname);
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            User user = await _repository.Get(TestEntities.UnknownId);

            Assert.Null(user);
        }

        [Fact]
        public async Task GetAll_ReturnsEverySavedUser()
        {
            IEnumerable<User> users = await _repository.Get();

            Assert.Equal(TestEntities.Users().Count, users.Count());
        }

        [Fact]
        public async Task Register_SavesUserToDatabase()
        {
            User newUser = new() { Email = "new@mail.com", Password = "Pass#789", Firstname = "Dina", Lastname = "Katz" };

            User saved = await _repository.Post(newUser);

            using estyUsersContext verifyContext = new(_options);
            User? stored = await verifyContext.Users.FindAsync(saved.Id);
            Assert.NotNull(stored);
            Assert.Equal("new@mail.com", stored.Email);
        }

        [Fact]
        public async Task Login_CorrectEmailAndPassword_ReturnsUser()
        {
            loguser login = new() { email = TestEntities.SaraEmail, password = TestEntities.SaraPassword };

            User user = await _repository.Post(login);

            Assert.Equal(TestEntities.SaraId, user.Id);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNull()
        {
            loguser login = new() { email = TestEntities.SaraEmail, password = "wrong" };

            User user = await _repository.Post(login);

            Assert.Null(user);
        }

        [Fact]
        public async Task Update_ExistingId_SavesChanges()
        {
            User changes = new() { Email = "sara.new@mail.com", Password = "New#Pass1", Firstname = "Sara", Lastname = "Levi" };

            await _repository.Put(TestEntities.SaraId, changes);

            using estyUsersContext verifyContext = new(_options);
            User? stored = await verifyContext.Users.FindAsync(TestEntities.SaraId);
            Assert.Equal("sara.new@mail.com", stored?.Email);
        }

        [Fact]
        public async Task Update_UnknownId_Throws()
        {
            User changes = new() { Email = "x@mail.com", Password = "x", Firstname = "x", Lastname = "x" };

            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => _repository.Put(TestEntities.UnknownId, changes));
        }
    }
}
