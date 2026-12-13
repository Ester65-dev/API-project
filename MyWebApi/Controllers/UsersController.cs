using Microsoft.AspNetCore.Mvc;
using Service;
using System.Text.Json;
using MyWebApi;
using Entities.Models;
using AutoMapper;
using DTO;


// For more informati on on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyWebApi.Controllers
{



    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        IUserServices userServices;
        IConfiguration configuration;
        IpassServise IpassServise;
        IMapper mapper;
        private readonly ILogger<UsersController> logger;


        public UsersController(IUserServices userServices, IConfiguration configuration,IpassServise ipassServise, ILogger<UsersController> logger,IMapper mapper)
        {
            this.userServices = userServices;
            this.configuration = configuration;
            this.IpassServise= ipassServise;
            this.logger= logger;
            this.mapper = mapper;
            logger.LogInformation($"new user entered");
        }



       [HttpGet]
        public async Task<IEnumerable<UserDto>> Get()
        {
             return mapper.Map<IEnumerable<UserDto>>(await userServices.Get());
        }

        // GET api/<Users>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> Get(int id)
        { 
            User user = await userServices.Get(id);
            if(user == null)
                return NotFound();
           UserDto userDto=mapper.Map<UserDto>(user);
            return Ok(userDto);
        }        
        
        // POST api/<Users>
        [HttpPost]
        public async Task<ActionResult<UserDto>> Post([FromBody] UserDtoRegister userdto)
        {    
            int strengthOfPassword = IpassServise.Post(userdto.Password);
            if (strengthOfPassword <= configuration.GetValue<int>("passwordStrong", 2))
                 return BadRequest("not a strong password");

            User user1 = await userServices.Post(mapper.Map<User>(userdto));
            logger.LogInformation($"new user registered: {user1.Firstname}");
            return CreatedAtAction(nameof(Get), new { id = user1.Id }, mapper.Map<UserDto>(user1));
          
        }


        [HttpPost("login")]
        public async  Task<ActionResult<UserDto>> Post([FromBody] UserDtoLogin  loginUser)
        {
           User logUser = await userServices.Post(mapper.Map<loguser>(loginUser));
            if (logUser != null)
            {
                logger.LogInformation("user sucssesfuly log in");
                UserDto userDto = mapper.Map<UserDto>(logUser);
                return Ok(userDto);
            }
            return Unauthorized();
     
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] UserDtoUpdate userToUpdate)
        {
             int strengthOfPassword = IpassServise.Post(userToUpdate.Password);
             if (strengthOfPassword <= configuration.GetValue<int>("passwordStrong", 2))
                 return BadRequest("not a strong password");

             User user = mapper.Map<User>(userToUpdate);
             await userServices.Put(id, user);
             return Ok();
        }

    }
}
