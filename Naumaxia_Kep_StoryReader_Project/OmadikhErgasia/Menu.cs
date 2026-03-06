using StoryReader;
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

namespace OmadikhErgasia
{
    public partial class Menu : Form
    {

        public Menu()
        {
            InitializeComponent();
        }

        private void naumaxia_button_Click(object sender, EventArgs e)
        {
            Naumaxia_Menu naumaxia = new Naumaxia_Menu();
            naumaxia.ShowDialog();
        }

        private void kep_button_Click(object sender, EventArgs e)
        {
            Kep_Menu kep = new Kep_Menu();
            kep.ShowDialog();
        }

        private void paramuthia_button_Click(object sender, EventArgs e)
        {
            StoryReaderForm paramuthia = new StoryReaderForm();
            paramuthia.ShowDialog();
        }

        private void creators_button_Click(object sender, EventArgs e)
        {
            if (creators_label.Text == "") creators_label.Text = "Καραπαναγιώτης Ματζαβίνος Ραβδάς"; else creators_label.Text = "";
        }
    }
}
