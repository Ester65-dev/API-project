using DTO;
using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using MyWebApi.Controllers;
using Service;
using Tests.TestData;

namespace Tests.Controllers
{
    public class UsersControllerTests
    {
        private const int RequiredStrength = 2;
        private const int WeakScore = RequiredStrength;
        private const int StrongScore = RequiredStrength + 1;
        private const string WeakPassword = "weak";
        private const string StrongPassword = "Strong#Pass1";

        private readonly Mock<IUserServices> _userServices = new();
        private readonly Mock<IpassServise> _passService = new();
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["passwordStrong"] = RequiredStrength.ToString() })
                .Build();
            _passService.Setup(p => p.Post(WeakPassword)).Returns(WeakScore);
            _passService.Setup(p => p.Post(StrongPassword)).Returns(StrongScore);

            _controller = new UsersController(
                _userServices.Object, configuration, _passService.Object,
                NullLogger<UsersController>.Instance, TestMapper.Create());
        }

        [Fact]
        public async Task GetAll_ReturnsUsersAsDtos()
        {
            _userServices.Setup(s => s.Get()).ReturnsAsync(TestEntities.Users());

            IEnumerable<UserDto> result = await _controller.Get();

            Assert.Equal(["Sara", "Rivka"], result.Select(u => u.FirstName));
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsOkWithUser()
        {
            _userServices.Setup(s => s.Get(TestEntities.SaraId)).ReturnsAsync(TestEntities.Users()[0]);

            ActionResult<UserDto> result = await _controller.Get(TestEntities.SaraId);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            UserDto user = Assert.IsType<UserDto>(ok.Value);
            Assert.Equal(TestEntities.SaraEmail, user.Email);
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNotFound()
        {
            ActionResult<UserDto> result = await _controller.Get(TestEntities.UnknownId);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Register_StrongPassword_ReturnsCreatedUser()
        {
            UserDtoRegister request = new("Dina", "Katz", "dina@mail.com", StrongPassword);
            _userServices
                .Setup(s => s.Post(It.IsAny<User>()))
                .ReturnsAsync((User user) => { user.Id = 3; return user; });

            ActionResult<UserDto> result = await _controller.Post(request);

            CreatedAtActionResult created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(3, created.RouteValues?["id"]);
            UserDto user = Assert.IsType<UserDto>(created.Value);
            Assert.Equal("dina@mail.com", user.Email);
        }

        [Fact]
        public async Task Register_WeakPassword_ReturnsBadRequestAndDoesNotSave()
        {
            UserDtoRegister request = new("Dina", "Katz", "dina@mail.com", WeakPassword);

            ActionResult<UserDto> result = await _controller.Post(request);

            Assert.IsType<BadRequestObjectResult>(result.Result);
            _userServices.Verify(s => s.Post(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Login_CorrectCredentials_ReturnsOkWithUser()
        {
            UserDtoLogin request = new(TestEntities.SaraEmail, TestEntities.SaraPassword);
            _userServices
                .Setup(s => s.Post(It.Is<loguser>(l => l.email == TestEntities.SaraEmail && l.password == TestEntities.SaraPassword)))
                .ReturnsAsync(TestEntities.Users()[0]);

            ActionResult<UserDto> result = await _controller.Post(request);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(TestEntities.SaraId, Assert.IsType<UserDto>(ok.Value).Id);
        }

        [Fact]
        public async Task Login_WrongCredentials_ReturnsUnauthorized()
        {
            UserDtoLogin request = new(TestEntities.SaraEmail, "wrong");

            ActionResult<UserDto> result = await _controller.Post(request);

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task Update_StrongPassword_SavesAndReturnsOk()
        {
            UserDtoUpdate request = new("Sara", "Levi", "sara.new@mail.com", StrongPassword);

            ActionResult result = await _controller.Put(TestEntities.SaraId, request);

            Assert.IsType<OkResult>(result);
            _userServices.Verify(s => s.Put(TestEntities.SaraId, It.Is<User>(u => u.Email == "sara.new@mail.com")), Times.Once);
        }

        [Fact]
        public async Task Update_WeakPassword_ReturnsBadRequestAndDoesNotSave()
        {
            UserDtoUpdate request = new("Sara", "Levi", "sara.new@mail.com", WeakPassword);

            ActionResult result = await _controller.Put(TestEntities.SaraId, request);

            Assert.IsType<BadRequestObjectResult>(result);
            _userServices.Verify(s => s.Put(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }
    }
}
