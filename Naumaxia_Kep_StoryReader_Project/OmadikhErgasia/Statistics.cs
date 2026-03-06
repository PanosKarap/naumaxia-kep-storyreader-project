using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OmadikhErgasia
{
    public partial class Statistics : Form
    {
        ManageNaumaxiaDB manageDB = new ManageNaumaxiaDB();
        public Statistics()
        {
            InitializeComponent();
            stats_richTextBox.SelectionAlignment = HorizontalAlignment.Center; // Κεντράρισμα πληροφοριών στο Richtextbox
        }
        private void Statistics_Load(object sender, EventArgs e)
        {
            showAll(sender, e);
        }

        private void showAll_button_Click(object sender, EventArgs e)
        {
            showAll(sender,e);
        }

        private void search_button_Click(object sender, EventArgs e)
        {
            stats_richTextBox.Clear();
            try
            {
                List<Player> players = manageDB.getSpecificPlayer(playerName_textBox.Text); // Λίστα με τα στατιστικά κάθε προσπάθειας του συγκεκριμένου παίκτη

                foreach (Player player in players)
                {
                    stats_richTextBox.AppendText(player + Environment.NewLine + Environment.NewLine); // Εμφάνιση στατιστικών
                }
            }
            catch
            {
                MessageBox.Show("Σφάλμα κατά τη φόρτωση των αιτήσεων των πολιτών", "Σφάλμα"); // Περίπτωση σφάλματος
            }
            int winNumber = manageDB.getSpecificWins(playerName_textBox.Text);
            totalWins_label.Text = "ΣΥΝΟΛΟ ΝΙΚΩΝ: " + winNumber;
            playerName_textBox.Clear();
        }

        // Προβολή όλων
        private void showAll(object sender, EventArgs e)
        {
            stats_richTextBox.Clear();
            try
            {
                List<Player> players = manageDB.getAllPlayers(); // Λίστα με τα στοιχεία κάθε προσπάθειας όλων των παικτών

                foreach (Player player in players)
                {
                    stats_richTextBox.AppendText(player + Environment.NewLine + Environment.NewLine); // Εμφάνιση στοιχείων
                }
            }
            catch
            {
                MessageBox.Show("Σφάλμα κατά τη φόρτωση των αιτήσεων των παικτών", "Σφάλμα"); // Περίπτωση σφάλματος
            }
            int winNumber = manageDB.getAllWins();
            totalWins_label.Text = "ΣΥΝΟΛΟ ΝΙΚΩΝ: " + winNumber;
        }

    }
}
