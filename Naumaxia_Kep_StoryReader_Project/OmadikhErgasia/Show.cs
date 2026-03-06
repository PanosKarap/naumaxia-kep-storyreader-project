using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OmadikhErgasia
{
    public partial class Show : Form
    {
        private ManageKepDB db = new ManageKepDB(); // Αντικείμενο για να αποκτήσουμε πρόσβαση στη βάση
        public Show()
        {
            InitializeComponent();
            applications_richTextBox.SelectionAlignment = HorizontalAlignment.Center; // Κεντράρισμα πληροφοριών στο Richtextbox
        }

        private void Show_Load(object sender, EventArgs e)
        {
            showAll(sender, e);
        }

        private void showAll_button_Click(object sender, EventArgs e)
        {
            showAll(sender,e);
        }

        // Προβολή όλων
        private void showAll(object sender, EventArgs e)
        {
            applications_richTextBox.Clear();
            try
            {
                List<Citizen> citizens = db.getAllCitizens(); // Λίστα με τα στοιχεία κάθε αίτησης όλων των πολιτών

                foreach (Citizen citizen in citizens)
                {
                    applications_richTextBox.AppendText(citizen + Environment.NewLine + Environment.NewLine); // Εμφάνιση στοιχείων
                }
            }
            catch
            {
                MessageBox.Show("Σφάλμα κατά τη φόρτωση των αιτήσεων των πολιτών", "Σφάλμα"); // Περίπτωση σφάλματος
            }
        }

        // Προβολή συγκεκριμένου
        private void search_button_Click(object sender, EventArgs e)
        {
            if (!(phoneNumber_textBox.Text == ""))
            {
                applications_richTextBox.Clear();
            }
            try
            {
                List<Citizen> citizens = db.getSpecificCitizen(phoneNumber_textBox.Text); // Λίστα με τα στοιχεία κάθε αίτησης του συγκεκριμένου πολίτη

                foreach (Citizen citizen in citizens)
                {
                    applications_richTextBox.AppendText(citizen + Environment.NewLine + Environment.NewLine); // Εμφάνιση στοιχείων
                }
            }
            catch
            {
                MessageBox.Show("Σφάλμα κατά τη φόρτωση των αιτήσεων των πολιτών", "Σφάλμα"); // Περίπτωση σφάλματος
            }
            phoneNumber_textBox.Clear();
        }

        private void export_button_Click(object sender, EventArgs e)
        {
            applications_richTextBox.SaveFile("Citizen Information.txt", RichTextBoxStreamType.PlainText);
            MessageBox.Show("Το αρχείο αποθηκεύτηκε επιτυχώς!", "Επιτυχία");
        }

        private void phoneNumber_textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b') // Έλεγχος για να επιτραπεί μόνο είσοδος σε αριθμούς και το backspace
            {
                e.Handled = true;
            }
        }
    }
}
