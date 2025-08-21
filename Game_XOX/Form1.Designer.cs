namespace Game_XOX
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            groupBox1 = new GroupBox();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            lblPlayer2Score = new Label();
            label1 = new Label();
            lblPlayer1Score = new Label();
            txtPlayer2Name = new TextBox();
            txtPlayer1Name = new TextBox();
            btnNewGame = new Button();
            btnReset = new Button();
            btn2_1 = new Button();
            btn2_2 = new Button();
            btn2_3 = new Button();
            btn3_1 = new Button();
            btn3_2 = new Button();
            btn3_3 = new Button();
            panel1 = new Panel();
            btn1_1 = new Button();
            btn1_2 = new Button();
            btn1_3 = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(lblPlayer2Score);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(lblPlayer1Score);
            groupBox1.Controls.Add(txtPlayer2Name);
            groupBox1.Controls.Add(txtPlayer1Name);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(302, 111);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Scoreboard";
            // 
            // pictureBox1
            // 
            pictureBox1.Cursor = Cursors.Hand;
            pictureBox1.Image = Properties.Resources._2688221;
            pictureBox1.Location = new Point(276, 84);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(25, 25);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(164, 69);
            label2.Name = "label2";
            label2.Size = new Size(15, 23);
            label2.TabIndex = 4;
            label2.Text = ":";
            // 
            // lblPlayer2Score
            // 
            lblPlayer2Score.AutoSize = true;
            lblPlayer2Score.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            lblPlayer2Score.Location = new Point(204, 65);
            lblPlayer2Score.Name = "lblPlayer2Score";
            lblPlayer2Score.Size = new Size(48, 28);
            lblPlayer2Score.TabIndex = 4;
            lblPlayer2Score.Text = "null";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(164, 32);
            label1.Name = "label1";
            label1.Size = new Size(15, 23);
            label1.TabIndex = 3;
            label1.Text = ":";
            // 
            // lblPlayer1Score
            // 
            lblPlayer1Score.AutoSize = true;
            lblPlayer1Score.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            lblPlayer1Score.Location = new Point(204, 28);
            lblPlayer1Score.Name = "lblPlayer1Score";
            lblPlayer1Score.Size = new Size(48, 28);
            lblPlayer1Score.TabIndex = 3;
            lblPlayer1Score.Text = "null";
            // 
            // txtPlayer2Name
            // 
            txtPlayer2Name.BorderStyle = BorderStyle.None;
            txtPlayer2Name.Enabled = false;
            txtPlayer2Name.Location = new Point(6, 69);
            txtPlayer2Name.Name = "txtPlayer2Name";
            txtPlayer2Name.Size = new Size(152, 24);
            txtPlayer2Name.TabIndex = 2;
            txtPlayer2Name.Text = "Player 2";
            // 
            // txtPlayer1Name
            // 
            txtPlayer1Name.BorderStyle = BorderStyle.None;
            txtPlayer1Name.Enabled = false;
            txtPlayer1Name.Location = new Point(6, 32);
            txtPlayer1Name.Name = "txtPlayer1Name";
            txtPlayer1Name.Size = new Size(152, 24);
            txtPlayer1Name.TabIndex = 1;
            txtPlayer1Name.Text = "Player 1";
            // 
            // btnNewGame
            // 
            btnNewGame.Cursor = Cursors.Hand;
            btnNewGame.Location = new Point(12, 129);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(150, 40);
            btnNewGame.TabIndex = 1;
            btnNewGame.Text = "Yeni Oyun";
            btnNewGame.UseVisualStyleBackColor = true;
            btnNewGame.Click += btnNewGame_Click;
            // 
            // btnReset
            // 
            btnReset.Cursor = Cursors.Hand;
            btnReset.Location = new Point(164, 129);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(150, 40);
            btnReset.TabIndex = 2;
            btnReset.Text = "Yenile";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btn2_1
            // 
            btn2_1.BackColor = Color.White;
            btn2_1.BackgroundImageLayout = ImageLayout.Zoom;
            btn2_1.Cursor = Cursors.Hand;
            btn2_1.FlatStyle = FlatStyle.Popup;
            btn2_1.Location = new Point(5, 131);
            btn2_1.Name = "btn2_1";
            btn2_1.Size = new Size(120, 120);
            btn2_1.TabIndex = 6;
            btn2_1.UseVisualStyleBackColor = false;
            btn2_1.Click += btn2_1_Click;
            // 
            // btn2_2
            // 
            btn2_2.BackColor = Color.White;
            btn2_2.BackgroundImageLayout = ImageLayout.Zoom;
            btn2_2.Cursor = Cursors.Hand;
            btn2_2.FlatStyle = FlatStyle.Popup;
            btn2_2.Location = new Point(131, 131);
            btn2_2.Name = "btn2_2";
            btn2_2.Size = new Size(120, 120);
            btn2_2.TabIndex = 7;
            btn2_2.UseVisualStyleBackColor = false;
            btn2_2.Click += btn2_2_Click;
            // 
            // btn2_3
            // 
            btn2_3.BackColor = Color.White;
            btn2_3.BackgroundImageLayout = ImageLayout.Zoom;
            btn2_3.Cursor = Cursors.Hand;
            btn2_3.FlatStyle = FlatStyle.Popup;
            btn2_3.Location = new Point(257, 131);
            btn2_3.Name = "btn2_3";
            btn2_3.Size = new Size(120, 120);
            btn2_3.TabIndex = 8;
            btn2_3.UseVisualStyleBackColor = false;
            btn2_3.Click += btn2_3_Click;
            // 
            // btn3_1
            // 
            btn3_1.BackColor = Color.White;
            btn3_1.BackgroundImageLayout = ImageLayout.Zoom;
            btn3_1.Cursor = Cursors.Hand;
            btn3_1.FlatStyle = FlatStyle.Popup;
            btn3_1.Location = new Point(5, 257);
            btn3_1.Name = "btn3_1";
            btn3_1.Size = new Size(120, 120);
            btn3_1.TabIndex = 9;
            btn3_1.UseVisualStyleBackColor = false;
            btn3_1.Click += btn3_1_Click;
            // 
            // btn3_2
            // 
            btn3_2.BackColor = Color.White;
            btn3_2.BackgroundImageLayout = ImageLayout.Zoom;
            btn3_2.Cursor = Cursors.Hand;
            btn3_2.FlatStyle = FlatStyle.Popup;
            btn3_2.Location = new Point(131, 257);
            btn3_2.Name = "btn3_2";
            btn3_2.Size = new Size(120, 120);
            btn3_2.TabIndex = 10;
            btn3_2.UseVisualStyleBackColor = false;
            btn3_2.Click += btn3_2_Click;
            // 
            // btn3_3
            // 
            btn3_3.BackColor = Color.White;
            btn3_3.BackgroundImageLayout = ImageLayout.Zoom;
            btn3_3.Cursor = Cursors.Hand;
            btn3_3.FlatStyle = FlatStyle.Popup;
            btn3_3.Location = new Point(257, 257);
            btn3_3.Name = "btn3_3";
            btn3_3.Size = new Size(120, 120);
            btn3_3.TabIndex = 11;
            btn3_3.UseVisualStyleBackColor = false;
            btn3_3.Click += btn3_3_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.Controls.Add(btn1_1);
            panel1.Controls.Add(btn1_2);
            panel1.Controls.Add(btn3_3);
            panel1.Controls.Add(btn1_3);
            panel1.Controls.Add(btn3_2);
            panel1.Controls.Add(btn3_1);
            panel1.Controls.Add(btn2_1);
            panel1.Controls.Add(btn2_3);
            panel1.Controls.Add(btn2_2);
            panel1.Location = new Point(371, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(381, 380);
            panel1.TabIndex = 12;
            // 
            // btn1_1
            // 
            btn1_1.BackColor = Color.White;
            btn1_1.BackgroundImageLayout = ImageLayout.Zoom;
            btn1_1.Cursor = Cursors.Hand;
            btn1_1.FlatStyle = FlatStyle.Popup;
            btn1_1.Location = new Point(5, 5);
            btn1_1.Name = "btn1_1";
            btn1_1.Size = new Size(120, 120);
            btn1_1.TabIndex = 3;
            btn1_1.UseVisualStyleBackColor = false;
            btn1_1.Click += btn1_1_Click;
            // 
            // btn1_2
            // 
            btn1_2.BackColor = Color.White;
            btn1_2.BackgroundImageLayout = ImageLayout.Zoom;
            btn1_2.Cursor = Cursors.Hand;
            btn1_2.FlatStyle = FlatStyle.Popup;
            btn1_2.Location = new Point(131, 5);
            btn1_2.Name = "btn1_2";
            btn1_2.Size = new Size(120, 120);
            btn1_2.TabIndex = 4;
            btn1_2.UseVisualStyleBackColor = false;
            btn1_2.Click += btn1_2_Click;
            // 
            // btn1_3
            // 
            btn1_3.BackColor = Color.White;
            btn1_3.BackgroundImageLayout = ImageLayout.Zoom;
            btn1_3.Cursor = Cursors.Hand;
            btn1_3.FlatStyle = FlatStyle.Popup;
            btn1_3.Location = new Point(257, 5);
            btn1_3.Name = "btn1_3";
            btn1_3.Size = new Size(120, 120);
            btn1_3.TabIndex = 5;
            btn1_3.UseVisualStyleBackColor = false;
            btn1_3.Click += btn1_3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(764, 400);
            Controls.Add(panel1);
            Controls.Add(btnReset);
            Controls.Add(btnNewGame);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tic Tac Toe (XOX)";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtPlayer1Name;
        private TextBox txtPlayer2Name;
        private Label lblPlayer2Score;
        private Label lblPlayer1Score;
        private Button btnNewGame;
        private Button btnReset;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox1;
        private Button btn2_1;
        private Button btn2_2;
        private Button btn2_3;
        private Button btn3_1;
        private Button btn3_2;
        private Button btn3_3;
        private Panel panel1;
        private Button btn1_1;
        private Button btn1_2;
        private Button btn1_3;
    }
}