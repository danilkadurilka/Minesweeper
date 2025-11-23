using System.Globalization;
using System.Media;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;
using Microsoft.VisualBasic;
namespace durilkas_miner
{
    public partial class Form1 : Form
    {
        public const int MapSize1_Easy = 9;
        public const int MapSize2_Easy = 9;
        public const int CellSize = 50;
        public const int SizeOfNumbersArr = 8;
        public int[,] map_easy = new int[MapSize1_Easy, MapSize2_Easy];
        public PictureBox[,] PB_easy = new PictureBox[MapSize1_Easy, MapSize2_Easy];
        public bool FirstClick = false;
        private System.Windows.Forms.Timer gameTimer;
        public TimeSpan gameTime;
        public string playerName;
        public TimeSpan TimeElapsed;
        Bitmap Tile, OpenedTile, Mine;
        public Bitmap[] Numbers = new Bitmap[SizeOfNumbersArr];
        public Form1()
        {   
            InitializeComponent();
            Tile = new Bitmap(new Bitmap("Pictures/tile.ico"), new Size(CellSize, CellSize));
            OpenedTile = new Bitmap(new Bitmap("Pictures/dd.jpg"), new Size(CellSize, CellSize));
            Mine = new Bitmap(new Bitmap("Pictures/mine.png"), new Size(CellSize, CellSize));
            LoadPictNumbers(Numbers);
            Form1Size();
            InitializeMap();
            CreatePictBoxes(PB_easy, MapSize1_Easy, MapSize2_Easy);
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += new EventHandler(gameTimer_Tick);
            gameTime = TimeSpan.Zero;
            
        }
        
        public void LoadPictNumbers(Bitmap[] Numbers)
        {
            for (int i = 0; i < Numbers.Length; i++)
                Numbers[i] = new Bitmap(new Bitmap("Pictures/num" + (i+1).ToString() + ".png"), new Size(CellSize, CellSize));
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

        public void CalculateMinesAround()
        {
            for (int i = 0; i < MapSize1_Easy; i++)
            {
                for (int j = 0; j < MapSize2_Easy; j++)
                {
                    if (map_easy[i, j] != -1)
                    {
                        int count = 0;
                        for (int x = i - 1; x <= i + 1; x++)
                        {
                            for (int y = j - 1; y <= j + 1; y++)
                            {
                                if (x >= 0 && x < MapSize1_Easy && y >= 0 && y < MapSize2_Easy && map_easy[x, y] == -1)
                                {
                                    count++;
                                }
                            }
                        }
                        map_easy[i, j] = count;
                    }
                }
            }
        }
        public void OpenCell(int i, int j)
        {
            if (i < 0 || i >= MapSize1_Easy || j < 0 || j >= MapSize2_Easy || map_easy[i, j] == -1)
                return;
            if (PB_easy[i, j].Enabled)
            {
                if (map_easy[i, j] != 0)
                    PB_easy[i, j].Image = Numbers[(map_easy[i, j] - 1)];
                PB_easy[i, j].Enabled = false;

                if (map_easy[i, j] == 0)
                {
                    for (int x = i - 1; x <= i + 1; x++)
                    {
                        for (int y = j - 1; y <= j + 1; y++)
                        {
                            PB_easy[i, j].Image = OpenedTile;
                            OpenCell(x, y);
                        }
                    }
                }
            }
        }
        public void PrintMines()
        {
            for (int i = 0; i < MapSize1_Easy; i++)
            {
                for (int j = 0; j < MapSize2_Easy; j++)
                {
                    if (map_easy[i, j] == -1)
                        PB_easy[i, j].Image = Mine;
                }
            }
        }   
        private void PB_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            PictureBox pbut = sender as PictureBox;
            Bitmap Num = sender as Bitmap;
            int i_bt = (pbut.Top - 50) / CellSize;
            int j_bt = pbut.Left / CellSize;
            if (e.Button == MouseButtons.Right)
            {
                if (pbut.Text == "f")
                {
                    pbut.Image = Tile;
                    pbut.Text = "";
                    label2.Text = $"Êîëè÷åñòâî ôëàæêîâ: {CountFlags()}/10";
                }
                else if (CountFlags() < 10)
                {
                    pbut.Image = new Bitmap(new Bitmap("Pictures/flag.ico"), new Size(CellSize, CellSize));
                    pbut.Text = "f";
                    label2.Text = $"Êîëè÷åñòâî ôëàæêîâ: {CountFlags()}/10";
                }

            }
            else if (e.Button == MouseButtons.Left)
            {
                if (pbut.Text == "f")
                    return;
                if (!FirstClick)
                {
                    FirstClick = true;
                    FillMines(i_bt, j_bt);
                    CalculateMinesAround();
                    OpenCell(i_bt, j_bt);
                    return;
                }

                if (map_easy[i_bt, j_bt] != -1)
                {
                    if (map_easy[i_bt, j_bt] == 0)
                    {
                        OpenCell(i_bt, j_bt);
                        PB_easy[i_bt, j_bt].Image = OpenedTile;
                    }
                    else
                    {
                        PB_easy[i_bt, j_bt].Text = map_easy[i_bt, j_bt].ToString();
                        PB_easy[i_bt, j_bt].Image = Numbers[(map_easy[i_bt, j_bt] - 1)];
                        PB_easy[i_bt, j_bt].Enabled = false;
                    }
                }
                else
                {
                    PrintMines();
                    // Ïðîèãðûø
                    StopTimer();
                    MessageBox.Show("Âû ïðîèãðàëè!");
                    Close();
                }
                if (CheckWin())
                {
                    StopTimer();
                    MessageBox.Show("Ïîçäðàâëÿåì, âû âûèãðàëè!");
                    SaveResultToFile_Easy(playerName, gameTime);
                    Close();
                }
            }

        }
        public void CreatePictBoxes(PictureBox[,] PB_easy, int MapSize1_Easy, int MapSize2_Easy)
        {
            for (int i = 0; i < MapSize1_Easy; i++)
            {
                for (int j = 0; j < MapSize2_Easy; j++)
                {
                    PB_easy[i, j] = new PictureBox();
                    PB_easy[i, j].Width = CellSize;
                    PB_easy[i, j].Height = CellSize;
                    PB_easy[i, j].Left = j * CellSize;
                    PB_easy[i, j].Top = i * CellSize + 50;
                    PB_easy[i, j].Image = Tile;
                    PB_easy[i, j].BorderStyle = BorderStyle.Fixed3D;
                    PB_easy[i, j].MouseDown += PB_MouseDown;
                    Controls.Add(PB_easy[i, j]);
                }
            }
        }
        public int CountFlags()
        {
            int count = 0;
            for (int i = 0; i < MapSize1_Easy; i++)
            {
                for (int j = 0; j < MapSize2_Easy; j++)
                {
                    if (PB_easy[i, j].Text?.ToString() == "f")
                    {
                        count++;
                    }
                }
            }
            return count;
        }
        public bool CheckWin()
        {
            int totalCells = MapSize1_Easy * MapSize2_Easy;
            int openedCells = 0;
            for (int i = 0; i < MapSize1_Easy; i++)
            {
                for (int j = 0; j < MapSize2_Easy; j++)
                {
                    if (!PB_easy[i, j].Enabled)
                        openedCells++;
                }
            }
            return openedCells == totalCells - 10; // 10 - êîëè÷åñòâî ìèí
        }
        public void Form1Size()
        {
            this.Width = MapSize2_Easy * CellSize + 100;
            this.Height = MapSize1_Easy * CellSize + 100;
        }
        public void InitializeMap()
        {
            for (int i = 0; i < MapSize1_Easy; i++)
            {
                for (int j = 0; j < MapSize2_Easy; j++)
                {
                    map_easy[i, j] = 0;
                }
            }
        }
        public void FillMines(int row, int col)
        {
            int mines = 10;
            Random rnd = new Random();
            for (int k = 0; k < mines; k++)
            {
                int i0, j0;
                do
                {
                    i0 = rnd.Next(MapSize1_Easy);
                    j0 = rnd.Next(MapSize2_Easy);
                }
                while (map_easy[i0, j0] == -1 || (i0 == row && j0 == col));
                map_easy[i0, j0] = -1;
            }

        }
        public void SaveResultToFile_Easy(string playerName, TimeSpan gameTime)
        {
            string FileLocation_Easy = "results_easy.txt";
            string Res_Easy = $"{playerName} {gameTime.ToString(@"hh\:mm\:ss")}";
            if (!File.Exists(FileLocation_Easy))
            {
                File.Create(FileLocation_Easy).Close();
            }

            File.AppendAllText(FileLocation_Easy, Res_Easy + Environment.NewLine);
        }
        
        private void ëåãêîToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void ñðåäíåToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void ñëîæíîToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void âûõîäÈçÈãðûToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void âåðíóòüñÿÂÌåíþToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
        }

        private void îáÈãðåToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.AboutGame();
        }
    }
}
