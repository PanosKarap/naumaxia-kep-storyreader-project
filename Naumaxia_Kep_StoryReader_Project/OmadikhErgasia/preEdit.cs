using System;
using System.Windows.Forms;

namespace OmadikhErgasia
{
    public partial class preEdit : Form
    {
        ManageKepDB db = new ManageKepDB(); // Αντικείμενο για να αποκτήσουμε πρόσβαση στη βάση
        public preEdit()
        {
            InitializeComponent();
        }

        private void edit_button_Click(object sender, EventArgs e)
        {
            if (db.authenticatorDB(phoneNumber_textBox.Text, applicationType_comboBox.Text, "preEdit")) // Εάν τα δύο αυτά στοιχεία αντιστοιχούν με κάποια αίτηση, τότε ανοίγει η φόρμα Edit
            {
                Edit edit = new Edit(phoneNumber_textBox.Text, applicationType_comboBox.Text);
                edit.ShowDialog();
                this.Close();
            }
            else MessageBox.Show("Η αίτηση δεν υπάρχει!");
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
