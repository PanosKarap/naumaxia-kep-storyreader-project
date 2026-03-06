using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NaumaxiaProject
{
    public partial class RestartPrompt : Form
    {
        Player player;
        int currentWins;
        int currentLosses;

        public RestartPrompt(Player player,int currentWins, int currentLosses)
        {
            InitializeComponent();
            this.player = player;
            this.currentWins = currentWins;
            this.currentLosses = currentLosses;
        }

        private void RestartPrompt_Load(object sender, EventArgs e)
        {
            if (player.result == "Νίκη")
            {
                winnerName_label.Text = player.name;
                loserName_label.Text = "Υπολογιστής";
            } else
            {
                winnerName_label.Text = "Υπολογιστής";
                loserName_label.Text = player.name;
            }

            if (player.totalTime > 59)
            {
                int minutes = player.totalTime / 60;
                int seconds = player.totalTime % 60;
                stats_label.Text = $"ΣΥΝΟΛΙΚΟΣ ΧΡΟΝΟΣ: {minutes} λεπτά {seconds} δευτερόλεπτα | ΣΥΝΟΛΙΚΕΣ ΚΙΝΗΣΕΙΣ: {player.totalMoves}";
            }
            else stats_label.Text = $"ΣΥΝΟΛΙΚΟΣ ΧΡΟΝΟΣ: {player.totalTime} δευτερόλεπτα | ΣΥΝΟΛΙΚΕΣ ΚΙΝΗΣΕΙΣ: {player.totalMoves}";

            // Κεντράρισμα των controls
            winnerName_label.Location = new Point(((this.Size.Width/2) - winnerName_label.Size.Width)/2, winnerName_label.Location.Y);
            loserName_label.Location = new Point((((this.Size.Width / 2) - loserName_label.Size.Width)/2) + this.Size.Width/2, loserName_label.Location.Y);
            stats_label.Location = new Point((this.Size.Width -  stats_label.Size.Width)/2,stats_label.Location.Y);
        }

        private void restart_button_Click(object sender, EventArgs e)
        {
            this.Close();
            Gameplay gameplay = new Gameplay(player.name, currentWins, currentLosses);
            gameplay.ShowDialog();
        }

        private void end_button_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Συνολικές νίκες: {currentWins} | Συνολικές ήττες: {currentLosses}");
            this.Close();
        }
    }
}
