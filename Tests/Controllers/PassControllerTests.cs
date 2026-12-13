using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using MyWebApi.Controllers;
using Service;

namespace Tests.Controllers
{
    public class PassControllerTests
    {
        [Fact]
        public void Post_ReturnsOkWithPasswordScore()
        {
            const string password = "Strong#Pass1";
            const int score = 3;
            Mock<IpassServise> passService = new();
            passService.Setup(p => p.Post(password)).Returns(score);
            PassController controller = new(passService.Object, new ConfigurationBuilder().Build());

            IActionResult result = controller.Post(password);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(score, ok.Value);
        }
    }
}
