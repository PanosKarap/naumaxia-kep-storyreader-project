using System;
using System.Windows.Forms;
using System.Speech.Synthesis;
using System.Net.Http;
using Newtonsoft.Json;
using StoryReader;

namespace OmadikhErgasia
{

    public partial class StoryReaderForm : Form
    {
        private ManageStoryReaderDB dbUser = new ManageStoryReaderDB();

        HttpClient client = new HttpClient();
        SpeechSynthesizer Synthesizer = new SpeechSynthesizer();

        private bool pause = false; // Flag για Resume - Pause buttons

        public StoryReaderForm()
        {
            InitializeComponent();
        }

        private void StoryReaderForm_Load(object sender, EventArgs e)
        {
            dbUser.CreateTable();
        }

        private async void randomStory_button_Click(object sender, EventArgs e)
        {
            try
            {
                String response = await client.GetStringAsync("https://shortstories-api.onrender.com/");

                // Αναγνωρίζει τα χαρακτηριστικά της ιστορίας και τα αποθηκεύει στις ιδιότητες του αντικειμένου storyResponse
                StoryResponse storyResponse = JsonConvert.DeserializeObject<StoryResponse>(response);

                // Αποκτάμε πρόσβαση στα χαρακτηριστικά της ιστορίας
                string id = storyResponse._id;
                string title = storyResponse.title;
                string story = storyResponse.story;
                string author = storyResponse.author;
                story_richTextBox.Text = story;
                authorSpace_label.Text = author;
                titleSpace_label.Text = title;
                idSpace_label.Text = id;
            }
            catch (Exception)
            {
                MessageBox.Show("Σφάλμα!");
            }
        }

        private void read_button_Click(object sender, EventArgs e)
        {
            if (pause) // Resume σε περίπτωση που είχε γίνει Pause πριν πατηθεί το Resume button
            {
                Synthesizer.Resume();
                pause = false;
            }
            Synthesizer.SpeakAsyncCancelAll(); // Σε περίπτωση που μιλούσε και πατηθεί το Read button, θα σταματήσει να μιλάει και θα ξεκινήσει από την αρχή
            Synthesizer.SpeakAsync(story_richTextBox.Text);
        }

        private void resume_button_Click(object sender, EventArgs e)
        {
            if (pause)
            {
                Synthesizer.Resume();
                pause = false;
            }
        }

        private void pause_button_Click(object sender, EventArgs e)
        {
            if (!pause)
            {
                Synthesizer.Pause();
                pause = true;
            }
        }

        private void volume_trackBar_Scroll(object sender, EventArgs e)
        {
            Synthesizer.Volume = volume_trackBar.Value;
        }

        private void saveStory_button_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(titleSpace_label.Text)) 
            {
                CategorySave categorySave = new CategorySave();
                categorySave.ShowDialog();

                string category = categorySave.categoryName;

                // Καλύπτεται το ενδεχόμενο ο χρήστης να κλείσει τη φόρμα CategorySave από το Χ, κάτι που θα επέστρεφε στο category την τιμή NULL
                if (!string.IsNullOrEmpty(category))
                {
                    string message = dbUser.Insert(idSpace_label.Text, titleSpace_label.Text, authorSpace_label.Text, story_richTextBox.Text, category);
                    MessageBox.Show(message);
                }
            }
            else MessageBox.Show("Δεν βρέθηκε ιστορία για να προστεθεί!");
        }

        private void loadStory_button_Click(object sender, EventArgs e)
        {
            CategoryLoad categoryLoad = new CategoryLoad();
            categoryLoad.ShowDialog();

            // Δεχόμαστε τα στοιχεία από τη φόρμα categoryLoad
            string storyId = categoryLoad.storyId;
            string storyName = categoryLoad.storyName;
            string storyAuthor = categoryLoad.storyAuthor;
            string storyContent = categoryLoad.storyContent;

            // Αναθέτουμε τα στοιχεία στις ανάλογες θέσεις της φόρμας μας
            story_richTextBox.Text = storyContent;
            titleSpace_label.Text = storyName;
            authorSpace_label.Text = storyAuthor;
            idSpace_label.Text = storyId;
        }

        private void clearDatabase_button_Click(object sender, EventArgs e)
        {
            dbUser.ClearTable();
            MessageBox.Show("Η βάση διαγράφτηκε!");
        }

        private void StoryReaderForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Synthesizer.SpeakAsyncCancelAll();
        }
    }
}
