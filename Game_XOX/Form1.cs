namespace Game_XOX
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        User player1;
        User player2;
        Game gamePlayer1 = new Game();
        Game gamePlayer2 = new Game();
        bool sequence = true;
        char[,] buton = new char[3, 3];
        Button[] btns = new Button[9];

        private void textEnabled(TextBox[] txt, bool q)
        {
            foreach (TextBox t in txt)
            {
                t.Enabled = q;
            }
        }

        private void btnSelected(Button btn)
        {
            if (sequence)
            {
                if (player1.getPalyerName().ToLower() == "balım")
                {
                    btn.BackgroundImage = Game_XOX.Properties.Resources.heart;
                }
                else
                {
                    btn.BackgroundImage = Game_XOX.Properties.Resources.x_symbol;
                }
                sequence = false;
            }
            else
            {
                if (player2.getPalyerName().ToLower() == "balım")
                {
                    btn.BackgroundImage = Game_XOX.Properties.Resources.heart;
                }
                else
                {
                    btn.BackgroundImage = Game_XOX.Properties.Resources.o;
                }
                sequence = true;
            }
            btn.Enabled = false;
        }

        private void btnNotSelected(Button[] btn)
        {
            gamePlayer1.resetChack();
            gamePlayer2.resetChack();

            foreach (Button b in btn)
            {
                b.Enabled = true;
                b.BackgroundImage = null;
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    buton[i, j] = ' ';
                }
            }
        }

        private void newGame()
        {
            //Palyer 1
            txtPlayer1Name.Text = "Player 1";
            lblPlayer1Score.Text = "0";

            player1 = new User(txtPlayer1Name.Text, Convert.ToInt32(lblPlayer1Score.Text), 'X');
            gamePlayer1.resetChack();

            //Player 2
            txtPlayer2Name.Text = "Player 2";
            lblPlayer2Score.Text = "0";

            player2 = new User(txtPlayer2Name.Text, Convert.ToInt32(lblPlayer2Score.Text), 'O');
            gamePlayer2.resetChack();

            btnNotSelected(btns);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            TextBox[] txt = new TextBox[2] { txtPlayer1Name, txtPlayer2Name };

            if (txtPlayer1Name.Enabled && txtPlayer2Name.Enabled)
            {
                if (DialogResult.Yes == MessageBox.Show("Oyuncu adını değiştirmeyi onaylıyor musunuz?", "Oyuncu Adı Değişikliği", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                {

                    if (txtPlayer1Name.Text.Equals(txtPlayer2Name.Text))
                    {
                        MessageBox.Show("İki oyuncunun adı aynı olamaz", "Oyuncu Adı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        player1.setPlayerName(txtPlayer1Name.Text);
                        player2.setPlayerName(txtPlayer2Name.Text);

                        textEnabled(txt, false);
                    }
                }
                else
                {
                    txtPlayer1Name.Text = player1.getPalyerName();
                    txtPlayer2Name.Text = player2.getPalyerName();

                    textEnabled(txt, false);
                }
            }
            else
            {
                if (DialogResult.Yes == MessageBox.Show("Oyuncu adı değiştirmeyi aktif etmek istiyor musunuz?", "Oyuncu Adı Değişikliği", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                {
                    textEnabled(txt, true);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Button[] btnss = new Button[] { btn1_1, btn1_2, btn1_3, btn2_1, btn2_2, btn2_3, btn3_1, btn3_2, btn3_3 };
            btns = btnss;
            newGame();
        }

        private void btn1_1_Click(object sender, EventArgs e)
        {
            btnSelected(btn1_1);

            if (!sequence)
            {
                buton[0, 0] = 'X';
                gamePlayer1.easyPoint(player1, buton);
            }
            else
            {
                buton[0, 0] = 'O';
                gamePlayer2.easyPoint(player2, buton);
            }

            lblPlayer1Score.Text = player1.getScore().ToString();
            lblPlayer2Score.Text = player2.getScore().ToString();
        }

        private void btn1_2_Click(object sender, EventArgs e)
        {
            btnSelected(btn1_2);

            if (!sequence)
            {
                buton[0, 1] = 'X';
                gamePlayer1.easyPoint(player1, buton);
            }
            else
            {
                buton[0, 1] = 'O';
                gamePlayer2.easyPoint(player2, buton);
            }

            lblPlayer1Score.Text = player1.getScore().ToString();
            lblPlayer2Score.Text = player2.getScore().ToString();
        }

        private void btn1_3_Click(object sender, EventArgs e)
        {
            btnSelected(btn1_3);

            if (!sequence)
            {
                buton[0, 2] = 'X';
                gamePlayer1.easyPoint(player1, buton);
            }
            else
            {
                buton[0, 2] = 'O';
                gamePlayer2.easyPoint(player2, buton);
            }

            lblPlayer1Score.Text = player1.getScore().ToString();
            lblPlayer2Score.Text = player2.getScore().ToString();
        }

        private void btn2_1_Click(object sender, EventArgs e)
        {
            btnSelected(btn2_1);

            if (!sequence)
            {
                buton[1, 0] = 'X';
                gamePlayer1.easyPoint(player1, buton);
            }
            else
            {
                buton[1, 0] = 'O';
                gamePlayer2.easyPoint(player2, buton);
            }

            lblPlayer1Score.Text = player1.getScore().ToString();
            lblPlayer2Score.Text = player2.getScore().ToString();
        }

        private void btn2_2_Click(object sender, EventArgs e)
        {
            btnSelected(btn2_2);

            if (!sequence)
            {
                buton[1, 1] = 'X';
                gamePlayer1.easyPoint(player1, buton);
            }
            else
            {
                buton[1, 1] = 'O';
                gamePlayer2.easyPoint(player2, buton);
            }

            lblPlayer1Score.Text = player1.getScore().ToString();
            lblPlayer2Score.Text = player2.getScore().ToString();
        }

        private void btn2_3_Click(object sender, EventArgs e)
        {
            btnSelected(btn2_3);

            if (!sequence)
            {
                buton[1, 2] = 'X';
                gamePlayer1.easyPoint(player1, buton);
            }
            else
            {
                buton[1, 2] = 'O';
                gamePlayer2.easyPoint(player2, buton);
            }

            lblPlayer1Score.Text = player1.getScore().ToString();
            lblPlayer2Score.Text = player2.getScore().ToString();
        }

        private void btn3_1_Click(object sender, EventArgs e)
        {
            btnSelected(btn3_1);

            if (!sequence)
            {
                buton[2, 0] = 'X';
                gamePlayer1.easyPoint(player1, buton);
            }
            else
            {
                buton[2, 0] = 'O';
                gamePlayer2.easyPoint(player2, buton);
            }

            lblPlayer1Score.Text = player1.getScore().ToString();
            lblPlayer2Score.Text = player2.getScore().ToString();
        }

        private void btn3_2_Click(object sender, EventArgs e)
        {
            btnSelected(btn3_2);

            if (!sequence)
            {
                buton[2, 1] = 'X';
                gamePlayer1.easyPoint(player1, buton);
            }
            else
            {
                buton[2, 1] = 'O';
                gamePlayer2.easyPoint(player2, buton);
            }

            lblPlayer1Score.Text = player1.getScore().ToString();
            lblPlayer2Score.Text = player2.getScore().ToString();
        }

        private void btn3_3_Click(object sender, EventArgs e)
        {
            btnSelected(btn3_3);

            if (!sequence)
            {
                buton[2, 2] = 'X';
                gamePlayer1.easyPoint(player1, buton);
            }
            else
            {
                buton[2, 2] = 'O';
                gamePlayer2.easyPoint(player2, buton);
            }

            lblPlayer1Score.Text = player1.getScore().ToString();
            lblPlayer2Score.Text = player2.getScore().ToString();
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            newGame();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            btnNotSelected(btns);
        }
    }
}