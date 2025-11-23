using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace durilkas_miner
{
    public partial class ChooseRec : Form
    {
        public Dictionary<string, TimeSpan> Record = new Dictionary<string, TimeSpan>();
        string path;
        public ChooseRec(string path)
        {
            this.path = path;
            InitializeComponent();
            ReadRecord();
            SortRecs();
        }
        public void ReadRecord()
        {
            using (StreamReader read = new StreamReader(path))
            {
                string line;
                while ((line = read.ReadLine()) != null)
                {
                    string[] parts = line.Split(' ');
                    if (parts.Length == 2)
                    {
                        string name = parts[0];
                        TimeSpan score = TimeSpan.Parse(parts[1]);
                        Record[name] = score;
                    }
                }
            }
            while (Record.Count > 5)
            {
                var sortedRecords = Record.OrderBy(x => x.Value);
                Record.Remove(sortedRecords.First().Key);
                FileForInputRecords();
            }
        }
        private void SortRecs()
        {
            recordsListView.Items.Clear();
            var sortedRecords = Record.OrderBy(x => x.Value);
            foreach (var record in sortedRecords)
            {
                ListViewItem item = new ListViewItem(record.Key);
                item.SubItems.Add(record.Value.ToString());
                recordsListView.Items.Add(item);
            }
        }

        private void FileForInputRecords()
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                foreach (var record in Record)
                {
                    writer.WriteLine($"{record.Key} {record.Value}");
                }
            }
        }
    }
}
