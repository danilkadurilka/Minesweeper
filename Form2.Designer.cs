namespace durilkas_miner
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            menuStrip1 = new MenuStrip();
            начатьИгруToolStripMenuItem = new ToolStripMenuItem();
            выберитеУровеньСложностиToolStripMenuItem = new ToolStripMenuItem();
            легкоToolStripMenuItem = new ToolStripMenuItem();
            среднеToolStripMenuItem = new ToolStripMenuItem();
            сложноToolStripMenuItem = new ToolStripMenuItem();
            свойВариантToolStripMenuItem = new ToolStripMenuItem();
            обИгреToolStripMenuItem = new ToolStripMenuItem();
            вернутьсяВМенюToolStripMenuItem = new ToolStripMenuItem();
            выходИзИгрыToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { начатьИгруToolStripMenuItem, обИгреToolStripMenuItem, вернутьсяВМенюToolStripMenuItem, выходИзИгрыToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // начатьИгруToolStripMenuItem
            // 
            начатьИгруToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { выберитеУровеньСложностиToolStripMenuItem });
            начатьИгруToolStripMenuItem.Name = "начатьИгруToolStripMenuItem";
            начатьИгруToolStripMenuItem.Size = new Size(86, 20);
            начатьИгруToolStripMenuItem.Text = "Начать игру";
            // 
            // выберитеУровеньСложностиToolStripMenuItem
            // 
            выберитеУровеньСложностиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { легкоToolStripMenuItem, среднеToolStripMenuItem, сложноToolStripMenuItem, свойВариантToolStripMenuItem });
            выберитеУровеньСложностиToolStripMenuItem.Name = "выберитеУровеньСложностиToolStripMenuItem";
            выберитеУровеньСложностиToolStripMenuItem.Size = new Size(240, 22);
            выберитеУровеньСложностиToolStripMenuItem.Text = "Выберите уровень сложности";
            // 
            // легкоToolStripMenuItem
            // 
            легкоToolStripMenuItem.Name = "легкоToolStripMenuItem";
            легкоToolStripMenuItem.Size = new Size(149, 22);
            легкоToolStripMenuItem.Text = "Легко";
            легкоToolStripMenuItem.Click += легкоToolStripMenuItem_Click;
            // 
            // среднеToolStripMenuItem
            // 
            среднеToolStripMenuItem.Name = "среднеToolStripMenuItem";
            среднеToolStripMenuItem.Size = new Size(149, 22);
            среднеToolStripMenuItem.Text = "Средне";
            среднеToolStripMenuItem.Click += среднеToolStripMenuItem_Click;
            // 
            // сложноToolStripMenuItem
            // 
            сложноToolStripMenuItem.Name = "сложноToolStripMenuItem";
            сложноToolStripMenuItem.Size = new Size(149, 22);
            сложноToolStripMenuItem.Text = "Сложно";
            сложноToolStripMenuItem.Click += сложноToolStripMenuItem_Click;
            // 
            // свойВариантToolStripMenuItem
            // 
            свойВариантToolStripMenuItem.Name = "свойВариантToolStripMenuItem";
            свойВариантToolStripMenuItem.Size = new Size(149, 22);
            свойВариантToolStripMenuItem.Text = "Свой вариант";
            // 
            // обИгреToolStripMenuItem
            // 
            обИгреToolStripMenuItem.Name = "обИгреToolStripMenuItem";
            обИгреToolStripMenuItem.Size = new Size(63, 20);
            обИгреToolStripMenuItem.Text = "Об игре";
            обИгреToolStripMenuItem.Click += обИгреToolStripMenuItem_Click;
            // 
            // вернутьсяВМенюToolStripMenuItem
            // 
            вернутьсяВМенюToolStripMenuItem.Name = "вернутьсяВМенюToolStripMenuItem";
            вернутьсяВМенюToolStripMenuItem.Size = new Size(119, 20);
            вернутьсяВМенюToolStripMenuItem.Text = "Вернуться в меню";
            вернутьсяВМенюToolStripMenuItem.Click += вернутьсяВМенюToolStripMenuItem_Click;
            // 
            // выходИзИгрыToolStripMenuItem
            // 
            выходИзИгрыToolStripMenuItem.Name = "выходИзИгрыToolStripMenuItem";
            выходИзИгрыToolStripMenuItem.Size = new Size(100, 20);
            выходИзИгрыToolStripMenuItem.Text = "Выход из игры";
            выходИзИгрыToolStripMenuItem.Click += выходИзИгрыToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 33);
            label1.Name = "label1";
            label1.Size = new Size(33, 15);
            label1.TabIndex = 1;
            label1.Text = "Time";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(150, 33);
            label2.Name = "label2";
            label2.Size = new Size(154, 15);
            label2.TabIndex = 2;
            label2.Text = "Количество флажков: 0/40";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(365, 33);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 4;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "Form2";
            Text = "durilka's Minesweeper: Средний";
            FormClosed += Form2_FormClosed;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem начатьИгруToolStripMenuItem;
        private ToolStripMenuItem обИгреToolStripMenuItem;
        private ToolStripMenuItem вернутьсяВМенюToolStripMenuItem;
        private ToolStripMenuItem выходИзИгрыToolStripMenuItem;
        private ToolStripMenuItem выберитеУровеньСложностиToolStripMenuItem;
        private ToolStripMenuItem легкоToolStripMenuItem;
        private ToolStripMenuItem среднеToolStripMenuItem;
        private ToolStripMenuItem сложноToolStripMenuItem;
        private ToolStripMenuItem свойВариантToolStripMenuItem;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}