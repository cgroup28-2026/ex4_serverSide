using EX1.BL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Web;


/// <summary>
/// DBServices is a class created by me to provides some DataBase Services
/// </summary>
public class DBservices
{

    public DBservices()
    {

    }

    //--------------------------------------------------------------------------------------------------
    // This method creates a connection to the database according to the connectionString name in the web.config 
    //--------------------------------------------------------------------------------------------------
    public SqlConnection connect(String conString)
    {

        // read the connection string from the configuration file
        IConfigurationRoot configuration = new ConfigurationBuilder()
        .AddJsonFile("appsettings.json").Build();
        string cStr = configuration.GetConnectionString(conString);
        SqlConnection con = new SqlConnection(cStr);
        con.Open();
        return con;
    }


    // --------------------------------------------------------------------------------------------------
    //                                      Users Section
    // --------------------------------------------------------------------------------------------------




    //--------------------------------------------------------------------------------------------------
    // This method inserts a user to the users table 
    //--------------------------------------------------------------------------------------------------
    public int InsertUser(User user)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@Name", user.Name);
        paramDic.Add("@Email", user.Email);
        paramDic.Add("@Password", user.Password);
        paramDic.Add("@Active", user.Active);


        cmd = CreateCommandWithStoredProcedureGeneral("spPostUsers", con, paramDic);          // create the command

        try
        {
            int numEffected = cmd.ExecuteNonQuery(); // execute the command
            return numEffected;
        }
        catch (Exception ex)
        {
            // write to log
            return -1;
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }




    //--------------------------------------------------------------------------------------------------
    // This method Reads all users from the users table 
    //--------------------------------------------------------------------------------------------------
    public List<User> ReadUsers()
    {

        SqlConnection con;
        SqlCommand cmd;
        List<User> users = new List<User>();


        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }


        cmd = CreateCommandWithStoredProcedureGeneral("spGetUsers", con, null);  // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);


        try
        {

            while (dataReader.Read())
            {
                User user = new User();
                user.Id = Convert.ToInt32(dataReader["Id"]);
                user.Name = dataReader["Name"].ToString();
                user.Email  = dataReader["Email"].ToString();
                user.Password = dataReader["Password"].ToString();
                user.Active = true;
                users.Add(user);
            }

            return users;


        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }

    //--------------------------------------------------------------------------------------------------
    // This method Reads games of a specific user
    //--------------------------------------------------------------------------------------------------
    public List<Game> ReadUserGames(int userId)
    {

        SqlConnection con;
        SqlCommand cmd;
        List<Game> games = new List<Game>();
        int lastGameId = -1;
        Game currentGame = null;




        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@UserId", userId);

        cmd = CreateCommandWithStoredProcedureGeneral("spGetUserGames", con, paramDic);  // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

        try
        {

            while (dataReader.Read())
            {
                int gameId = Convert.ToInt32(dataReader["Id"]);

                if (gameId != lastGameId)
                {
                    currentGame = new Game();

                    currentGame.Id = gameId;
                    currentGame.Name = dataReader["Name"].ToString();
                    currentGame.Image = dataReader["Image"].ToString();
                    currentGame.Price = Convert.ToInt32(dataReader["Price"]);
                    currentGame.RelesaseDate = dataReader["RelesaseDate"].ToString();
                    currentGame.ReviewSummary = dataReader["ReviewSummary"].ToString();
                    currentGame.Windows = Convert.ToBoolean(dataReader["Windows"]);
                    currentGame.Mac = Convert.ToBoolean(dataReader["Mac"]);
                    currentGame.Linux = Convert.ToBoolean(dataReader["Linux"]);

                    currentGame.Tags = new List<string>();

                    games.Add(currentGame);

                    lastGameId = gameId;
                }

                if (dataReader["TagName"] != DBNull.Value)
                {
                    currentGame.Tags.Add(dataReader["TagName"].ToString());
                }
            }


            return games;


        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }

    //--------------------------------------------------------------------------------------------------
    // This method inserts game to a specific user collection (UsersGames table)
    //--------------------------------------------------------------------------------------------------
    public int InsertGameToUser(int userId,int gameId)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@UserId", userId);
        paramDic.Add("@GameId", gameId);
       


        cmd = CreateCommandWithStoredProcedureGeneral("spAddGameToUser", con, paramDic);  // create the command




        try
        {
            int numEffected = cmd.ExecuteNonQuery(); // execute the command
            return numEffected;
        }
        catch (Exception ex)
        {
            // write to log
            //throw (ex);
            return 0; 
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }







    // --------------------------------------------------------------------------------------------------
    //                                          Games Section
    // --------------------------------------------------------------------------------------------------




    //--------------------------------------------------------------------------------------------------
    // This method inserts game to the games table 
    //--------------------------------------------------------------------------------------------------
    public int InsertGame(Game game)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@Name", game.Name);
        paramDic.Add("@Image", game.Image);
        paramDic.Add("@SteamUrl", game.SteamUrl);
        paramDic.Add("@RelesaseDate", game.RelesaseDate);
        paramDic.Add("@ReviewSummary", game.ReviewSummary);
        paramDic.Add("@Price", game.Price);
        paramDic.Add("@Windows", game.Windows);
        paramDic.Add("@Mac", game.Mac);
        paramDic.Add("@Linux", game.Linux);


        cmd = CreateCommandWithStoredProcedureGeneral("spPostGames", con, paramDic);  // create the command

        


        try
            {
            //return the game tag and continue to insert tags to the tagGameTbl
            int gameId = Convert.ToInt32(cmd.ExecuteScalar());

            foreach (string tag in game.Tags)
            {
                Dictionary<string, object> paramTagDic = new Dictionary<string, object>();
                paramTagDic.Add("@GameId", gameId);
                paramTagDic.Add("@TagName", tag);
                SqlCommand tagCmd = CreateCommandWithStoredProcedureGeneral("spInsertTag", con, paramTagDic);  // create the command
                tagCmd.ExecuteNonQuery();
            }
   
            return gameId;
            }
            catch (Exception ex)
            {
            // write to log
                return -1;
            }

            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }

        }


    //--------------------------------------------------------------------------------------------------
    // This method Reads all games from the games table + adding tags from TagGame table
    //--------------------------------------------------------------------------------------------------
    public List<Game> ReadGames()
    {

        SqlConnection con;
        SqlCommand cmd;
        List<Game> games = new List<Game>();
        int lastGameId = -1;
        Game currentGame = null;



        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }


        cmd = CreateCommandWithStoredProcedureGeneral("spGetGames", con, null);  // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

        try
        {

            while (dataReader.Read())
            {
                int gameId = Convert.ToInt32(dataReader["Id"]);

                if (gameId != lastGameId)
                {
                    currentGame = new Game();
                    currentGame.Id = Convert.ToInt32(dataReader["Id"]);
                    currentGame.Name = dataReader["Name"].ToString();
                    currentGame.SteamUrl = dataReader["SteamUrl"].ToString();
                    currentGame.Image = dataReader["Image"].ToString();
                    currentGame.RelesaseDate = dataReader["RelesaseDate"].ToString();
                    currentGame.ReviewSummary = dataReader["ReviewSummary"].ToString();
                    currentGame.Price = Convert.ToInt32(dataReader["Price"]);
                    currentGame.Windows = Convert.ToBoolean(dataReader["Windows"]);
                    currentGame.Mac = Convert.ToBoolean(dataReader["Mac"]);
                    currentGame.Linux = Convert.ToBoolean(dataReader["Linux"]);


                    currentGame.Tags = new List<string>();

                    games.Add(currentGame);
                    lastGameId = gameId;
                }
                //if tagName is not empty add it to the game tag list
                if (dataReader["TagName"] != DBNull.Value)
                {
                    currentGame.Tags.Add(dataReader["TagName"].ToString());
                }

            }

            return games;


        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }


    //--------------------------------------------------------------------------------------------------
    // This method Reads games with a specific tags only
    //--------------------------------------------------------------------------------------------------
    public List<Game> GetGameByTags(string[] tagList)
    {

        SqlConnection con;
        SqlCommand cmd;
        int lastGameId = -1;
        List<Game> games = new List<Game>();
        Game currentGame = null;



        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }


        


        string ConcatenateTags = string.Join(",", tagList);

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@Tags", ConcatenateTags);


        cmd = CreateCommandWithStoredProcedureGeneral("spGetGamesByTags", con, paramDic);  // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);


        try
        {

            while (dataReader.Read())
            {
                int gameId = Convert.ToInt32(dataReader["Id"]);

                if (gameId != lastGameId)
                {
                    currentGame = new Game();
                    currentGame.Id = Convert.ToInt32(dataReader["Id"]);
                    currentGame.Name = dataReader["Name"].ToString();
                    currentGame.SteamUrl = dataReader["SteamUrl"].ToString();
                    currentGame.Image = dataReader["Image"].ToString();
                    currentGame.RelesaseDate = dataReader["RelesaseDate"].ToString();
                    currentGame.ReviewSummary = dataReader["ReviewSummary"].ToString();
                    currentGame.Price = Convert.ToInt32(dataReader["Price"]);
                    currentGame.Windows = Convert.ToBoolean(dataReader["Windows"]);
                    currentGame.Mac = Convert.ToBoolean(dataReader["Mac"]);
                    currentGame.Linux = Convert.ToBoolean(dataReader["Linux"]);


                    currentGame.Tags = new List<string>();

                    games.Add(currentGame);
                    lastGameId = gameId;
                }
                //if tagName is not empty add it to the game tag list
                if (dataReader["TagName"] != DBNull.Value)
                {
                    currentGame.Tags.Add(dataReader["TagName"].ToString());
                }

            }

            return games;

        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }



    //--------------------------------------------------------------------------------------------------
    // This method Reads all TagGame table 
    //--------------------------------------------------------------------------------------------------
    public List<string> ReadTags()
    {

        SqlConnection con;
        SqlCommand cmd;
        List<string> tags = new List<string>();


        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }


        cmd = CreateCommandWithStoredProcedureGeneral("spGetTags", con, null);  // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);


        try
        {

            while (dataReader.Read())
            {
                tags.Add(dataReader["TagName"].ToString());
            }

            return tags;


        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }


    

    //--------------------------------------------------------------------------------------------------
    // This method delete game of a specific user 
    //--------------------------------------------------------------------------------------------------
    public int DeleteGame(int userId, int gameId)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@UserId", userId);
        paramDic.Add("@GameId", gameId);



        cmd = CreateCommandWithStoredProcedureGeneral("spDeleteUserGame", con, paramDic);  // create the command




        try
        {
            int numEffected = cmd.ExecuteNonQuery(); // execute the command
            return numEffected;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }



    //--------------------------------------------------------------------------------------------------
    // This method update user details (user name or password ) 
    //--------------------------------------------------------------------------------------------------
    public int UpdateUserDetails(int userId, User updatedUser)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@UserId", userId);
        paramDic.Add("@Email", updatedUser.Email);
        paramDic.Add("@Password", updatedUser.Password);
        
           



        cmd = CreateCommandWithStoredProcedureGeneral("spUpdateUserProfile", con, paramDic);  // create the command




        try
        {
            int numEffected = cmd.ExecuteNonQuery(); // execute the command
            return numEffected;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }




    //--------------------------------------------------------------------------------------------------
    // This method update game in the games table 
    //--------------------------------------------------------------------------------------------------
    public int UpdateGameDetails(int gameId, Game updatedGame)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@Id", gameId);
        paramDic.Add("@Name", updatedGame.Name);
        paramDic.Add("@Image", updatedGame.Image);
        paramDic.Add("@SteamUrl", updatedGame.SteamUrl);
        paramDic.Add("@RelesaseDate", updatedGame.RelesaseDate);
        paramDic.Add("@ReviewSummary", updatedGame.ReviewSummary);
        paramDic.Add("@Price", updatedGame.Price);
        paramDic.Add("@Windows", updatedGame.Windows);
        paramDic.Add("@Mac", updatedGame.Mac);
        paramDic.Add("@Linux", updatedGame.Linux);


        cmd = CreateCommandWithStoredProcedureGeneral("spUpdateGame", con, paramDic);  // create the command - update game details

        Dictionary<string, object> paramDeleteTagDic = new Dictionary<string, object>();
        paramDeleteTagDic.Add("@GameId", gameId);
       
        SqlCommand deleteTagCmd = CreateCommandWithStoredProcedureGeneral("spDeleteGameTags", con, paramDeleteTagDic);  // create the command - delete tags 
        
       

        
        
        try
        {
            deleteTagCmd.ExecuteNonQuery();

            foreach (string tag in updatedGame.Tags)
            {

                Dictionary<string, object> paramTagDic = new Dictionary<string, object>();
                paramTagDic.Add("@GameId", gameId);
                paramTagDic.Add("@TagName", tag);
                SqlCommand tagCmd = CreateCommandWithStoredProcedureGeneral("spInsertTag", con, paramTagDic);  // create the command - insert updated tags
                tagCmd.ExecuteNonQuery();

            }



            int numEffected = cmd.ExecuteNonQuery(); // execute the command
            return numEffected;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }




    /*  public List<Flight> ReadFlightsFrom(String from)
      {

          SqlConnection con;
          SqlCommand cmd;
          List<Flight> students = new List<Flight>();


          try
          {
              con = connect("myProjDB"); // create the connection
          }
          catch (Exception ex)
          {
              // write to log
              throw (ex);
          }

          Dictionary<string, object> paramDic = new Dictionary<string, object>();
          paramDic.Add("@from", from);

          cmd = CreateCommandWithStoredProcedureGeneral("ReadFlightFrom", con, paramDic);  // create the command

          SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);


          try
          {

              while (dataReader.Read())
              {
                  Flight f = new Flight();
                  f.Id = Convert.ToInt32(dataReader["Id"]);
                  f.From = dataReader["From"].ToString();
                  f.To = dataReader["To"].ToString();
                  f.Price = Convert.ToDouble(dataReader["Price"]);
                  students.Add(f);
              }

              return students;


          }
          catch (Exception ex)
          {
              // write to log
              throw (ex);
          }



          finally
          {
              if (con != null)
              {
                  // close the db connection
                  con.Close();
              }
          }

      }

  */





    //--------------------------------------------------------------------------------------------------
    // This method inserts a Flight into the flights table 
    // the model CCEC - Connect, Create Command, Execute, Close
    //--------------------------------------------------------------------------------------------------
    /* public int Insert(Flight flight)
     {

         SqlConnection con;
         SqlCommand cmd;

         try
         {
             con = connect("myProjDB"); // create the connection
         }
         catch (Exception ex)
         {
             // write to log
             throw (ex);
         }

         Dictionary<string, object> paramDic = new Dictionary<string, object>();
         paramDic.Add("@From", flight.From);
         paramDic.Add("@To", flight.To);
         paramDic.Add("@Price", flight.Price);


         cmd = CreateCommandWithStoredProcedureGeneral("SP_InsertFlight26", con, paramDic);          // create the command

         try
         {
             int numEffected = cmd.ExecuteNonQuery(); // execute the command
             return numEffected;
         }
         catch (Exception ex)
         {
             // write to log
             throw (ex);
         }

         finally
         {
             if (con != null)
             {
                 // close the db connection
                 con.Close();
             }
         }

     }
 */


    /*    //--------------------------------------------------------------------------------------------------
    // This method deletes a Flight from the flights table 
    // the model CCEC - Connect, Create Command, Execute, Close
    //--------------------------------------------------------------------------------------------------
    public int DeleteFlight(int id)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@Id", id);


        cmd = CreateCommandWithStoredProcedureGeneral("SP_DeleteFlight", con, paramDic);          // create the command

        try
        {
            int numEffected = cmd.ExecuteNonQuery(); // execute the command
            return numEffected;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }
*/

    //--------------------------------------------------------------------------------------------------
    // This method update only game price in the games table 
    //--------------------------------------------------------------------------------------------------
    public int UpdateGamePrice(int gameId, int price)
    {
        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB");
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@Id", gameId);
        paramDic.Add("@Price", price);

        cmd = CreateCommandWithStoredProcedureGeneral("spUpdateGamePrice", con, paramDic);

        try
        {
            int numEffected = cmd.ExecuteNonQuery();
            return numEffected;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                con.Close();
            }
        }
    }





    //---------------------------------------------------------------------------------
    // Create the SqlCommand
    //---------------------------------------------------------------------------------
    private SqlCommand CreateCommandWithStoredProcedureGeneral(String spName, SqlConnection con, Dictionary<string, object> paramDic)
    {

        SqlCommand cmd = new SqlCommand(); // create the command object

        cmd.Connection = con;              // assign the connection to the command object

        cmd.CommandText = spName;      // can be Select, Insert, Update, Delete 

        cmd.CommandTimeout = 10;           // Time to wait for the execution' The default is 30 seconds

        cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text

        if (paramDic != null)
            foreach (KeyValuePair<string, object> param in paramDic)
            {
                cmd.Parameters.AddWithValue(param.Key, param.Value);

            }


        return cmd;
    }

    


}




