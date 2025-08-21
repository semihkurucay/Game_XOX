using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game_XOX
{
    internal class User
    {
        private string playerName;
        private int score;
        private char team;

        public User(string playerName, int score, char team)
        {
            this.playerName = playerName;
            this.score = score;
            this.team = team;
        }

        public string getPalyerName()
        {
            return playerName;
        }

        public void setPlayerName(string playerName)
        {
            this.playerName = playerName;
        }

        public int getScore()
        {
            return score;
        }

        public void setScore(int score)
        {
            this.score = score;
        }

        public void addScore()
        {
            score = score + 1;
        }

        public char getTeam()
        {
            return team;
        }

        public void setTeam(char team)
        {
            this.team = team;
        }
    }
}
