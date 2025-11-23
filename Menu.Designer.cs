namespace durilkas_miner
{
    partial class Menu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            Easy = new Button();
            Medium = new Button();
            Records = new Button();
            ExitFromGame = new Button();
            HowToPlay = new Button();
            Hard = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // Easy
            // 
            Easy.BackColor = Color.LightBlue;
            Easy.Location = new Point(63, 150);
            Easy.Name = "Easy";
            Easy.Size = new Size(209, 23);
            Easy.TabIndex = 0;
            Easy.Text = "Легкий";
            Easy.UseVisualStyleBackColor = false;
            Easy.Click += Easy_Click;
            // 
            // Medium
            // 
            Medium.BackColor = Color.DarkGoldenrod;
            Medium.Location = new Point(63, 200);
            Medium.Name = "Medium";
            Medium.Size = new Size(209, 23);
            Medium.TabIndex = 6;
            Medium.Text = "Средний";
            Medium.UseVisualStyleBackColor = false;
            Medium.Click += Medium_Click;
            // 
            // Records
            // 
            Records.BackColor = Color.GhostWhite;
            Records.Location = new Point(63, 350);
            Records.Name = "Records";
            Records.Size = new Size(209, 23);
            Records.TabIndex = 7;
            Records.Text = "Рекорды";
            Records.UseVisualStyleBackColor = false;
            Records.Click += Records_Click;
            // 
            // ExitFromGame
            // 
            ExitFromGame.BackColor = Color.Lavender;
            ExitFromGame.Location = new Point(63, 400);
            ExitFromGame.Name = "ExitFromGame";
            ExitFromGame.Size = new Size(209, 23);
            ExitFromGame.TabIndex = 8;
            ExitFromGame.Text = "Выход из игры";
            ExitFromGame.UseVisualStyleBackColor = false;
            ExitFromGame.Click += ExitFromGame_Click;
            // 
            // HowToPlay
            // 
            HowToPlay.BackColor = Color.GhostWhite;
            HowToPlay.Location = new Point(63, 300);
            HowToPlay.Name = "HowToPlay";
            HowToPlay.Size = new Size(209, 23);
            HowToPlay.TabIndex = 9;
            HowToPlay.Text = "Как играть?";
            HowToPlay.UseVisualStyleBackColor = false;
            HowToPlay.Click += HowToPlay_Click;
            // 
            // Hard
            // 
            Hard.BackColor = Color.Red;
            Hard.Location = new Point(63, 250);
            Hard.Name = "Hard";
            Hard.Size = new Size(209, 23);
            Hard.TabIndex = 10;
            Hard.Text = "Сложный";
            Hard.UseVisualStyleBackColor = false;
            Hard.Click += Hard_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe Script", 20F);
            label1.ForeColor = SystemColors.MenuText;
            label1.Location = new Point(63, 48);
            label1.Name = "label1";
            label1.Size = new Size(211, 42);
            label1.TabIndex = 12;
            label1.Text = "Игра \"Сапер\"";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe Script", 14F);
            label2.Location = new Point(67, 90);
            label2.Name = "label2";
            label2.Size = new Size(207, 30);
            label2.TabIndex = 13;
            label2.Text = "by danilkadurilka";
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(334, 502);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Hard);
            Controls.Add(HowToPlay);
            Controls.Add(ExitFromGame);
            Controls.Add(Records);
            Controls.Add(Medium);
            Controls.Add(Easy);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Menu";
            Text = "durilka's Minesweeper: Меню";
            FormClosed += Menu_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Easy;
        private Button Medium;
        private Button Records;
        private Button ExitFromGame;
        private Button HowToPlay;
        private Button Hard;
        private Label label1;
        private Label label2;
    }
}