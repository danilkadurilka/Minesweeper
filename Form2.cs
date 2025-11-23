using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace durilkas_miner
{
    public partial class Form2 : Form
    {
        public const int MapSize1_Medium = 16;
        public const int MapSize2_Medium = 16;
        public const int CellSize = 50;
        public const int SizeOfNumbersArr = 8;
        public int[,] map_medium = new int[MapSize1_Medium, MapSize2_Medium];
        public PictureBox[,] PB_medium = new PictureBox[MapSize1_Medium, MapSize2_Medium];
        public bool FirstClick = false;
        private System.Windows.Forms.Timer gameTimer;
        public TimeSpan gameTime;
        public string playerName;
        public TimeSpan TimeElapsed;
        Bitmap Tile, OpenedTile, Mine;
        public Bitmap[] Numbers_Medium = new Bitmap[SizeOfNumbersArr];
        public Form2()
        {
            InitializeComponent();
            Tile = new Bitmap(new Bitmap("Pictures/tile.ico"), new Size(CellSize, CellSize));
            OpenedTile = new Bitmap(new Bitmap("Pictures/dd.jpg"), new Size(CellSize, CellSize));
            Mine = new Bitmap(new Bitmap("Pictures/mine.png"), new Size(CellSize, CellSize));
            LoadPictNumbers(Numbers_Medium);
            Form2Size_Medium();
            InitializeMap_Medium();
            CreatePictBoxes_Medium(PB_medium, MapSize1_Medium, MapSize2_Medium);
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
        public void CalculateMinesAround_Medium()
        {
            for (int i = 0; i < MapSize1_Medium; i++)
            {
                for (int j = 0; j < MapSize2_Medium; j++)
                {
                    if (map_medium[i, j] != -1)
                    {
                        int count = 0;
                        for (int x = i - 1; x <= i + 1; x++)
                        {
                            for (int y = j - 1; y <= j + 1; y++)
                            {
                                if (x >= 0 && x < MapSize1_Medium && y >= 0 && y < MapSize2_Medium && map_medium[x, y] == -1)
                                {
                                    count++;
                                }
                            }
                        }
                        map_medium[i, j] = count;
                    }
                }
            }
        }
        public void OpenCell_Medium(int i, int j)
        {
            if (i < 0 || i >= MapSize1_Medium || j < 0 || j >= MapSize2_Medium || map_medium[i, j] == -1)
                return;

            if (PB_medium[i, j].Enabled)
            {
                if (map_medium[i, j] != 0)
                    PB_medium[i, j].Image = Numbers_Medium[(map_medium[i, j] - 1)];
                PB_medium[i, j].Enabled = false;

                if (map_medium[i, j] == 0)
                {
                    for (int x = i - 1; x <= i + 1; x++)
                    {
                        for (int y = j - 1; y <= j + 1; y++)
                        {
                            PB_medium[i, j].Image = OpenedTile;
                            OpenCell_Medium(x, y);
                        }
                    }
                }
            }
        }
        private void PB_MouseDown_Medium(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            PictureBox pbut_m = sender as PictureBox;
            Bitmap Num_Medium = sender as Bitmap;
            int i_btm = (pbut_m.Top - 50) / CellSize;
            int j_btm = pbut_m.Left / CellSize;
            if (e.Button == MouseButtons.Right)
            {
                if (pbut_m.Text == "f")
                {
                    pbut_m.Image = Tile;
                    pbut_m.Text = "";
                    label2.Text = $"Количество флажков: {CountFlags()}/40";
                }
                else if (CountFlags() < 40)
                {
                    pbut_m.Image = new Bitmap(new Bitmap("Pictures/flag.ico"), new Size(CellSize, CellSize)); ;
                    pbut_m.Text = "f";
                    label2.Text = $"Количество флажков: {CountFlags()}/40";
                }
            }
            else if (e.Button == MouseButtons.Left)
            {
                if (pbut_m.Text == "f")
                    return;
                if (!FirstClick)
                {
                    FirstClick = true;
                    FillMines_Medium(i_btm, j_btm);
                    CalculateMinesAround_Medium();
                    OpenCell_Medium(i_btm, j_btm);
                    return;
                }

                if (map_medium[i_btm, j_btm] != -1)
                {
                    if (map_medium[i_btm, j_btm] == 0)
                    {
                        OpenCell_Medium(i_btm, j_btm);
                        PB_medium[i_btm, j_btm].Image = OpenedTile;
                    }
                    else
                    {
                        PB_medium[i_btm, j_btm].Text = map_medium[i_btm, j_btm].ToString();
                        PB_medium[i_btm, j_btm].Image = Numbers_Medium[(map_medium[i_btm, j_btm] - 1)];
                        PB_medium[i_btm, j_btm].Enabled = false;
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
                if (CheckWin_Medium())
                {
                    StopTimer();
                    MessageBox.Show("Поздравляем, вы выиграли!");
                    SaveResultToFile_Medium(playerName, gameTime);
                    Close();
                }
            }
        }
        public void PrintMines()
        {
            for (int i = 0; i < MapSize1_Medium; i++)
            {
                for (int j = 0; j < MapSize2_Medium; j++)
                {
                    if (map_medium[i, j] == -1)
                        PB_medium[i, j].Image = Mine;
                }
            }
        }
        public void CreatePictBoxes_Medium(PictureBox[,] PB_medium, int MapSize1_Medium, int MapSize2_Medium)
        {
            for (int i = 0; i < MapSize1_Medium; i++)
            {
                for (int j = 0; j < MapSize2_Medium; j++)
                {
                    PB_medium[i, j] = new PictureBox();
                    PB_medium[i, j].Width = CellSize;
                    PB_medium[i, j].Height = CellSize;
                    PB_medium[i, j].Left = j * CellSize;
                    PB_medium[i, j].Top = i * CellSize + 50;
                    PB_medium[i, j].Image = Tile;
                    PB_medium[i, j].BorderStyle = BorderStyle.Fixed3D;
                    PB_medium[i, j].MouseDown += PB_MouseDown_Medium;
                    Controls.Add(PB_medium[i, j]);
                }
            }
        }
        public int CountFlags()
        {
            int count = 0;
            for (int i = 0; i < MapSize1_Medium; i++)
            {
                for (int j = 0; j < MapSize2_Medium; j++)
                {
                    if (PB_medium[i, j].Text?.ToString() == "f")
                    {
                        count++;
                    }
                }
            }
            return count;
        }
        public bool CheckWin_Medium()
        {
            int totalCells = MapSize1_Medium * MapSize2_Medium;
            int openedCells = 0;
            for (int i = 0; i < MapSize1_Medium; i++)
            {
                for (int j = 0; j < MapSize2_Medium; j++)
                {
                    if (!PB_medium[i, j].Enabled)
                        openedCells++;
                }
            }
            return openedCells == totalCells - 40; 
        }
        public void Form2Size_Medium()
        {
            this.Width = MapSize2_Medium * CellSize + 100;
            this.Height = MapSize1_Medium * CellSize + 100;
        }
        public void InitializeMap_Medium()
        {
            for (int i = 0; i < MapSize1_Medium; i++)
            {
                for (int j = 0; j < MapSize2_Medium; j++)
                {
                    map_medium[i, j] = 0;
                }
            }
        }
        public void FillMines_Medium(int row, int col)
        {
            int mines = 40;
            Random rnd = new Random();
            for (int k = 0; k < mines; k++)
            {
                int i0, j0;
                do
                {
                    i0 = rnd.Next(MapSize1_Medium);
                    j0 = rnd.Next(MapSize2_Medium);
                }
                while (map_medium[i0, j0] == -1 || (i0 == row && j0 == col));
                map_medium[i0, j0] = -1;
            }

        }
        public void SaveResultToFile_Medium(string playerName, TimeSpan gameTime)
        {
            string FileLocation_Medium = "results_medium.txt";
            string Res_Medium = $"{playerName} {gameTime.ToString(@"hh\:mm\:ss")}";

            if (!File.Exists(FileLocation_Medium))
            {
                File.Create(FileLocation_Medium).Close();
            }

            File.AppendAllText(FileLocation_Medium, Res_Medium + Environment.NewLine);
        }

        private void легкоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void среднеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            this.Close();
            form2.Show();
        }

        private void сложноToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void выходИзИгрыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void вернутьсяВМенюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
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
