using System;
using System.Windows.Forms;

namespace OmadikhErgasia
{
    public partial class Delete : Form
    {
        ManageKepDB db = new ManageKepDB(); // Αντικείμενο για να αποκτήσουμε πρόσβαση στη βάση
        public Delete()
        {
            InitializeComponent();
        }

        private void delete_button_Click(object sender, EventArgs e)
        {
            int r = db.deleteDB(phoneNumber_textBox.Text, applicationType_comboBox.Text);
            if (r > 0)
            {
                MessageBox.Show("Η διαγραφή ολοκληρώθηκε!");
            }
            else
            {
                MessageBox.Show("Η  αίτηση δεν βρέθηκε!");
            }
            this.Close();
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
