using System;
using System.Windows.Forms;

namespace StoryReader
{
    public partial class CategorySave : Form
    {
        public string categoryName { get; private set; } // Για επιστροφή κατηγορίας στη φόρμα StoryReaderForm
        public CategorySave()
        {
            InitializeComponent();
        }

        private void save_button_Click(object sender, EventArgs e)
        {
            bool sameCategoryFound = false;
            {
                if (!string.IsNullOrEmpty(newCategory_textBox.Text))
                {
                    categoryName = newCategory_textBox.Text;

                    // Επαλήθευση ώστε ο χρήστης να μην μπορεί να προσθέσει κατηγορία που προϋπάρχει στο Combobox
                    foreach (var item in categories_comboBox.Items)
                    {
                        if (categoryName == item.ToString()) 
                        { 
                            sameCategoryFound = true;
                            MessageBox.Show("Υπάρχει ήδη η συγκεκριμένη κατηγορία!"); 
                        }
                    }
                    if (!sameCategoryFound) { this.Close(); }
                }
                else
                {
                    categoryName = categories_comboBox.Text;
                    this.Close();
                }
            }
        }
    }
}
