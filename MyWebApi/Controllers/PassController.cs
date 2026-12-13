using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassController : ControllerBase
    {
        IpassServise passServise;
        IConfiguration configuration;
        public PassController(IpassServise passServise, IConfiguration configuration)
        {
            this.passServise = passServise;
            this.configuration = configuration;
        }

 
      

        [HttpPost]
        // public ActionResult<User> PostLog([FromBody] loguser loginUser)
        public IActionResult Post([FromBody] string pass)
        {
            return Ok(passServise.Post(pass));
        }

      
    }
}
