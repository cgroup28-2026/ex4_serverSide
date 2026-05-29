using Microsoft.AspNetCore.Mvc;

namespace EX1.BL
{
    public class Game
    {
        int id;
        string name;
        string steamUrl;
        string image;
        string relesaseDate;
        string reviewSummary;
        int price;
        List<string> tags;
        bool windows;
        bool mac;
        bool linux;

        

        public Game()
        {


        }

        public Game(int id, string name,string image, string steamUrl, string relesaseDate, string reviewSummary, int price,List<string> tags, bool windows, bool mac, bool linux)
        {
            Id = id;
            Name = name;
            Image=image;
            SteamUrl = steamUrl;
            RelesaseDate = relesaseDate;
            ReviewSummary = reviewSummary;
            Price = price;
            Tags = tags;
            Windows = windows;
            Mac = mac;
            Linux = linux;
        }

        public int Insert(Game game)
        {

            DBservices dbs = new DBservices();
            return dbs.InsertGame(game);
               
            
        }

        public int InsertGamesFromJson(Game[] Allgames)
        {
           
            foreach (Game game in Allgames)
            {
                game.Insert(game);

            }

            return 1;
        }



        public List<Game> Read()
        {
            DBservices dbs = new DBservices();

            return dbs.ReadGames();


        }

        public List<Game> GetByName(string gameName)
        {
            DBservices dbs = new DBservices();

            List<Game> gameList = new List<Game>();
            List<Game> resultList = new List<Game>();


            gameList = dbs.ReadGames();

            foreach (Game game in gameList)
            {
                if (game.name.Contains(gameName))
                {
                    resultList.Add(game);
                }

            }

            return resultList;

        }

        public List<string> GetTags()
        {
            DBservices dbs = new DBservices();
            return dbs.ReadTags();

        }

        public List<Game> GetByTags(string [] tagList)
        {
            DBservices dbs = new DBservices();
            return dbs.GetGameByTags(tagList);
           
        }


        public int Delete(int userId, int gameId)
        {
            DBservices dbs = new DBservices();

            return dbs.DeleteGame(userId, gameId);

        }


        public int UpdateGame(int gameId, Game updatedGame)
        {
            DBservices dbs = new DBservices();
           return  dbs.UpdateGameDetails(gameId,updatedGame);

         
        }
        public int UpdateGamePrice(int gameId, int price)
        {
            DBservices dbs = new DBservices();
            return dbs.UpdateGamePrice(gameId, price);
        }



        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Image { get => image; set => image = value; }
        public string SteamUrl { get => steamUrl; set => steamUrl = value; }
        public string RelesaseDate { get => relesaseDate; set => relesaseDate = value; }
        public string ReviewSummary { get => reviewSummary; set => reviewSummary = value; }
        public int Price { get => price; set => price = value; }
        public List<string> Tags { get => tags; set => tags = value; }
        public bool Windows { get => windows; set => windows = value; }
        public bool Mac { get => mac; set => mac = value; }
        public bool Linux { get => linux; set => linux = value; }
    }
}
