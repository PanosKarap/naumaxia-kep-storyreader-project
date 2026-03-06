using System.Collections.Generic;
using System.Data.SQLite;

namespace StoryReader
{
    public class ManageStoryReaderDB
    {
        string connectionString = "Data source=StoriesStored.db;Version=3";
        private SQLiteConnection connection;

        public ManageStoryReaderDB()
        {
            connection = new SQLiteConnection(connectionString); // Σύνδεση με τη βάση μέσω Constructor
        }

        public void CreateTable()
        {
            connection.Open();
            string createTableSQL = "Create Table If Not Exists Story (" +
                                    "Story_Id String Primary Key, " +
                                    "Name String, " +
                                    "Author String, " +
                                    "StoryContent String, " +
                                    "StoryCategory String)";
            SQLiteCommand createCommand = new SQLiteCommand(createTableSQL, connection);
            createCommand.ExecuteNonQuery();
            connection.Close();
        }

        // Κάνει την εισαγωγή αν είναι εφικτή και επιστρέφει το ανάλογο μήνυμα
        public string Insert(string story_id, string name, string author, string storyContent, string storyCategory)
        {
            try
            {
                connection.Open();

                string insertSQL = "INSERT INTO Story(Story_Id, Name, Author, StoryContent, StoryCategory) " +
                                   "VALUES(@id, @name, @author, @story, @storyCategory)";
                SQLiteCommand insertCommand = new SQLiteCommand(insertSQL, connection);
                insertCommand.Parameters.AddWithValue("@id", story_id);
                insertCommand.Parameters.AddWithValue("@name", name);
                insertCommand.Parameters.AddWithValue("@author", author);
                insertCommand.Parameters.AddWithValue("@story", storyContent);
                insertCommand.Parameters.AddWithValue("@storyCategory", storyCategory);
                insertCommand.ExecuteNonQuery();

                return "Η ιστορία αποθηκεύτηκε επιτυχώς!";
            }
            catch (SQLiteException ex)
            {
                if (ex.ErrorCode == (int)SQLiteErrorCode.Constraint)
                {
                    return "Η ιστορία με ID: " + story_id + " είναι ήδη αποθηκευμένη!";
                }
                else throw;
            }
            finally
            {
                connection.Close();
            }
        }

        public void ClearTable()
        {
            connection.Open();
            string clearSQL = "Delete From Story";
            SQLiteCommand clearCommand = new SQLiteCommand(clearSQL, connection);
            clearCommand.ExecuteNonQuery();
            connection.Close();
        }

        // Επιστρέφει λίστα με όλες τις κατηγορίες που είναι διαθέσιμες στη βάση
        public List<string> Categories()
        {
            connection.Open();
            List<string> categories = new List<string>();
            string selectSQL = "Select StoryCategory From Story";

            SQLiteCommand selectCommand = new SQLiteCommand(selectSQL, connection);
            SQLiteDataReader reader = selectCommand.ExecuteReader();
            while (reader.Read())
            {
                // Για να μην μπορεί να μπει η ίδια κατηγορία πάνω από μία φορά στο Combobox, αν η κατηγορία υπάρχει ήδη τότε αγνοείται
                if (!categories.Contains(reader.GetString(0)))
                {
                    categories.Add(reader.GetString(0));
                }
            }

            reader.Close();
            connection.Close();
            return categories;
        }

        // Επιστρέφει λίστα με τα ονόματα όλων των ιστοριών που υπάρχουν στη βάση από μία συγκεκριμένη κατηγορία
        public List<string> StoriesFromCategory(string category)
        {
            connection.Open();
            List<string> stories = new List<string>();
            string selectSQL = "Select Name From Story Where StoryCategory = @storyCategory";

            SQLiteCommand selectCommand = new SQLiteCommand(selectSQL, connection);
            selectCommand.Parameters.AddWithValue("@storyCategory", category);
            selectCommand.ExecuteNonQuery();
            SQLiteDataReader reader = selectCommand.ExecuteReader();
            while (reader.Read())
            {
                // Εδώ δεν χρειάζεται κάποιος έλεγχος όπως με τις κατηγορίες, γιατί κάθε ιστορία έχει διαφορετικό όνομα
                stories.Add(reader.GetString(0));
            }

            reader.Close();
            connection.Close();
            return stories;
        }

        // Επιστρέφει πίνακα με όλα τα στοιχεία της ιστορίας που έχει επιλεχθεί με βάση το όνομα
        public string[] StoryInfo(string storyName)
        {
            string[] storyInfo = new string[4];
            connection.Open();
            string selectSQL = "Select * From Story Where Name = @storyName";

            SQLiteCommand selectCommand = new SQLiteCommand(selectSQL, connection);
            selectCommand.Parameters.AddWithValue("@storyName", storyName);
            selectCommand.ExecuteNonQuery();
            SQLiteDataReader reader = selectCommand.ExecuteReader();
            while (reader.Read())
            {
                storyInfo[0] = reader.GetString(0);
                storyInfo[1] = reader.GetString(1);
                storyInfo[2] = reader.GetString(2);
                storyInfo[3] = reader.GetString(3);
            }

            reader.Close();
            connection.Close();
            return storyInfo;
        }
    }
}
