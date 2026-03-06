using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OmadikhErgasia
{
    public partial class Gameplay : Form
    {
        ManageNaumaxiaDB manageDB = new ManageNaumaxiaDB();

        string name;
        Random random = new Random();

        // Παράλληλοι πίνακες με εκείνους των κουμπιών που θα διατηρούν τιμές 0-5 ανάλογα με το αν υπάρχει πλοίο στην αντίστοιχη θέση και τι είδους είναι
        int[,] homeBoard = new int[10, 10];
        int[,] opponentBoard = new int[10, 10];

        // Πίνακες που θα περιέχουν όλα τα κουμπιά για να υπάρχει πρόσβαση στις αλλαγές των ιδιοτήτων τους
        Button[,] homeButtons = new Button[10, 10];
        Button[,] opponentButtons = new Button[10, 10];

        int totalTime; // Σε δευτερόλεπτα

        // Συγκρατούν τις νίκες και ήττες του παίκτη σε περίπτωση που πατήσει restart
        int currentWins;
        int currentLosses;

        public Gameplay(string name,int currentWins, int currentLosses)
        {
            InitializeComponent();

            player_label.Text = name;
            this.name = name;
            this.currentWins = currentWins;
            this.currentLosses = currentLosses;

            // Δημιουργία ταμπλό παίκτη
            for (int i = 0; i < 10; i++) // Για τις γραμμές
            {
                for (int j = 0; j < 10; j++) // Για τις στήλες
                {
                    Button button = new Button
                    {
                        Width = 60,
                        Height = 50,
                        BackColor = Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(63)))), ((int)(((byte)(5))))),
                        Anchor = AnchorStyles.None,
                        FlatStyle = FlatStyle.Flat,
                        FlatAppearance =
                        {
                            BorderColor = Color.Black,
                            BorderSize = 3
                        },
                        Location = new Point(35 + 60 * j, 100 + 50 * i)
                    };
                    homeButtons[i, j] = button;
                    this.Controls.Add(button);
                }
            }

            // Δημιουργία ταμπλό υπολογιστή
            for (int i = 0; i < 10; i++) // Για τις γραμμές
            {
                for (int j = 0; j < 10; j++) // Για τις στήλες
                {
                    Button button = new Button
                    {
                        Width = 60,
                        Height = 50,
                        BackColor = Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(63)))), ((int)(((byte)(5))))),
                        Anchor = AnchorStyles.None,
                        FlatStyle = FlatStyle.Flat,
                        FlatAppearance =
                        {
                            BorderColor = Color.Black,
                            BorderSize = 3
                        },
                        Location = new Point(920 + 60 * j, 100 + 50 * i)
                    };
                    opponentButtons[i, j] = button;

                    this.Controls.Add(button);
                }
            }

            // Κουμπί που επιβεβαίωσης επιλογής
            Button insertButton = new Button
            {
                Width = 85,
                Height = 42,
                Text = "ΕΠΙΘΕΣΗ",
                BackColor = Color.Red,
                Font = new Font("Impact", 14.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(161))),
                Anchor = AnchorStyles.None,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance =
                        {
                            BorderColor = Color.Black,
                            BorderSize = 3
                        },
                Location = new Point(800, 9)
            };

            // Εκτέλεση της συνάρτησης insertButton_Click όταν πατιέται το insertButton
            insertButton.Click += insertButton_Click;
            this.Controls.Add(insertButton);

            // Αρχικοποιούμε όλα τα κουτιά με 0, δηλαφή χωρίς πλοία
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    homeBoard[i, j] = 0;
                    opponentBoard[i, j] = 0;
                }
            }

            // Γεμίζουμε και τα δύο boards με πλοία
            homeBoard = PlaceShips(homeBoard);
            opponentBoard = PlaceShips(opponentBoard);

            // Σημειώνουμε με χρώμα τα κουτιά που περίεχουν καράβι στο board του παίκτη
            for (int row = 0; row < homeBoard.GetLength(0); row++)
            {
                for (int col = 0; col < homeBoard.GetLength(1); col++)
                {
                    if (homeBoard[row, col] > 0)
                    {
                        homeButtons[row,col].BackColor = Color.Yellow;
                    }
                }
            }
        }


        // Σειρά του παίκτη
        int totalMoves = 0;
        int shunkShips = 0;

        int aircraftHits = 0;
        int destroyerHits = 0;
        int militaryHits = 0;
        int submarineHits = 0;

        bool aircraftShrunk = false;
        bool destroyerShrunk = false;
        bool militaryShrunk = false;
        bool submarineShrunk = false;

        List<string> hittedPositions = new List<string>(); // Λίστα που θα αποθηκεύει τα σημεία που έχει επιτεθεί ο παίκτης ώστε να μην ξαναεπιτεθεί σε αυτά καταλάθος
        string[] rowLetters = { "Α", "Β", "Γ", "Δ", "Ε", "Ζ", "Η", "Θ", "Ι", "Κ", };
        int[] columnNumbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        private void insertButton_Click(object sender, EventArgs e)
        {
            if (!(string.IsNullOrEmpty(row_textBox.Text)) && !(string.IsNullOrEmpty(column_textBox.Text)) && column_textBox.Text.All(char.IsDigit)) // Έλεγχος για περίπτωση κενών
                                                                                                                                                    // ή λανθασμένων τιμών σε textBoxes
            {
                int row = Array.IndexOf(rowLetters, row_textBox.Text); // Θέση γράμματος στο πίνακα rowLetters
                int col = int.Parse(column_textBox.Text) - 1; // Αριθμός στήλης

                string stringCol = column_textBox.Text;
                string stringRow = row_textBox.Text;
                string stringColRow = stringCol + stringRow;
                if (columnNumbers.Contains(int.Parse(column_textBox.Text)) && rowLetters.Contains(row_textBox.Text)) // Έλεγχος ότι οι συντεταγμένες είναι έγκυρες
                {
                    if (!hittedPositions.Contains(stringColRow))
                    {
                        hittedPositions.Add(stringColRow);
                        totalMoves++;
                        if (totalMoves == 1) // Στην πρώτη επίθεση ξεκινάει ο χρόνος
                        {
                            gameplay_timer.Start();
                        }
                        int box = opponentBoard[row, col]; // Νούμερο που δηλώνει το είδος του πλοίου ή την απουσία του

                        if (box == 0)
                        {
                            opponentButtons[row, col].Text = "-";
                            opponentButtons[row, col].BackColor = Color.Green;
                        }
                        else if (box == 2)
                        {
                            opponentButtons[row, col].Text = "X";
                            opponentButtons[row, col].BackColor = Color.Red;
                            submarineHits++;
                        }
                        else if (box == 3)
                        {
                            opponentButtons[row, col].Text = "X";
                            opponentButtons[row, col].BackColor = Color.Red;
                            militaryHits++;
                        }
                        else if (box == 4)
                        {
                            opponentButtons[row, col].Text = "X";
                            opponentButtons[row, col].BackColor = Color.Red;
                            destroyerHits++;
                        }
                        else
                        {
                            opponentButtons[row, col].Text = "X";
                            opponentButtons[row, col].BackColor = Color.Red;
                            aircraftHits++;
                        }

                        if (submarineHits == 2 && !submarineShrunk)
                        {
                            submarineShrunk = true;
                            shunkShips++;
                            MessageBox.Show("Το υποβρύχιο του αντιπάλου βυθίστηκε!");
                        }
                        if (militaryHits == 3 && !militaryShrunk)
                        {
                            militaryShrunk = true;
                            shunkShips++;
                            MessageBox.Show("Το πολεμικό του αντιπάλου βυθίστηκε!");
                        }
                        if (destroyerHits == 4 && !destroyerShrunk)
                        {
                            destroyerShrunk = true;
                            shunkShips++;
                            MessageBox.Show("Το αντιτορπιλικό του αντιπάλου βυθίστηκε!");
                        }
                        if (aircraftHits == 5 && !aircraftShrunk)
                        {
                            aircraftShrunk = true;
                            shunkShips++;
                            MessageBox.Show("Το αεροπλανοφόρο του αντιπάλου βυθίστηκε!");
                        }
                        if (shunkShips == 4) // ΝΙΚΗ
                        {
                            currentWins++;
                            gameplay_timer.Stop();
                            MessageBox.Show($"Όλα τα πλοία το αντιπάλου βυθίστηκαν! {name} κέρδισες!");
                            Player player = new Player(name, "Νίκη", totalTime, totalMoves);
                            string result = "Νίκη";
                            manageDB.insertDB(name, result, totalTime, totalMoves);
                            this.Close();
                            RestartPrompt restartprompt = new RestartPrompt(player, currentWins, currentLosses);
                            restartprompt.ShowDialog();
                        }

                        // Αμέσως μετά τη σειρά του παίκτη, παίζει ο υπολογιστής
                        opponent_Click();
                    }
                    else MessageBox.Show("'Εχεις ήδη επιτεθεί σε αυτή τη θέση!");
                }
                else MessageBox.Show("Οι συντεταγμένες δεν υπάρχουν!");
            } else MessageBox.Show("Παρακαλώ εισάγετε συντεταγμένες!");
        }

        // Σειρά του αντιπάλου
        int myShunkShips = 0;

        int myAircraftHits = 0;
        int myDestroyerHits = 0;
        int myMilitaryHits = 0;
        int mySubmarineHits = 0;

        bool myAircraftShrunk = false;
        bool myDestroyerShrunk = false;
        bool myMilitaryShrunk = false;
        bool mySubmarineShrunk = false;

        // Δημιουργία λίστας που αποθηκεύει τα ζευγάρια συντεταγμένων για να μην επαναλαμβάνονται
        List<(int, int)> coordinatePairs = new List<(int, int)>();
        private void opponent_Click()
        {
            int row = random.Next(10);
            int col = random.Next(10);
            while (coordinatePairs.Contains((row, col)))
            {
                row = random.Next(10);
                col = random.Next(10);
            }
            coordinatePairs.Add((row, col));

            int box = homeBoard[row, col]; // Νούμερο που δηλώνει το είδος του πλοίου ή την απουσία του

            if (box == 0)
            {
                homeButtons[row, col].Text = "-";
                homeButtons[row, col].BackColor = Color.Green;
            }
            else if (box == 2)
            {
                homeButtons[row, col].Text = "X";
                homeButtons[row, col].BackColor = Color.Red;
                mySubmarineHits++;
            }
            else if (box == 3)
            {
                homeButtons[row, col].Text = "X";
                homeButtons[row, col].BackColor = Color.Red;
                myMilitaryHits++;
            }
            else if (box == 4)
            {
                homeButtons[row, col].Text = "X";
                homeButtons[row, col].BackColor = Color.Red;
                myDestroyerHits++;
            }
            else
            {
                homeButtons[row, col].Text = "X";
                homeButtons[row, col].BackColor = Color.Red;
                myAircraftHits++;
            }
            if (mySubmarineHits == 2 && !mySubmarineShrunk)
            {
                mySubmarineShrunk = true;
                myShunkShips++;
                MessageBox.Show("Το υποβρύχιο σου βυθίστηκε!");
            }
            if (myMilitaryHits == 3 && !myMilitaryShrunk)
            {
                myMilitaryShrunk = true;
                myShunkShips++;
                MessageBox.Show("Το πολεμικό σου βυθίστηκε!");
            }
            if (myDestroyerHits == 4 && !myDestroyerShrunk)
            {
                myDestroyerShrunk = true;
                myShunkShips++;
                MessageBox.Show("Το αντιτορπιλικό σου βυθίστηκε!");
            }
            if (myAircraftHits == 5 && !myAircraftShrunk)
            {
                myAircraftShrunk = true;
                myShunkShips++;
                MessageBox.Show("Το αεροπλανοφόρο σου βυθίστηκε!");
            }
            if (myShunkShips == 4) // ΗΤΤΑ
            {
                currentLosses++;
                gameplay_timer.Stop();
                MessageBox.Show($"Όλα τα πλοία σου βυθίστηκαν! {name} έχασες!");
                Player player = new Player(name, "Ήττα", totalTime, totalMoves);
                string result = "Ήττα";
                manageDB.insertDB(name, result, totalTime, totalMoves);
                this.Close();
                RestartPrompt restartprompt = new RestartPrompt(player, currentWins, currentLosses);
                restartprompt.ShowDialog();
            }            
        }


        // Γέμισμα πινάκων με πλοία
        private int[,] PlaceShips(int[,] board)
        {
            int aircraft = 5;
            int destroyer = 4;
            int military = 3;
            int submarine = 2;

            // Επιλογή προσανατολισμού του πλοίου
            int o = random.Next(2);
            string orientation;
            int row = random.Next(10);
            int col = random.Next(10);

            // Aircraft
            if (o == 0)
            {
                orientation = "vertical";
            }
            else
            {
                orientation = "horizontal";
            }

            if (orientation == "vertical")
            {
                while (row + aircraft > 10)
                {
                    row = random.Next(10);
                }
                for (int i = row; i < row + 5; i++)
                {
                    board[i, col] = 5;
                }
            }
            else
            {
                while (col + aircraft > 10)
                {
                    col = random.Next(10);
                }
                for (int i = col; i < col + 5; i++)
                {
                    board[row, i] = 5;
                }
            }

            // Destroyer
            o = random.Next(2);
            if (o == 0)
            {
                orientation = "vertical";
            }
            else
            {
                orientation = "horizontal";
            }

            if (orientation == "vertical")
            {
                do
                {
                    row = random.Next(10);
                    col = random.Next(10);
                } while (!IsSpaceAvailable(board, row, col, destroyer, "vertical"));

                for (int i = row; i < row + destroyer; i++)
                {
                    board[i, col] = 4;
                }
            }
            else
            {
                do
                {
                    row = random.Next(10);
                    col = random.Next(10);
                } while (!IsSpaceAvailable(board, row, col, destroyer, "horizontal"));

                for (int i = col; i < col + destroyer; i++)
                {
                    board[row, i] = 4;
                }
            }

            // Military
            o = random.Next(2);
            if (o == 0)
            {
                orientation = "vertical";
            }
            else
            {
                orientation = "horizontal";
            }

            if (orientation == "vertical")
            {
                do
                {
                    row = random.Next(10);
                    col = random.Next(10);
                } while (!IsSpaceAvailable(board, row, col, military, "vertical"));

                for (int i = row; i < row + military; i++)
                {
                    board[i, col] = 3;
                }
            }
            else
            {
                do
                {
                    row = random.Next(10);
                    col = random.Next(10);
                } while (!IsSpaceAvailable(board, row, col, military, "horizontal"));

                for (int i = col; i < col + military; i++)
                {
                    board[row, i] = 3;
                }
            }

            // Submarine
            o = random.Next(2);
            if (o == 0)
            {
                orientation = "vertical";
            }
            else
            {
                orientation = "horizontal";
            }

            if (orientation == "vertical")
            {
                do
                {
                    row = random.Next(10);
                    col = random.Next(10);
                } while (!IsSpaceAvailable(board, row, col, submarine, "vertical"));

                for (int i = row; i < row + submarine; i++)
                {
                    board[i, col] = 2;
                }
            }
            else
            {
                do
                {
                    row = random.Next(10);
                    col = random.Next(10);
                } while (!IsSpaceAvailable(board, row, col, submarine, "horizontal"));

                for (int i = col; i < col + submarine; i++)
                {
                    board[row, i] = 2;
                }
            }


            return board;
        }

        // Για έλεγχο αν δεν υπερβαίνονται τα όρια του πίνακα και ταυτόχρονα για περίπτωση σύγκρουσης με άλλο πλοίο
        private bool IsSpaceAvailable(int[,] board, int row, int col, int shipSize, string orientation)
        {
            if (orientation == "vertical")
            {
                if (row + shipSize > 10) return false;

                for (int i = row; i < row + shipSize; i++)
                {
                    if (board[i, col] != 0) return false;
                }
            }
            else
            {
                if (col + shipSize > 10) return false;

                for (int i = col; i < col + shipSize; i++)
                {
                    if (board[row, i] != 0) return false;
                }
            }
            return true;
        }

        private void gameplay_timer_Tick(object sender, EventArgs e)
        {
            totalTime++;
        }

        private void Gameplay_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (gameplay_timer.Enabled)
            {
                gameplay_timer.Stop();
            }
        }

        private void Gameplay_Load(object sender, EventArgs e)
        {
            // Κεντράρισμα των controls
            player_label.Location = new Point(((this.Size.Width / 2) - player_label.Size.Width) / 2, player_label.Location.Y);
        }
    }
}
