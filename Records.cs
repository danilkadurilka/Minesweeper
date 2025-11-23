using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace durilkas_miner
{
    public partial class Records : Form
    {
        ChooseRec ChRec;
        public Records()
        {
            InitializeComponent();
        }
        private void Easy_Button_Click(object sender, EventArgs e)
        {
            ChRec = new ChooseRec("results_easy.txt");
            ChRec.Show();
        }

        private void Medium_Button_Click(object sender, EventArgs e)
        {
            ChRec = new ChooseRec("results_medium.txt");
            ChRec.Show();
        }

        private void Hard_Button_Click(object sender, EventArgs e)
        {
            ChRec = new ChooseRec("results_hard.txt");
            ChRec.Show();
        }
    }
}
