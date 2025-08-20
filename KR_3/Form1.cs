using KR3;
using System;
using System.Linq;
using System.Windows.Forms;

namespace KR_3
{
    public partial class FormWay : Form
    {
        private bool isNULLorERROR;
        public FormWay()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void OK_Click(object sender, EventArgs e)
        {
            if (new[] { StartW, EndW, NumberW }.Any(t => string.IsNullOrWhiteSpace(t.Text)))// проверка на пустоту полей
            {
                ShowErrorAndSetFlag("Где-то пропущено значение");
                return;
            }
            isNULLorERROR = false;
            this.Close();
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        internal WAYS GetOrder()
        {
            if (isNULLorERROR) return null;

            try
            {
                return new WAYS(this.StartW.Text, this.EndW.Text, this.NumberW.Text);
            }
            catch (System.FormatException)
            {
                return null;
            }
        }

        public void ShowErrorAndSetFlag(string errorText)
        {
            MessageBox.Show(
                        errorText,
                        "Ошибка!",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
            isNULLorERROR = true;
        }
    }
}