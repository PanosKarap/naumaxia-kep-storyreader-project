using System;
using System.Windows.Forms;

namespace OmadikhErgasia
{
    public partial class Insert : Form
    {
        private ManageKepDB db = new ManageKepDB(); // Αντικείμενο για να αποκτήσουμε πρόσβαση στη βάση
        public Insert()
        {
            InitializeComponent();
        }

        private void Insert_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void send_button_Click(object sender, EventArgs e)
        {
            if (IsAnyBoxEmpty())
            {
                MessageBox.Show("Παρακαλώ συμπληρώστε όλα τα κενά", "Σφάλμα");
            }
            else if (db.authenticatorDB(phoneNumber_textBox.Text, applicationType_comboBox.Text, "insert"))
            {
                MessageBox.Show("Έχετε ξανακάνει την ίδια αίτηση!");
                this.Close();
            }
            else
            {
                Citizen citizen = new Citizen(fullName_textBox.Text, email_textBox.Text, phoneNumber_textBox.Text,
                    DateTime.Parse(birthDate_dateTimePicker.Text), applicationType_comboBox.Text, homeAddress_textBox.Text, DateTime.Now);

                db.insertDB(fullName_textBox.Text, email_textBox.Text, phoneNumber_textBox.Text,
                    DateTime.Parse(birthDate_dateTimePicker.Text), applicationType_comboBox.Text, homeAddress_textBox.Text, DateTime.Now);

                MessageBox.Show(citizen.ToString() + "\n\nΗ αίτηση υποβλήθηκε!", "Επισκόπηση στοιχείων");
                this.Close();
            }
        }

        private void phoneNumber_textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b') // Έλεγχος για να επιτραπεί μόνο είσοδος σε αριθμούς και το backspace
            {
                e.Handled = true;
            }
        }

        private void fullName_textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))   // Έλεγχος για να μην επιτραπεί είσοδος σε αριθμούς
            {
                e.Handled = true;
            }
        }

        // Έλεγχος για αποφυγή κενών πεδίων
        private bool IsAnyBoxEmpty()
        {
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                {
                    if (string.IsNullOrWhiteSpace(((TextBox)control).Text))
                    {
                        return true;
                    }
                } else if (control is ComboBox)
                {
                    if (string.IsNullOrEmpty(((ComboBox)control).Text))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
