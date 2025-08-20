using KR3;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Forms;


namespace KR_3
{
    public partial class Marsh : Form
    {
        private string pathway = "D:\\save.txt";
        private readonly SortableBindingList<WAYS> DGways = new SortableBindingList<WAYS>();
        private readonly SortableBindingList<WAYS> DGsearch = new SortableBindingList<WAYS>();
        public Marsh()
        {
            InitializeComponent();
            dataGridView1.DataSource = DGways;
            dataGridView2.DataSource = DGsearch;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Add_Click(object sender, EventArgs e)
        {
            FormWay FW = new FormWay();
            FW.ShowDialog();
            if (FW.GetOrder() != null)
                DGways.Add(FW.GetOrder());
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (DGways.Count != 0)
                DGways.RemoveAt(dataGridView1.CurrentCell.RowIndex);
            else
            {
                MessageBox.Show(
                    "Нечего удалять",
                    "Ошибка!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            File.WriteAllLines(pathway, DGways.Select(s => s.ToString()));
        }
        private void Open_Click(object sender, EventArgs e)
        {
            DGways.Clear();
            foreach (string line in File.ReadLines(pathway))
            {
                if (line == "") continue;
                string[] newSTR = line.Replace(":",",").Split(',');
                newSTR[1] = newSTR[1].Trim();
                newSTR[3] = newSTR[3].Trim();
                newSTR[5] = newSTR[5].Trim();
                DGways.Add(new WAYS(newSTR[1],
                    newSTR[3],
                    newSTR[5]));
            }

        }

        private void Sort_Click(object sender, EventArgs e)
        {
            try { dataGridView1.Sort(dataGridView1.Columns[dataGridView1.CurrentCell.ColumnIndex], ListSortDirection.Ascending); }
            catch {
                MessageBox.Show(
                    "Вы не выбрали столбец!",
                    "Ошибка!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Search_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchText.Text))
            {
                MessageBox.Show(
                    "Нет критерия поиска",
                    "Ошибка!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            DGsearch.Clear();
            string res = SearchText.Text;

            foreach (WAYS way in DGways)
            {
                if (res == way.Start ||
                    res == way.End ||
                    res == way.Number)
                {
                    DGsearch.Add(way);
                }
            }
            if (DGsearch.Count == 0)
                MessageBox.Show(
                    "Ничего не найдено",
                    "Ошибка!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void File_Click(object sender, EventArgs e)
        {
            OpenFileDialog Fd = new OpenFileDialog();
            Fd.Title = "Выберите файл";
            Fd.InitialDirectory = @"D:\";
            Fd.Filter = "Текстовые файлы (*.txt *.rtf)|*.txt;*.rtf|Все файлы|*.*";
            if (Fd.ShowDialog() == DialogResult.OK)
                pathway = Fd.FileName;
        }
    }
}
