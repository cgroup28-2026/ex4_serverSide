using EX1.BL;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EX1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        // GET: api/<GamesController>
        [HttpGet]
        public IEnumerable<Game> Get()
        {
            Game game = new Game();
            return game.Read();

        }

        [HttpGet("GetByName")]
        public IEnumerable<Game> Get2(string gameName)
        {
            Game game = new Game();
            return game.GetByName(gameName);

        }

        [HttpGet("GetAllTags")]
        public IEnumerable<string> Get3()
        {
            Game game = new Game();
            return game.GetTags();

        }


        [HttpGet("GetByTags/{tags}")]
        public IEnumerable<Game> Get4(string tags)
        {
            string[] taglist = tags.Split(',');

            Game game = new Game();

            return game.GetByTags(taglist);

        }



        // POST api/<GamesController>
        [HttpPost]
        public int Post([FromBody] Game game)
        {
            return game.Insert(game);

        }
        [HttpPost("PostJsonToDB")]
        public int Post2([FromBody] Game[] Allgames)
        {
            Game game = new Game();
            return game.InsertGamesFromJson(Allgames);

        }

        [HttpDelete]
        public int Delete([FromBody] int[] deleteGameDetails)
        {
            Game game = new Game();
            return game.Delete(deleteGameDetails[0], deleteGameDetails[1]);
        }


        [HttpPut("{id}")]
        public int Put(int id, [FromBody] Game updatedGame)
        {
            Game game = new Game();
            return game.UpdateGame(id, updatedGame);

        }

        [HttpPut("UpdatePrice/{id}")]
        public int UpdatePrice(int id, [FromBody] int price)
        {
            Game game = new Game();
            return game.UpdateGamePrice(id, price);
        }
    }
}
