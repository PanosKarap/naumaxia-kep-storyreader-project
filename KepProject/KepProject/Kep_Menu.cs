using System;
using System.Windows.Forms;

namespace KepProject
{
    public partial class Kep_Menu : Form
    {
        ManageDB db = new ManageDB(); // Αντικείμενο για να αποκτήσουμε πρόσβαση στη βάση
        public Kep_Menu()
        {
            InitializeComponent();
        }

        private void Kep_Load(object sender, EventArgs e)
        {
            // Φόρτωμα Database και δημιουργία του αν δεν υπάρχει
            db.createDB();
        }

        private void insert_button_Click(object sender, EventArgs e)
        {
            Insert insert = new Insert();
            insert.ShowDialog();
        }

        private void show_button_Click(object sender, EventArgs e)
        {
            Show show = new Show();
            show.ShowDialog();
        }

        private void delete_button_Click(object sender, EventArgs e)
        {
            Delete delete = new Delete();
            delete.ShowDialog();
        }

        private void edit_button_Click(object sender, EventArgs e)
        {
            preEdit preEdit = new preEdit();
            preEdit.ShowDialog();
        }
    }
}