using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml.Linq;

namespace boardgamedesktop
{
    internal class Database
    {
        private const string ConnectionString = "Server=localhost; Database=boardgamesdb; Uid=root; Pwd=;";
        public static List<BoardGame> GetBoardGames()
        {
            var boardgames = new List<BoardGame>();
            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "SELECT * FROM boardgames";
                using (var cmd = new MySqlCommand(query, conn))
                using(var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32("id");
                        string name = reader.GetString("name");
                        string category = reader.GetString("category");
                        int players = reader.GetInt32("players");

                        boardgames.Add(new BoardGame(id, name, category, players));
                    }

                }

            }
            return boardgames;
        }
        public static void AddBoardgames(string name, string category, int players)
        {
            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "INSERT INTO boardgames (name, category, players) VALUES (@name, @category, @players)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@category", category);
                    cmd.Parameters.AddWithValue("@players", players);
                    cmd.ExecuteNonQuery();
                }
                
            }

        }

        public static List<string> GetCategories()
        {
            List<string> categories = new List<string>();

            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT category from boardgames";
                using(var cmd = new MySqlCommand(query, conn)) 
                using(var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(reader.GetString("category"));
                    }
                }
                

            }
            return categories;
        }
    }
}
