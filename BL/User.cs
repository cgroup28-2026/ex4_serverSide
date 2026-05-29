
using BCrypt.Net;
namespace EX1.BL

{
    public class User
    {
        int id;
        string name;
        string email;
        string password;
        bool active;

         


        public User()
        {

        }

        public User(int id, string name, string email, string password, bool active)
        {
            Id = id;
            Name = name;
            Email = email;
            Password = password;
            Active = active;
        }

        public int Register(User user)
        {
            DBservices dbs = new DBservices();
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            return dbs.InsertUser(user);

           
        }


        public List<User> Read()
        {
            DBservices dbs = new DBservices();

            return dbs.ReadUsers();


        }

        public List<Game> GetGamesByUserId(int userId)
        {
            DBservices dbs = new DBservices();
            return dbs.ReadUserGames(userId);


        }


        public int InsertGameById (int userId, int gameId)
        {
            DBservices dbs = new DBservices();
            return dbs.InsertGameToUser(userId, gameId);
            
        }


        public User Login(string[] userDetails)
        {
            DBservices dbs = new DBservices();
            List<User> usersList = new List<User>();
            usersList = dbs.ReadUsers();

            foreach (User user in usersList)
            {

                if (user.Email == userDetails[0] && BCrypt.Net.BCrypt.Verify(userDetails[1], user.Password))
                {
                    return user;
                }

            }
            return null;

        }


        public int UpdateUser(int id,User updatedUser)
        {
            DBservices dbs = new DBservices();
            if (updatedUser.password != null)
            {
                updatedUser.Password = BCrypt.Net.BCrypt.HashPassword(updatedUser.Password);
            }
            return dbs.UpdateUserDetails(id, updatedUser);

        }






        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Email { get => email; set => email = value; }
        public string Password { get => password; set => password = value; }
        public bool Active { get => active; set => active = value; }

    }
}
