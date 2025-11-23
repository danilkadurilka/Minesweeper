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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Microsoft.VisualBasic;
using System.Media;
namespace durilkas_miner
{
    public partial class Menu : Form
    {
        Form1 form1 = new Form1();
        Form2 form2 = new Form2();
        Form3 form3 = new Form3();
        public SoundPlayer PlaySoundTrack;
        public Menu()
        {
            InitializeComponent();
            PlayMusic();
        }
        
        public void PlayMusic()
        {
            string MusLoc = "musicv.wav";
            PlaySoundTrack = new SoundPlayer(MusLoc);
            PlaySoundTrack.PlayLooping();
        }
        public void AboutGame()
        {
            MessageBox.Show("Цель игры «Сапер» — вскрыть пустые ячейки, " +
                "не вскрыв при этом ни одной, содержащей мину.\n" +
                "Уровни распределены следующим образом: \n" +
                "Легкий: поле 9х9 ячеек, 10 мин \n" +
                "Средний: поле 16х16 ячеек, 40 мин \n" +
                "Сложный: поле 30х16 ячеек, 99 мин \n" +
                "Правила игры:\n" +
                "Игра начинается с первого клика по любой ячейке на поле." +
                "\n" +
                "При клике на ячейке она открывается." +
                "\n" +
                "Если в ней находится мина, засчитывается проигрыш.\n" +
                "Если в самой ячейке мины нет, но есть мины в соседних ячейках, " +
                "то отображается число, " +
                "соответствующее количеству мин в соседних ячейках.\n" +
                "Если ни в самой ячейке, " +
                "ни в соседних с ней ячейках нет мин, " +
                "то открываются все соседние пустые ячейки.\n" +
                "Для удобства ячейки с минами можно помечать флажками.\n" +
                "Игра выигрывается, как только открыты все ячейки, не содержащие мин.", "Как играть?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Easy_Click(object sender, EventArgs e)
        {
            string playerName = Interaction.InputBox("Введите имя игрока", "Сначала имя, а потом игра))", "", 540, 200);
            Form1 form1 = new Form1();
            if (string.IsNullOrEmpty(playerName) || string.IsNullOrWhiteSpace(playerName))
                form1.Close();
            else
            {
                this.Hide();
                form1.playerName = playerName;
                form1.Show();
                form1.StartTimer();
            }
        }

        private void Medium_Click(object sender, EventArgs e)
        {
            string playerName = Interaction.InputBox("Введите имя игрока", "Сначала имя, а потом игра))", "", 540, 200);
            Form2 form2 = new Form2();
            if (string.IsNullOrEmpty(playerName))
                form2.Close();
            else
            {
                this.Hide();
                form2.playerName = playerName;
                form2.Show();
                form2.StartTimer();
            }
        }

        private void Hard_Click(object sender, EventArgs e)
        {
            string playerName = Interaction.InputBox("Введите имя игрока", "Сначала имя, а потом игра))", "", 540, 200);
            Form3 form3 = new Form3();
            if (string.IsNullOrEmpty(playerName))
                form3.Close();
            else
            {
                this.Hide();
                form3.playerName = playerName;
                form3.Show();
                form3.StartTimer();
            }
        }

        private void HowToPlay_Click(object sender, EventArgs e)
        {
            AboutGame();
        }

        private void Records_Click(object sender, EventArgs e)
        {
            Records rec = new Records();
            rec.Show();
        }

        private void ExitFromGame_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Menu_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }

}
