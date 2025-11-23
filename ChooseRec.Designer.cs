namespace durilkas_miner
{
    partial class ChooseRec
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
            recordsListView = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            SuspendLayout();
            // 
            // recordsListView
            // 
            recordsListView.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2 });
            recordsListView.Dock = DockStyle.Fill;
            recordsListView.Enabled = false;
            recordsListView.Font = new Font("Segoe Script", 15F);
            recordsListView.Location = new Point(0, 0);
            recordsListView.Name = "recordsListView";
            recordsListView.Size = new Size(604, 296);
            recordsListView.TabIndex = 0;
            recordsListView.UseCompatibleStateImageBehavior = false;
            recordsListView.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Игрок";
            columnHeader1.Width = 400;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Время";
            columnHeader2.Width = 200;
            // 
            // ChooseRec
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(604, 296);
            Controls.Add(recordsListView);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ChooseRec";
            Text = "durilka's Minesweeper: Таблица рекордов ";
            ResumeLayout(false);
        }

        #endregion

        private ListView recordsListView;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
    }
}