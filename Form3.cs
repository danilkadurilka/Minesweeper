using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace durilkas_miner
{
    public partial class Form3 : Form
    {
        public const int MapSize1_Hard = 16;
        public const int MapSize2_Hard = 30;
        public const int CellSize = 50;
        public const int SizeOfNumbersArr = 8;
        public int[,] map_hard = new int[MapSize1_Hard, MapSize2_Hard];
        public PictureBox[,] PB_hard = new PictureBox[MapSize1_Hard, MapSize2_Hard];
        public bool FirstClick = false;
        private System.Windows.Forms.Timer gameTimer;
        public TimeSpan gameTime;
        public string playerName;
        public TimeSpan TimeElapsed;
        Bitmap Tile, OpenedTile, Mine;
        public Bitmap[] Numbers_Hard = new Bitmap[SizeOfNumbersArr];
        public Form3()
        {
            InitializeComponent();
            Tile = new Bitmap(new Bitmap("Pictures/tile.ico"), new Size(CellSize, CellSize));
            OpenedTile = new Bitmap(new Bitmap("Pictures/dd.jpg"), new Size(CellSize, CellSize));
            Mine = new Bitmap(new Bitmap("Pictures/mine.png"), new Size(CellSize, CellSize));
            LoadPictNumbers(Numbers_Hard);
            Form3Size_Hard();
            InitializeMap_Hard();
            CreatePictBoxes_Hard(PB_hard, MapSize1_Hard, MapSize2_Hard);
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += new EventHandler(gameTimer_Tick);
            gameTime = TimeSpan.Zero;
        }
        public void LoadPictNumbers(Bitmap[] Numbers_Medium)
        {
            for (int i = 0; i < Numbers_Medium.Length; i++)
                Numbers_Medium[i] = new Bitmap(new Bitmap("Pictures/num" + (i + 1).ToString() + ".png"), new Size(CellSize, CellSize));
        }
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            gameTime = gameTime.Add(TimeSpan.FromSeconds(1));
            label1.Text = gameTime.ToString(@"mm\:ss");
            label3.Text = playerName;
        }
        public void StartTimer()
        {
            gameTimer.Start();
        }
        public void StopTimer()
        {
            gameTimer.Stop();
            TimeElapsed = gameTime;
        }
        public void CalculateMinesAround_Hard()
        {
            for (int i = 0; i < MapSize1_Hard; i++)
            {
                for (int j = 0; j < MapSize2_Hard; j++)
                {
                    if (map_hard[i, j] != -1)
                    {
                        int count = 0;
                        for (int x = i - 1; x <= i + 1; x++)
                        {
                            for (int y = j - 1; y <= j + 1; y++)
                            {
                                if (x >= 0 && x < MapSize1_Hard && y >= 0 && y < MapSize2_Hard && map_hard[x, y] == -1)
                                {
                                    count++;
                                }
                            }
                        }
                        map_hard[i, j] = count;
                    }
                }
            }
        }
        public void OpenCell_Hard(int i, int j)
        {
            if (i < 0 || i >= MapSize1_Hard || j < 0 || j >= MapSize2_Hard || map_hard[i, j] == -1) return;

            if (PB_hard[i, j].Enabled)
            {
                if (map_hard[i, j] != 0)
                    PB_hard[i, j].Image = Numbers_Hard[(map_hard[i, j] - 1)];
                PB_hard[i, j].Enabled = false;

                if (map_hard[i, j] == 0)
                {
                    for (int x = i - 1; x <= i + 1; x++)
                    {
                        for (int y = j - 1; y <= j + 1; y++)
                        {
                            PB_hard[i, j].Image = OpenedTile;
                            OpenCell_Hard(x, y);
                        }
                    }
                }
            }
        }
        private void PB_MouseDown_Hard(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            PictureBox pbut_h = sender as PictureBox;
            Bitmap Num_Hard = sender as Bitmap;
            int i_bth = (pbut_h.Top - 50) / CellSize;
            int j_bth = pbut_h.Left / CellSize;
            if (e.Button == MouseButtons.Right)
            {
                if (pbut_h.Text == "f")
                {
                    pbut_h.Image = Tile;
                    pbut_h.Text = "";
                    label2.Text = $"Количество флажков: {CountFlags()}/99";
                }
                else if (CountFlags() < 99)
                {
                    pbut_h.Image = new Bitmap(new Bitmap("Pictures/flag.ico"), new Size(CellSize, CellSize)); ;
                    pbut_h.Text = "f";
                    label2.Text = $"Количество флажков: {CountFlags()}/99";
                }

            }
            else if (e.Button == MouseButtons.Left)
            {
                if (pbut_h.Text == "f")
                    return;
                if (!FirstClick)
                {
                    FirstClick = true;
                    FillMines_Hard(i_bth, j_bth);
                    CalculateMinesAround_Hard();
                    OpenCell_Hard(i_bth, j_bth);
                    return;
                }

                if (map_hard[i_bth, j_bth] != -1)
                {
                    if (map_hard[i_bth, j_bth] == 0)
                    {
                        OpenCell_Hard(i_bth, j_bth);
                        PB_hard[i_bth, j_bth].Image = OpenedTile;
                    }
                    else
                    {
                        PB_hard[i_bth, j_bth].Text = map_hard[i_bth, j_bth].ToString();
                        PB_hard[i_bth, j_bth].Image = Numbers_Hard[(map_hard[i_bth, j_bth] - 1)];
                        PB_hard[i_bth, j_bth].Enabled = false;
                    }
                }
                else
                {
                    PrintMines();
                    // Проигрыш
                    StopTimer();
                    MessageBox.Show("Вы проиграли!");
                    Close();
                }
                if (CheckWin_Hard())
                {
                    StopTimer();
                    MessageBox.Show("Поздравляем, вы выиграли!");
                    SaveResultToFile_Hard(playerName, gameTime);
                    Close();
                }
            }

        }
        public void PrintMines()
        {
            for (int i = 0; i < MapSize1_Hard; i++)
            {
                for (int j = 0; j < MapSize2_Hard; j++)
                {
                    if (map_hard[i, j] == -1)
                        PB_hard[i, j].Image = Mine;
                }
            }
        }
        public void CreatePictBoxes_Hard(PictureBox[,] PB_hard, int MapSize1_Hard, int MapSize2_Hard)
        {
            for (int i = 0; i < MapSize1_Hard; i++)
            {
                for (int j = 0; j < MapSize2_Hard; j++)
                {
                    PB_hard[i, j] = new PictureBox();
                    PB_hard[i, j].Width = CellSize;
                    PB_hard[i, j].Height = CellSize;
                    PB_hard[i, j].Left = j * CellSize;
                    PB_hard[i, j].Top = i * CellSize + 50;
                    PB_hard[i, j].Image = Tile;
                    PB_hard[i, j].BorderStyle = BorderStyle.Fixed3D;
                    PB_hard[i, j].MouseDown += PB_MouseDown_Hard;
                    Controls.Add(PB_hard[i, j]);
                }
            }
        }
        public int CountFlags()
        {
            int count = 0;
            for (int i = 0; i < MapSize1_Hard; i++)
            {
                for (int j = 0; j < MapSize2_Hard; j++)
                {
                    if (PB_hard[i, j].Text?.ToString() == "f")
                    {
                        count++;
                    }
                }
            }
            return count;
        }
        public bool CheckWin_Hard()
        {
            int totalCells = MapSize1_Hard * MapSize2_Hard;
            int openedCells = 0;
            for (int i = 0; i < MapSize1_Hard; i++)
            {
                for (int j = 0; j < MapSize2_Hard; j++)
                {
                    if (!PB_hard[i, j].Enabled)
                        openedCells++;
                }
            }
            return openedCells == totalCells - 99; // 99 - количество мин
        }
        public void Form3Size_Hard()
        {
            this.Width = MapSize2_Hard * CellSize + 100;
            this.Height = MapSize1_Hard * CellSize + 100;
        }
        public void InitializeMap_Hard()
        {
            for (int i = 0; i < MapSize1_Hard; i++)
            {
                for (int j = 0; j < MapSize2_Hard; j++)
                {
                    map_hard[i, j] = 0;
                }
            }
        }
        public void FillMines_Hard(int row, int col)
        {
            int mines = 99;
            Random rnd = new Random();
            for (int k = 0; k < mines; k++)
            {
                int i0, j0;
                do
                {
                    i0 = rnd.Next(MapSize1_Hard);
                    j0 = rnd.Next(MapSize2_Hard);
                }
                while (map_hard[i0, j0] == -1 || (i0 == row && j0 == col));
                map_hard[i0, j0] = -1;
            }

        }
        public void SaveResultToFile_Hard(string playerName, TimeSpan gameTime)
        {
            string FileLocation_Hard = "results_hard.txt";
            string Res_Hard = $"{playerName} {gameTime.ToString(@"hh\:mm\:ss")}";

            if (!File.Exists(FileLocation_Hard))
            {
                File.Create(FileLocation_Hard).Close();
            }

            File.AppendAllText(FileLocation_Hard, Res_Hard + Environment.NewLine);
        }
        private void легкоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            this.Close();
            form1.Show();
        }

        private void сркToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void сложноToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void выйтиИзИгрыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void вернутьсяВМенюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form3_FormClosed(object sender, FormClosedEventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
        }

        private void обИгреToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.AboutGame();
        }
    }
}





