using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Data;

namespace OmadikhErgasia
{
    internal class ManageKepDB
    {
        string connectionString = "Data source=Kep.db;Version=3";
        private SQLiteConnection connection;

        //constructor
        public ManageKepDB()
        {
            connection = new SQLiteConnection(connectionString); // Σύνδεση με τη βάση
        }

        // Δημιουργία βάσης
        public void createDB()
        {
            connection.Open();
            String createTableSQL = "Create table if not exists Kep(" +
                "FullName Text," + "Email Text," + "Phone Text," + "BirthDate Text," + "ApplicationType Text," + "HomeAddress Text, " + "SentTime Text)";
            SQLiteCommand command = new SQLiteCommand(createTableSQL,connection);
            command.ExecuteNonQuery();
            connection.Close();
        }

        // Κάνει Insert τα στοιχεία του πολίτη στη βάση
        public void insertDB(string fullName, string email, string phone, DateTime birthDate, string applicationType, string homeAddress, DateTime sentTime)
        {
            connection.Open();
            String insertSQL = "Insert into Kep(FullName,Email,Phone,BirthDate,ApplicationType,HomeAddress,SentTime) " +
                "values(@fullName,@email,@phone,@birthDate,@applicationType,@homeAddress,@sentTime)";
            SQLiteCommand insertCommand = new SQLiteCommand(insertSQL,connection);
            insertCommand.Parameters.AddWithValue("@fullName", fullName);
            insertCommand.Parameters.AddWithValue("@email", email);
            insertCommand.Parameters.AddWithValue("@phone", phone);
            insertCommand.Parameters.AddWithValue("@birthDate", birthDate.ToString("yyyy-MM-dd"));
            insertCommand.Parameters.AddWithValue("@applicationType", applicationType);
            insertCommand.Parameters.AddWithValue("@homeAddress", homeAddress);
            insertCommand.Parameters.AddWithValue("@sentTime", sentTime.ToString("yyyy-MM-dd HH:mm:ss"));
            insertCommand.ExecuteNonQuery();
            connection.Close();
        }

        // Βρίσκει τη σειρά του table όπου υπάρχουν όλα τα στοιχεία του συγκεκριμένου πολίτη με βάση τον αριθμό
        //τηλεφώνου του και το είδος της αίτησης του. Έπειτα αποθηκεύει όλα του τα στοιχεία σε ένα πίνακα και τα επιστρέφει στη φόρμα Edit προκειμένου να κάνει τις απαραίτητες αλλαγές
        public string[] loadDB(string phone, string applicationType) 
        {
            connection.Open();
            string[] citizenInfo = new string[7];
            string selectSQL = "SELECT * FROM Kep WHERE Phone = @phone AND ApplicationType = @applicationType";
            SQLiteCommand selectCommand = new SQLiteCommand(selectSQL, connection);
            selectCommand.Parameters.AddWithValue("@phone", phone);
            selectCommand.Parameters.AddWithValue("@applicationType", applicationType);
            SQLiteDataReader reader = selectCommand.ExecuteReader();
            if (reader.Read())
            {
                citizenInfo[0] = reader.GetString(0);
                citizenInfo[1] = reader.GetString(1);
                citizenInfo[2] = reader.GetString(2);
                citizenInfo[3] = reader.GetString(3);
                citizenInfo[4] = reader.GetString(4);
                citizenInfo[5] = reader.GetString(5);
                citizenInfo[6] = reader.GetString(6);
            }
            reader.Close();
            connection.Close();
            return citizenInfo;
        }

        // Κάνει τροποποίηση στοιχείων αν επιτρέπεται και επιστρέψει string που ενημερώνει για την επιτυχία ή όχι της αλλάγής
        public string updateDB(string fullName, string email, string phone, DateTime birthDate, string applicationType, string homeAddress, DateTime sentTime, string newPhone, string newApplicationType)
        {
            connection.Open();

            string updateSQL = "Update Kep Set Fullname = @fullName, Email = @email, Phone = @newPhone, BirthDate = @birthDate, ApplicationType = @newApplicationType," +
                " HomeAddress = @homeAddress, SentTime = @sentTime Where Phone = @phone And ApplicationType = @applicationType";
            SQLiteCommand updateCommand = new SQLiteCommand(updateSQL, connection);

            // Εντοπίζουμε το Row του Table με βάση τις παλίες τιμές των phone και applicationType
            updateCommand.Parameters.AddWithValue("@phone", phone);
            updateCommand.Parameters.AddWithValue("@applicationType", applicationType);

            string c;

            // Ουσιαστικά δεν επιτρέπουμε σε κάποιον να κάνει τροποποίηση και να βάλει το ίδιο τηλέφωνο και
            // τύπο αίτησης με άλλον (εκτός αν θέλει με τον εαυτό του)


            if (phone == newPhone && applicationType == newApplicationType) // Αυτό θα εκτελεστεί άμα ο χρήστης δεν έκανε αλλαγή σε τηλέφωνο και τύπο αίτησης. Άρα του επιτρέπουμε
                                                                            // κανονικά να κάνει όποια αλλαγή θέλει στα υπόλοιπα στοιχεία της αίτησης. Εμποδίζουμε τον authenticatorDB
                                                                            // να εντοπίσει τα ίδια στοιχεία και με πριν την αλλαγή και να σταματήσει τη τροποποίηση.
            {
                // Ενημερώνουμε όλες τις τιμές
                updateCommand.Parameters.AddWithValue("@fullName", fullName);
                updateCommand.Parameters.AddWithValue("@email", email);
                updateCommand.Parameters.AddWithValue("@newPhone", newPhone);
                updateCommand.Parameters.AddWithValue("@birthDate", birthDate.ToString("yyyy-MM-dd"));
                updateCommand.Parameters.AddWithValue("@newApplicationType", newApplicationType);
                updateCommand.Parameters.AddWithValue("@homeAddress", homeAddress);
                updateCommand.Parameters.AddWithValue("@sentTime", sentTime.ToString("yyyy-MM-dd HH:mm:ss"));
                updateCommand.ExecuteNonQuery();
                c = "Case1";
            }
            else if (authenticatorDB(newPhone, newApplicationType, "update")) // Θα εκτελεστεί άμα ο χρήστης έκανε αλλαγές σε τηλέφωνο και τύπο και είναι και τα δυό ίδια με κάποια
                                                                    // ήδη υπεβλημμένη αίτηση αλλά όχι την ίδια.
            {
                c = "Case2";
            }
            else
            {
                // Ενημερώνουμε όλες τις τιμές
                updateCommand.Parameters.AddWithValue("@fullName", fullName);
                updateCommand.Parameters.AddWithValue("@email", email);
                updateCommand.Parameters.AddWithValue("@newPhone", newPhone);
                updateCommand.Parameters.AddWithValue("@birthDate", birthDate.ToString("yyyy-MM-dd"));
                updateCommand.Parameters.AddWithValue("@newApplicationType", newApplicationType);
                updateCommand.Parameters.AddWithValue("@homeAddress", homeAddress);
                updateCommand.Parameters.AddWithValue("@sentTime", sentTime.ToString("yyyy-MM-dd HH:mm:ss"));
                updateCommand.ExecuteNonQuery();
                c = "Case3";
            }
                connection.Close();
            return c;
        }

        // Κάνει διαγραφή πολίτη αν βρεθεί και ανάλογα επιστρέφει τον αριθμό των γραμμών που διαγράφτηκαν
        public int deleteDB(string phone, string applicationType)
        {
            connection.Open();
            string deleteSQL = "Delete From Kep Where Phone = @phone And ApplicationType = @applicationType";

            SQLiteCommand deleteCommand = new SQLiteCommand(deleteSQL, connection);
            
            deleteCommand.Parameters.AddWithValue("@phone", phone);
            deleteCommand.Parameters.AddWithValue("@applicationType", applicationType);
            
            int r = deleteCommand.ExecuteNonQuery();
            connection.Close();
            return r;
        }

        // Κάθε αίτηση με συγκριμένο τηλέφωνο και τύπο θεωρείται μοναδική και δεν μπορεί να δημιουργηθεί
        // νέα με αυτά τα δύο στοιχεία ίδια. Ένας αριθμός τηλεφώνου, όμως, μπορεί να δημιουργήσει διαφορετικούς τύπους
        // αιτήσεων,  όπως και μία αίτηση μπορεί να δημιουργηθεί από διάφορα τηλέφωνα. Άρα ο αριθμός τηλεφώνου σε
        // συνδυασμό με τον τύπο αίτησης καθορίζει την μοναδικότητα του κάθε χρήστη.
        public bool authenticatorDB(string phone, string applicationType, string operation)
        {
            if (operation == "insert" || operation == "preEdit") // Το έβαλα γιατί όταν γινόταν κλήση εντός της updateDB, υπήρχε conflict με τα connections
            {
                connection.Open();
            }
            string selectSQL = "Select FullName, Email, Phone, BirthDate, ApplicationType, HomeAddress, SentTime From Kep";
            bool c = false;
            SQLiteCommand selectCommand = new SQLiteCommand(selectSQL, connection);
            SQLiteDataReader reader = selectCommand.ExecuteReader();
            while (reader.Read())
            {
                if (reader.GetString(2) == phone && reader.GetString(4) == applicationType)
                {
                    c = true;
                }
            }
            reader.Close();
            if (operation == "insert" || operation == "preEdit")
            {
                connection.Close();
            }
            return c;
        }

        // Λίστα τύπου Citizen που επιστρέφει όλους τους Citizens για προβολή
        public List<Citizen> getAllCitizens()
        {
            connection.Open();
            List<Citizen> citizens = new List<Citizen>(); // Λίστα με όλους τους Citizens
            string selectSQL = "Select FullName, Email, Phone, BirthDate, ApplicationType, HomeAddress, SentTime From Kep";

            SQLiteCommand selectCommand = new SQLiteCommand(selectSQL, connection);
            SQLiteDataReader reader = selectCommand.ExecuteReader();
            while (reader.Read())
            {
                Citizen citizen = new Citizen(reader.GetString(0),reader.GetString(1), reader.GetString(2), 
                    DateTime.Parse(reader.GetString(3)), reader.GetString(4), reader.GetString(5), DateTime.Parse(reader.GetString(6)));
                citizens.Add(citizen);
            }
            reader.Close();
            connection.Close();
            return citizens;
        }

        // Λίστα τύπου Citizen που επιστρέφει όλους τους Citizens με τον ίδιο αριθμό τηλεφώνου για προβολή
        public List<Citizen> getSpecificCitizen(string phoneNumber)
        {
            connection.Open();
            List<Citizen> citizens = new List<Citizen>(); // Λίστα με Citizens που περιέχει τα στοιχεία του συγκεκριμένου πολίτη με βάση τον αριθμό τηλεφώνου
            string selectSQL = "Select FullName, Email, Phone, BirthDate, ApplicationType, HomeAddress, SentTime From Kep";

            SQLiteCommand selectCommand = new SQLiteCommand(selectSQL, connection);
            SQLiteDataReader reader = selectCommand.ExecuteReader();

            while (reader.Read())
            {
                if ((string)reader.GetString(2) == phoneNumber)
                {
                    Citizen citizen = new Citizen(reader.GetString(0), reader.GetString(1), reader.GetString(2),
                    DateTime.Parse(reader.GetString(3)), reader.GetString(4), reader.GetString(5), DateTime.Parse(reader.GetString(6)));
                    citizens.Add(citizen);
                }
            }
            reader.Close();
            connection.Close();
            return citizens;
        }
    }
}