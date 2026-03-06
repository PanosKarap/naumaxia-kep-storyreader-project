using StoryReader;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OmadikhErgasia
{
    public partial class CategoryLoad : Form
    {
        private ManageStoryReaderDB dbUser = new ManageStoryReaderDB();

        private static List<string> options; // Λίστα που αναλαμβάνει να γεμίζει τα Comboboxes των κατηγοριών και των ιστοριών

        public string storyId { get; set;}
        public string storyName { get; set; }
        public string storyAuthor { get; set; }
        public string storyContent { get; set; }
        public CategoryLoad()
        {
            InitializeComponent();
        }

        private void CategoryLoad_Load(object sender, EventArgs e)
        {
            options = dbUser.Categories();

            // Γεμίζουμε το Combobox των κατηγοριών με τις κατηγορίες που λαμβάνουμε από την βάση
            foreach (string category in options)
            {
                categories_comboBox.Items.Add(category);
            }
            options.Clear();
        }

        private void categories_comboBox_TextChanged(object sender, EventArgs e)
        {
            // Για να μην γίνονται stack οι ιστορίες όταν ο χρήστης αλλάζει κατηγορία
            if (stories_comboBox.Items.Count > 0)
            {
                stories_comboBox.Items.Clear();
            }

            // Γεμίζουμε το Combobox των ιστοριών με τις ιστορίες που λαμβάνουμε από την βάση σύμφωνα με την αντίστοιχη κατηγορία που έχει επιλεχθεί
            options = dbUser.StoriesFromCategory(categories_comboBox.Text);
            foreach (string story in options)
            {
                stories_comboBox.Items.Add(story);
            }
            options.Clear();
        }

        private void load_button_Click(object sender, EventArgs e)
        {
            string[] storyInfo = new string[4];
            storyInfo = dbUser.StoryInfo(stories_comboBox.Text);

            // Δεχόμαστε τα χαρακτηριστικά της ιστορίας από τη βάση και τα επιστρέφουμε στη StoryReaderForm
            storyId = storyInfo[0];
            storyName = storyInfo[1];
            storyAuthor = storyInfo[2];
            storyContent = storyInfo[3];
            this.Close();
        }
    }
}
