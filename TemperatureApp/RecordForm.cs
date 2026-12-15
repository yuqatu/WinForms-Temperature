using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TemperatureApp
{
    public partial class RecordForm : Form
    {
        public int Day { get; private set; }
        public double Temp { get; private set; }

        public RecordForm()
        {
            InitializeComponent();
        }

        public RecordForm(int day, double temp) : this()
        {
            textBoxDay.Text = day.ToString();
            textBoxTemp.Text = temp.ToString();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxDay.Text, out int day) || day < 1 || day > 31)
            {
                MessageBox.Show("Введите день от 1 до 31.", "Ошибка");
                return;
            }

            if (!double.TryParse(textBoxTemp.Text, out double temp))
            {
                MessageBox.Show("Введите температуру числом.", "Ошибка");
                return;
            }

            Day = day;
            Temp = temp;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
