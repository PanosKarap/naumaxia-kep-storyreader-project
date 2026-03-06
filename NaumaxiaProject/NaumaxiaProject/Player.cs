using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NaumaxiaProject
{
    public class Player
    {
        public string name { get; private set; }
        public string result { get; private set; }
        public int totalTime { get; private set; }
        public int totalMoves { get; private set; }

        public Player(string name, string result, int totalTime, int totalMoves)
        {
            this.name = name;
            this.result = result;
            this.totalTime = totalTime;
            this.totalMoves = totalMoves;
        }

        public override String ToString()
        {
            if (totalTime > 59)
            {
                int minutes = totalTime / 60;
                int seconds = totalTime % 60;
                return $"Όνομα: {name} | Αποτέλεσμα: {result}\nΣυνολικός Χρόνος: {minutes} λεπτά {seconds} δευτερόλεπτα | Σύνολο Κινήσεων: {totalMoves}";
            }
            else return $"Όνομα: {name} | Αποτέλεσμα: {result}\nΣυνολικός Χρόνος: {totalTime} | Σύνολο Κινήσεων: {totalMoves}\n\n";
        }
    }
}
