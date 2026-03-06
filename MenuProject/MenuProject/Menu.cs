using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MenuProject
{
    public partial class Menu : Form
    {

        public Menu()
        {
            InitializeComponent();
        }

        private void naumaxia_button_Click(object sender, EventArgs e)
        {
            //Naumaxia naumaxia = new Naumaxia();
            //naumaxia.ShowDialog();
        }

        private void kep_button_Click(object sender, EventArgs e)
        {
            //Kep kep = new Kep();
            //kep.ShowDialog();
        }

        private void paramuthia_button_Click(object sender, EventArgs e)
        {
            //Paramuthia paramuthia = new Paramuthia();
            //paramuthia.ShowDialog();
        }

        private void creators_button_Click(object sender, EventArgs e)
        {
            if (creators_label.Text == "") creators_label.Text = "Καραπαναγιώτης Ματζαβίνος Ραβδάς"; else creators_label.Text = "";
        }
    }
}
