using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmadikhErgasia
{
    internal class ManageNaumaxiaDB
    {
        string connectionString = "Data source=Naumaxia.db;Version=3";
        private SQLiteConnection connection;

        //constructor
        public ManageNaumaxiaDB()
        {
            connection = new SQLiteConnection(connectionString); // Σύνδεση με τη βάση
        }

        // Δημιουργία βάσης
        public void createDB()
        {
            connection.Open();
            String createTableSQL = "Create table if not exists Naumaxia(" +
                "Name Text," + "Result Text," + "Total_Time Integer," + "Total_Moves Integer)";
            SQLiteCommand command = new SQLiteCommand(createTableSQL, connection);
            command.ExecuteNonQuery();
            connection.Close();
        }

        // Κάνει Insert τα στοιχεία του πολίτη στη βάση
        public void insertDB(string name, string result, int totalTime, int totalMoves)
        {
            connection.Open();
            String insertSQL = "Insert into Naumaxia(Name,Result,Total_Time,Total_Moves) " +
                "values(@name,@result,@totalTime,@totalMoves)";
            SQLiteCommand insertCommand = new SQLiteCommand(insertSQL, connection);
            insertCommand.Parameters.AddWithValue("@name", name);
            insertCommand.Parameters.AddWithValue("@result", result);
            insertCommand.Parameters.AddWithValue("@totalTime", totalTime);
            insertCommand.Parameters.AddWithValue("@totalMoves", totalMoves);
            insertCommand.ExecuteNonQuery();
            connection.Close();
        }

        // Λίστα τύπου Player που επιστρέφει όλους τους players για προβολή
        public List<Player> getAllPlayers()
        {
            connection.Open();
            List<Player> players = new List<Player>(); // Λίστα με όλους τους Players
            string selectSQL = "Select Name, Result, Total_Time, Total_Moves From Naumaxia";

            SQLiteCommand selectCommand = new SQLiteCommand(selectSQL, connection);
            SQLiteDataReader reader = selectCommand.ExecuteReader();
            while (reader.Read())
            {
                Player player = new Player(reader.GetString(0), reader.GetString(1), reader.GetInt16(2), reader.GetInt16(3));
                players.Add(player);
            }
            reader.Close();
            connection.Close();
            return players;
        }

        public List<Player> getSpecificPlayer(string name)
        {
            connection.Open();
            List<Player> players = new List<Player>(); // Λίστα με Player που περιέχει τα στατιστικά του συγκεκριμένου player με βάση το όνομα του
            string selectSQL = "Select Name, Result, Total_Time, Total_Moves From Naumaxia";

            SQLiteCommand selectCommand = new SQLiteCommand(selectSQL, connection);
            SQLiteDataReader reader = selectCommand.ExecuteReader();

            while (reader.Read())
            {
                if (reader.GetString(0) == name)
                {
                    Player player = new Player(reader.GetString(0), reader.GetString(1), reader.GetInt16(2), reader.GetInt16(3));
                    players.Add(player);
                }
            }
            reader.Close();
            connection.Close();
            return players;
        }

        public int getAllWins() // Επιστρέφει το σύνολο των νικών από όλους τους παίκτες
        {
            connection.Open();
            int wins = 0;
            string selectSQL = "Select Result From Naumaxia";
            SQLiteCommand selectCommand = new SQLiteCommand(selectSQL, connection);
            SQLiteDataReader reader = selectCommand.ExecuteReader();

            while (reader.Read())
            {
                if (reader.GetString(0) == "Νίκη")
                {
                    wins++;
                }
            }
            reader.Close();
            connection.Close();
            return wins;
        }

        public int getSpecificWins(string name) // Επιστρέφει το σύνολο των νικών από ένα συγκεκριμένο παίκτη
        {
            connection.Open();
            int wins = 0;
            string selectSQL = "Select Result From Naumaxia Where Name = @name";
            SQLiteCommand selectCommand = new SQLiteCommand(selectSQL, connection);
            selectCommand.Parameters.AddWithValue("@name", name);

            SQLiteDataReader reader = selectCommand.ExecuteReader();
            while (reader.Read())
            {
                if (reader.GetString(0) == "Νίκη")
                {
                    wins++;
                }
            }
            reader.Close();
            connection.Close();
            return wins;
        }
    }
}
