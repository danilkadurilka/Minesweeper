namespace durilkas_miner
{
    partial class Records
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
            Easy_Button = new Button();
            Medium_Button = new Button();
            Hard_Button = new Button();
            SuspendLayout();
            // 
            // Easy_Button
            // 
            Easy_Button.BackColor = Color.LightBlue;
            Easy_Button.Location = new Point(100, 30);
            Easy_Button.Name = "Easy_Button";
            Easy_Button.Size = new Size(165, 23);
            Easy_Button.TabIndex = 0;
            Easy_Button.Text = "Легкий";
            Easy_Button.UseVisualStyleBackColor = false;
            Easy_Button.Click += Easy_Button_Click;
            // 
            // Medium_Button
            // 
            Medium_Button.BackColor = Color.DarkGoldenrod;
            Medium_Button.Location = new Point(100, 90);
            Medium_Button.Name = "Medium_Button";
            Medium_Button.Size = new Size(165, 23);
            Medium_Button.TabIndex = 1;
            Medium_Button.Text = "Средний";
            Medium_Button.UseVisualStyleBackColor = false;
            Medium_Button.Click += Medium_Button_Click;
            // 
            // Hard_Button
            // 
            Hard_Button.BackColor = Color.Red;
            Hard_Button.Location = new Point(100, 150);
            Hard_Button.Name = "Hard_Button";
            Hard_Button.Size = new Size(165, 23);
            Hard_Button.TabIndex = 2;
            Hard_Button.Text = "Сложный";
            Hard_Button.UseVisualStyleBackColor = false;
            Hard_Button.Click += Hard_Button_Click;
            // 
            // Records
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(354, 204);
            Controls.Add(Hard_Button);
            Controls.Add(Medium_Button);
            Controls.Add(Easy_Button);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Records";
            Text = "durilka's Minesweeper: Рекорды";
            ResumeLayout(false);
        }

        #endregion

        private Button Easy_Button;
        private Button Medium_Button;
        private Button Hard_Button;
    }
}