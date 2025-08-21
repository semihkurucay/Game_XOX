using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Game_XOX
{
    internal class Game
    {
        private string chack = "";

        public void resetChack()
        {
            chack = "";
        }

        public void easyPoint(User player, char[,] buton)
        {
            //Yatay
            if (buton[0,0] == player.getTeam() && buton[0,1] == player.getTeam() && buton[0,2] == player.getTeam())
            {
                if (!chack.Contains("Y1"))
                {
                    player.addScore();
                    chack += "Y1";
                }
            }

            if (buton[1, 0] == player.getTeam() && buton[1, 1] == player.getTeam() && buton[1, 2] == player.getTeam())
            {
                if (!chack.Contains("Y2"))
                {
                    player.addScore();
                    chack += "Y2";
                }
            }

            if (buton[2, 0] == player.getTeam() && buton[2, 1] == player.getTeam() && buton[2, 2] == player.getTeam())
            {
                if (!chack.Contains("Y3"))
                {
                    player.addScore();
                    chack += "Y3";
                }
            }

            //Dikey
            if (buton[0, 0] == player.getTeam() && buton[1, 0] == player.getTeam() && buton[2, 0] == player.getTeam())
            {
                if (!chack.Contains("D1"))
                {
                    player.addScore();
                    chack += "D1";
                }
            }

            if (buton[0, 1] == player.getTeam() && buton[1, 1] == player.getTeam() && buton[2, 1] == player.getTeam())
            {
                if (!chack.Contains("D2"))
                {
                    player.addScore();
                    chack += "D2";
                }
            }

            if (buton[0, 2] == player.getTeam() && buton[1, 2] == player.getTeam() && buton[2, 2] == player.getTeam())
            {
                if (!chack.Contains("D3"))
                {
                    player.addScore();
                    chack += "D3";
                }
            }

            //Çapraz

            if (buton[0, 0] == player.getTeam() && buton[1, 1] == player.getTeam() && buton[2, 2] == player.getTeam())
            {
                if (!chack.Contains("C1"))
                {
                    player.addScore();
                    chack += "C1";
                }
            }

            if (buton[0, 2] == player.getTeam() && buton[1, 1] == player.getTeam() && buton[2, 0] == player.getTeam())
            {
                if (!chack.Contains("C2"))
                {
                    player.addScore();
                    chack += "C2";
                }
            }
        }

    }
}
