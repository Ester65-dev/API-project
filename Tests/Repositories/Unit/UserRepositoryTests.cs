using Entities.Models;
using Microsoft.EntityFrameworkCore;
using MockQueryable.Moq;
using Moq;
using Repositorys;
using Tests.TestData;

namespace Tests.Repositories.Unit
{
    public class UserRepositoryTests
    {
        private readonly List<User> _users = TestEntities.Users();
        private readonly Mock<DbSet<User>> _usersSet;
        private readonly Mock<estyUsersContext> _context = new();
        private readonly UserRepository _repository;

        public UserRepositoryTests()
        {
            _usersSet = _users.BuildMockDbSet();
            _usersSet
                .Setup(set => set.FindAsync(It.IsAny<object[]>()))
                .Returns((object[] keys) => new ValueTask<User?>(_users.FirstOrDefault(u => u.Id == (int)keys[0])));
            _context.Setup(c => c.Users).Returns(_usersSet.Object);
            _repository = new UserRepository(_context.Object);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsUser()
        {
            User user = await _repository.Get(TestEntities.SaraId);

            Assert.Equal(TestEntities.SaraEmail, user.Email);
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            User user = await _repository.Get(TestEntities.UnknownId);

            Assert.Null(user);
        }

        [Fact]
        public async Task GetAll_ReturnsEveryUser()
        {
            IEnumerable<User> users = await _repository.Get();

            Assert.Equal(_users.Count, users.Count());
        }

        [Fact]
        public async Task Register_AddsUserAndSaves()
        {
            User newUser = new() { Email = "new@mail.com", Password = "Pass#789", Firstname = "Dina", Lastname = "Katz" };

            User result = await _repository.Post(newUser);

            Assert.Same(newUser, result);
            _usersSet.Verify(set => set.AddAsync(newUser, It.IsAny<CancellationToken>()), Times.Once);
            _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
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
        public async Task Login_UnknownEmail_ReturnsNull()
        {
            loguser login = new() { email = "nobody@mail.com", password = TestEntities.SaraPassword };

            User user = await _repository.Post(login);

            Assert.Null(user);
        }

        [Fact]
        public async Task Update_SetsIdFromRouteAndSaves()
        {
            User changes = new() { Email = "sara.new@mail.com", Password = "New#Pass1", Firstname = "Sara", Lastname = "Levi" };

            await _repository.Put(TestEntities.SaraId, changes);

            Assert.Equal(TestEntities.SaraId, changes.Id);
            _usersSet.Verify(set => set.Update(changes), Times.Once);
            _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
