using Microsoft.AspNetCore.Mvc;
using EX1.BL;

namespace EX1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public IEnumerable<User> Get()
        {
            User user = new User();
            return user.Read();
        }


        [HttpGet("GetUserGames/{userId}")]
        public IEnumerable<Game> Get2(int userId)
        {
            User user = new User();
            return user.GetGamesByUserId(userId);

        }


        [HttpPost]
        public int Post([FromBody] User user)
        {
           return user.Register(user);
        }

        [HttpPost("PostUserGame")]
        public int Post2([FromBody] int[] userGameIds)
        {
            User user = new User();
            return user.InsertGameById(userGameIds[0], userGameIds[1]);
           
        }

        [HttpPost("UserLogin")]
        public IActionResult UserLogin([FromBody] string[] userDetails)
        {
            User user=new User();
            User loggedUser = user.Login(userDetails);

            if (loggedUser == null)
            {
                return NotFound();
            }

            return Ok(new { message = "Login successful", name = loggedUser.Name, id=loggedUser.Id});


        }

        [HttpPut("{id}")]
        public int Put(int id, [FromBody] User updatedUser)
        {
            User user = new User();

            return user.UpdateUser(id, updatedUser);

        }


    }
}