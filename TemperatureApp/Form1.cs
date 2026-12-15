namespace TemperatureApp
{
    public partial class Form1 : Form
    {
        List<TemperatureRecord> records = new List<TemperatureRecord>();
        string currentFile = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt";
            saveFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt";

            dataGridView1.ColumnCount = 2;
            dataGridView1.Columns[0].Name = "День";
            dataGridView1.Columns[1].Name = "Температура";
            dataGridView1.Columns[0].Width = 100;
            dataGridView1.Columns[1].Width = 150;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Columns[0].FillWeight = 100;
            dataGridView1.Columns[1].FillWeight = 100;
        }

        private void RefreshTable()
        {
            dataGridView1.Rows.Clear();
            foreach (var r in records)
            {
                dataGridView1.Rows.Add(r.Day, r.Temp);
            }

            double avg = records.Count > 0 ? records.Average(r => r.Temp) : 0;
            statusLabel.Text = "Записей: " + records.Count + " | Средняя: " + avg.ToString("F2");
        }

        private void SaveToFile()
        {
            if (string.IsNullOrEmpty(currentFile)) return;

            using (StreamWriter sw = new StreamWriter(currentFile))
            {
                foreach (var r in records)
                {
                    sw.WriteLine(r.Day + ";" + r.Temp);
                }
            }
            MessageBox.Show("Файл сохранён.");
        }

        private void LoadFromFile()
        {
            records.Clear();

            if (!File.Exists(currentFile)) return;

            using (StreamReader sr = new StreamReader(currentFile))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    var parts = line.Split(';');
                    if (parts.Length == 2)
                    {
                        int day = int.Parse(parts[0]);
                        double temp = double.Parse(parts[1]);
                        records.Add(new TemperatureRecord(day, temp));
                    }
                }
            }
            RefreshTable();
        }

        private void создатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            records.Clear();
            RefreshTable();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Программа для работы с температурами. Вариант 1.", "О программе");
        }

        private void сохранитьКакToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentFile = saveFileDialog1.FileName;
                SaveToFile();
            }
        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentFile = openFileDialog1.FileName;
                LoadFromFile();
            }
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFile))
            {
                сохранитьКакToolStripMenuItem_Click(sender, e);
            }
            else
            {
                SaveToFile();
            }
        }

        private void просмотрToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RefreshTable();
        }

        private void добавитьВНачалоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var f = new RecordForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    records.Insert(0, new TemperatureRecord(f.Day, f.Temp));
                    RefreshTable();
                    SaveToFile();
                }
            }
        }

        private void добавитьВКонецToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var f = new RecordForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    records.Add(new TemperatureRecord(f.Day, f.Temp));
                    RefreshTable();
                    SaveToFile();
                }
            }
        }

        private void добавитьПоНомеруToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string posStr = Microsoft.VisualBasic.Interaction.InputBox(
         "Введите номер позиции (с 1):", "Добавить по номеру", "1");
            if (!int.TryParse(posStr, out int pos)) return;
            if (pos < 1 || pos > records.Count + 1)
            {
                MessageBox.Show("Неверный номер позиции.");
                return;
            }

            using (var f = new RecordForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    records.Insert(pos - 1, new TemperatureRecord(f.Day, f.Temp));
                    RefreshTable();
                    SaveToFile();
                }
            }
        }

        private void удалитьПоНомеруToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string posStr = Microsoft.VisualBasic.Interaction.InputBox(
    "Введите номер записи для удаления (с 1):", "Удалить по номеру", "1");
            if (!int.TryParse(posStr, out int pos)) return;
            if (pos < 1 || pos > records.Count)
            {
                MessageBox.Show("Записи с таким номером нет.");
                return;
            }

            if (MessageBox.Show("Удалить запись №" + pos + "?", "Подтверждение",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            records.RemoveAt(pos - 1);
            RefreshTable();
            SaveToFile();
        }

        private void удалитьПоКлючуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string keyStr = Microsoft.VisualBasic.Interaction.InputBox(
    "Введите день для удаления:", "Удалить по ключу", "1");
            if (!int.TryParse(keyStr, out int key)) return;

            int index = records.FindIndex(r => r.Day == key);
            if (index == -1)
            {
                MessageBox.Show("Запись с таким днём не найдена.");
                return;
            }

            if (MessageBox.Show("Удалить запись с днём " + key + "?", "Подтверждение",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            records.RemoveAt(index);
            RefreshTable();
            SaveToFile();
        }

        private void изменитьПоНомеруToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string posStr = Microsoft.VisualBasic.Interaction.InputBox(
    "Введите номер записи для изменения (с 1):", "Изменить по номеру", "1");
            if (!int.TryParse(posStr, out int pos)) return;
            if (pos < 1 || pos > records.Count)
            {
                MessageBox.Show("Записи с таким номером нет.");
                return;
            }

            using (var f = new RecordForm(records[pos - 1].Day, records[pos - 1].Temp))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    records[pos - 1] = new TemperatureRecord(f.Day, f.Temp);
                    RefreshTable();
                    SaveToFile();
                }
            }
        }

        private void изменитьПоКлючуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string keyStr = Microsoft.VisualBasic.Interaction.InputBox(
    "Введите день для изменения:", "Изменить по ключу", "1");
            if (!int.TryParse(keyStr, out int key)) return;

            int index = records.FindIndex(r => r.Day == key);
            if (index == -1)
            {
                MessageBox.Show("Запись с таким днём не найдена.");
                return;
            }

            using (var f = new RecordForm(records[index].Day, records[index].Temp))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    records[index] = new TemperatureRecord(f.Day, f.Temp);
                    RefreshTable();
                    SaveToFile();
                }
            }
        }

        private void дниВышеСреднейToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (records.Count == 0)
            {
                MessageBox.Show("Нет данных.");
                return;
            }

            double avg = 0;
            foreach (var r in records) avg += r.Temp;
            avg /= records.Count;

            string result = "Средняя температура: " + avg.ToString("F2") + "\n\n";
            result += "Дни выше средней:\n";

            foreach (var r in records)
            {
                if (r.Temp > avg)
                    result += "День " + r.Day + ": " + r.Temp + "\n";
            }

            MessageBox.Show(result, "Дни выше средней");
        }

        private void отрезокСОтрицательнойТемпературойToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (records.Count == 0)
            {
                MessageBox.Show("Нет данных.");
                return;
            }

            int maxLen = 0;
            int curLen = 0;
            int maxStart = -1;
            int curStart = 0;

            for (int i = 0; i < records.Count; i++)
            {
                if (records[i].Temp < 0)
                {
                    if (curLen == 0) curStart = i;
                    curLen++;
                    if (curLen > maxLen)
                    {
                        maxLen = curLen;
                        maxStart = curStart;
                    }
                }
                else
                {
                    curLen = 0;
                }
            }

            if (maxLen == 0)
            {
                MessageBox.Show("Дней с отрицательной температурой нет.");
                return;
            }

            string result = "Самый длинный отрезок: " + maxLen + " дн.\n";
            result += "С " + records[maxStart].Day + " по " + records[maxStart + maxLen - 1].Day + " день.";

            MessageBox.Show(result, "Отрезок с отрицательной температурой");
        }

        private void экспортВCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV файлы (*.csv)|*.csv";
                sfd.FileName = "temperatures.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        sw.WriteLine("День;Температура");
                        foreach (var r in records)
                        {
                            sw.WriteLine(r.Day + ";" + r.Temp);
                        }
                    }
                    MessageBox.Show("Экспорт выполнен.");
                }
            }
        }
    }
}
