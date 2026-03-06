using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OmadikhErgasia
{
    public partial class Naumaxia_Menu : Form
    {
        ManageNaumaxiaDB manageDB = new ManageNaumaxiaDB();
        public Naumaxia_Menu()
        {
            InitializeComponent();
            manageDB.createDB();
        }

        private void play_button_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(playerName_textBox.Text))
            {
                Gameplay gameplay = new Gameplay(playerName_textBox.Text, 0, 0);
                gameplay.ShowDialog();
            }
            else MessageBox.Show("Παρακαλώ εισάγετε όνομα παίκτη!");
        }

        private void statistics_button_Click(object sender, EventArgs e)
        {
            Statistics statistics = new Statistics();
            statistics.ShowDialog();
        }
    }
}
