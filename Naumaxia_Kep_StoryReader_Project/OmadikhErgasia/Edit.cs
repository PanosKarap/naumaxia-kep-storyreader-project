using System;
using System.Windows.Forms;

namespace OmadikhErgasia
{
    public partial class Edit : Form
    {
        private ManageKepDB db = new ManageKepDB(); // Αντικείμενο για να αποκτήσουμε πρόσβαση στη βάση

        private string phone;
        private string applicationType;

        private string[] citizenInfo;

        public Edit(string phone, string applicationType)
        {
            InitializeComponent();

            // Αποκτάμε πρόσβαση στα δύο στοιχεία που μας έστειλε η φόρμα preEdit
            this.phone = phone;
            this.applicationType = applicationType;
        }

        private void Edit_Load(object sender, EventArgs e)
        {
            citizenInfo = db.loadDB(phone, applicationType);
            fullName_textBox.Text = citizenInfo[0];
            email_textBox.Text = citizenInfo[1];
            phoneNumber_textBox.Text = citizenInfo[2];
            birthDate_dateTimePicker.Text = citizenInfo[3];
            applicationType_comboBox.Text = citizenInfo[4];
            homeAddress_textBox.Text = citizenInfo[5];
        }

        private void edit_button_Click(object sender, EventArgs e)
        {
            if (IsAnyBoxEmpty())
            {
                MessageBox.Show("Παρακαλώ συμπληρώστε όλα τα κενά", "Σφάλμα");
            }
            else 
            {
                string caseNumber = db.updateDB(fullName_textBox.Text, email_textBox.Text, phone, DateTime.Parse(birthDate_dateTimePicker.Text),
                    applicationType, homeAddress_textBox.Text, DateTime.Now, phoneNumber_textBox.Text, applicationType_comboBox.Text);

                if (caseNumber == "Case1")
                {
                    MessageBox.Show("Η τροποποίηση ολοκληρώθηκε!");
                }
                else if (caseNumber == "Case2")
                {
                    MessageBox.Show("Η αίτηση αυτή υπάρχει ήδη!");
                }
                else
                {
                    MessageBox.Show("Η τροποποίηση ολοκληρώθηκε!");
                }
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
                }
                else if (control is ComboBox)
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
