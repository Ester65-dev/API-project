using Entities.Models;
using Moq;
using Repositorys;
using Service;
using Tests.TestData;

namespace Tests.Services
{
    public class UserServicesTests
    {
        private readonly Mock<IUserRepository> _repository = new();
        private readonly UserServices _service;

        public UserServicesTests()
        {
            _service = new UserServices(_repository.Object);
        }

        [Fact]
        public async Task GetById_ReturnsUserFromRepository()
        {
            User sara = TestEntities.Users()[0];
            _repository.Setup(r => r.Get(TestEntities.SaraId)).ReturnsAsync(sara);

            User result = await _service.Get(TestEntities.SaraId);

            Assert.Same(sara, result);
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            // No setup: an unconfigured mock returns null, like the repository does for an unknown id.
            User result = await _service.Get(TestEntities.UnknownId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAll_ReturnsUsersFromRepository()
        {
            List<User> users = TestEntities.Users();
            _repository.Setup(r => r.Get()).ReturnsAsync(users);

            IEnumerable<User> result = await _service.Get();

            Assert.Same(users, result);
        }

        [Fact]
        public async Task Register_PassesUserToRepository()
        {
            User newUser = new() { Email = "new@mail.com" };
            _repository.Setup(r => r.Post(newUser)).ReturnsAsync(newUser);

            User result = await _service.Post(newUser);

            Assert.Same(newUser, result);
            _repository.Verify(r => r.Post(newUser), Times.Once);
        }

        [Fact]
        public async Task Login_ReturnsUserFromRepository()
        {
            loguser login = new() { email = TestEntities.SaraEmail, password = TestEntities.SaraPassword };
            User sara = TestEntities.Users()[0];
            _repository.Setup(r => r.Post(login)).ReturnsAsync(sara);

            User result = await _service.Post(login);

            Assert.Same(sara, result);
        }

        [Fact]
        public async Task Update_PassesIdAndUserToRepository()
        {
            User changes = new() { Email = "sara.new@mail.com" };

            await _service.Put(TestEntities.SaraId, changes);

            _repository.Verify(r => r.Put(TestEntities.SaraId, changes), Times.Once);
        }
    }
}
