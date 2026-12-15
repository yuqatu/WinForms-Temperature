namespace TemperatureApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            создатьToolStripMenuItem = new ToolStripMenuItem();
            открытьToolStripMenuItem = new ToolStripMenuItem();
            сохранитьToolStripMenuItem = new ToolStripMenuItem();
            сохранитьКакToolStripMenuItem = new ToolStripMenuItem();
            записиToolStripMenuItem = new ToolStripMenuItem();
            просмотрToolStripMenuItem = new ToolStripMenuItem();
            добавитьВНачалоToolStripMenuItem = new ToolStripMenuItem();
            добавитьВКонецToolStripMenuItem = new ToolStripMenuItem();
            добавитьПоНомеруToolStripMenuItem = new ToolStripMenuItem();
            удалитьПоНомеруToolStripMenuItem = new ToolStripMenuItem();
            удалитьПоКлючуToolStripMenuItem = new ToolStripMenuItem();
            изменитьПоНомеруToolStripMenuItem = new ToolStripMenuItem();
            изменитьПоКлючуToolStripMenuItem = new ToolStripMenuItem();
            заданиеToolStripMenuItem = new ToolStripMenuItem();
            дниВышеСреднейToolStripMenuItem = new ToolStripMenuItem();
            отрезокСОтрицательнойТемпературойToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            dataGridView1 = new DataGridView();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, записиToolStripMenuItem, заданиеToolStripMenuItem, справкаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { создатьToolStripMenuItem, открытьToolStripMenuItem, сохранитьToolStripMenuItem, сохранитьКакToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(48, 20);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // создатьToolStripMenuItem
            // 
            создатьToolStripMenuItem.Name = "создатьToolStripMenuItem";
            создатьToolStripMenuItem.Size = new Size(154, 22);
            создатьToolStripMenuItem.Text = "Создать";
            создатьToolStripMenuItem.Click += создатьToolStripMenuItem_Click;
            // 
            // открытьToolStripMenuItem
            // 
            открытьToolStripMenuItem.Name = "открытьToolStripMenuItem";
            открытьToolStripMenuItem.Size = new Size(154, 22);
            открытьToolStripMenuItem.Text = "Открыть";
            открытьToolStripMenuItem.Click += открытьToolStripMenuItem_Click;
            // 
            // сохранитьToolStripMenuItem
            // 
            сохранитьToolStripMenuItem.Name = "сохранитьToolStripMenuItem";
            сохранитьToolStripMenuItem.Size = new Size(154, 22);
            сохранитьToolStripMenuItem.Text = "Сохранить";
            сохранитьToolStripMenuItem.Click += сохранитьToolStripMenuItem_Click;
            // 
            // сохранитьКакToolStripMenuItem
            // 
            сохранитьКакToolStripMenuItem.Name = "сохранитьКакToolStripMenuItem";
            сохранитьКакToolStripMenuItem.Size = new Size(154, 22);
            сохранитьКакToolStripMenuItem.Text = "Сохранить как";
            сохранитьКакToolStripMenuItem.Click += сохранитьКакToolStripMenuItem_Click;
            // 
            // записиToolStripMenuItem
            // 
            записиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { просмотрToolStripMenuItem, добавитьВНачалоToolStripMenuItem, добавитьВКонецToolStripMenuItem, добавитьПоНомеруToolStripMenuItem, удалитьПоНомеруToolStripMenuItem, удалитьПоКлючуToolStripMenuItem, изменитьПоНомеруToolStripMenuItem, изменитьПоКлючуToolStripMenuItem });
            записиToolStripMenuItem.Name = "записиToolStripMenuItem";
            записиToolStripMenuItem.Size = new Size(59, 20);
            записиToolStripMenuItem.Text = "Записи";
            // 
            // просмотрToolStripMenuItem
            // 
            просмотрToolStripMenuItem.Name = "просмотрToolStripMenuItem";
            просмотрToolStripMenuItem.Size = new Size(190, 22);
            просмотрToolStripMenuItem.Text = "Просмотр";
            просмотрToolStripMenuItem.Click += просмотрToolStripMenuItem_Click;
            // 
            // добавитьВНачалоToolStripMenuItem
            // 
            добавитьВНачалоToolStripMenuItem.Name = "добавитьВНачалоToolStripMenuItem";
            добавитьВНачалоToolStripMenuItem.Size = new Size(190, 22);
            добавитьВНачалоToolStripMenuItem.Text = "Добавить в начало";
            добавитьВНачалоToolStripMenuItem.Click += добавитьВНачалоToolStripMenuItem_Click;
            // 
            // добавитьВКонецToolStripMenuItem
            // 
            добавитьВКонецToolStripMenuItem.Name = "добавитьВКонецToolStripMenuItem";
            добавитьВКонецToolStripMenuItem.Size = new Size(190, 22);
            добавитьВКонецToolStripMenuItem.Text = "Добавить в конец";
            добавитьВКонецToolStripMenuItem.Click += добавитьВКонецToolStripMenuItem_Click;
            // 
            // добавитьПоНомеруToolStripMenuItem
            // 
            добавитьПоНомеруToolStripMenuItem.Name = "добавитьПоНомеруToolStripMenuItem";
            добавитьПоНомеруToolStripMenuItem.Size = new Size(190, 22);
            добавитьПоНомеруToolStripMenuItem.Text = "Добавить по номеру";
            добавитьПоНомеруToolStripMenuItem.Click += добавитьПоНомеруToolStripMenuItem_Click;
            // 
            // удалитьПоНомеруToolStripMenuItem
            // 
            удалитьПоНомеруToolStripMenuItem.Name = "удалитьПоНомеруToolStripMenuItem";
            удалитьПоНомеруToolStripMenuItem.Size = new Size(190, 22);
            удалитьПоНомеруToolStripMenuItem.Text = "Удалить по номеру";
            удалитьПоНомеруToolStripMenuItem.Click += удалитьПоНомеруToolStripMenuItem_Click_1;
            // 
            // удалитьПоКлючуToolStripMenuItem
            // 
            удалитьПоКлючуToolStripMenuItem.Name = "удалитьПоКлючуToolStripMenuItem";
            удалитьПоКлючуToolStripMenuItem.Size = new Size(190, 22);
            удалитьПоКлючуToolStripMenuItem.Text = "Удалить по ключу";
            удалитьПоКлючуToolStripMenuItem.Click += удалитьПоКлючуToolStripMenuItem_Click;
            // 
            // изменитьПоНомеруToolStripMenuItem
            // 
            изменитьПоНомеруToolStripMenuItem.Name = "изменитьПоНомеруToolStripMenuItem";
            изменитьПоНомеруToolStripMenuItem.Size = new Size(190, 22);
            изменитьПоНомеруToolStripMenuItem.Text = "Изменить по номеру";
            изменитьПоНомеруToolStripMenuItem.Click += изменитьПоНомеруToolStripMenuItem_Click;
            // 
            // изменитьПоКлючуToolStripMenuItem
            // 
            изменитьПоКлючуToolStripMenuItem.Name = "изменитьПоКлючуToolStripMenuItem";
            изменитьПоКлючуToolStripMenuItem.Size = new Size(190, 22);
            изменитьПоКлючуToolStripMenuItem.Text = "Изменить по ключу";
            изменитьПоКлючуToolStripMenuItem.Click += изменитьПоКлючуToolStripMenuItem_Click;
            // 
            // заданиеToolStripMenuItem
            // 
            заданиеToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { дниВышеСреднейToolStripMenuItem, отрезокСОтрицательнойТемпературойToolStripMenuItem });
            заданиеToolStripMenuItem.Name = "заданиеToolStripMenuItem";
            заданиеToolStripMenuItem.Size = new Size(64, 20);
            заданиеToolStripMenuItem.Text = "Задание";
            // 
            // дниВышеСреднейToolStripMenuItem
            // 
            дниВышеСреднейToolStripMenuItem.Name = "дниВышеСреднейToolStripMenuItem";
            дниВышеСреднейToolStripMenuItem.Size = new Size(296, 22);
            дниВышеСреднейToolStripMenuItem.Text = "Дни выше средней";
            дниВышеСреднейToolStripMenuItem.Click += дниВышеСреднейToolStripMenuItem_Click;
            // 
            // отрезокСОтрицательнойТемпературойToolStripMenuItem
            // 
            отрезокСОтрицательнойТемпературойToolStripMenuItem.Name = "отрезокСОтрицательнойТемпературойToolStripMenuItem";
            отрезокСОтрицательнойТемпературойToolStripMenuItem.Size = new Size(296, 22);
            отрезокСОтрицательнойТемпературойToolStripMenuItem.Text = "Отрезок с отрицательной температурой";
            отрезокСОтрицательнойТемпературойToolStripMenuItem.Click += отрезокСОтрицательнойТемпературойToolStripMenuItem_Click;
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оПрограммеToolStripMenuItem });
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(65, 20);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(149, 22);
            оПрограммеToolStripMenuItem.Text = "О программе";
            оПрограммеToolStripMenuItem.Click += оПрограммеToolStripMenuItem_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 27);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(800, 328);
            dataGridView1.TabIndex = 1;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem создатьToolStripMenuItem;
        private ToolStripMenuItem открытьToolStripMenuItem;
        private ToolStripMenuItem сохранитьToolStripMenuItem;
        private ToolStripMenuItem сохранитьКакToolStripMenuItem;
        private ToolStripMenuItem записиToolStripMenuItem;
        private ToolStripMenuItem просмотрToolStripMenuItem;
        private ToolStripMenuItem добавитьВНачалоToolStripMenuItem;
        private ToolStripMenuItem добавитьВКонецToolStripMenuItem;
        private ToolStripMenuItem добавитьПоНомеруToolStripMenuItem;
        private ToolStripMenuItem удалитьПоНомеруToolStripMenuItem;
        private ToolStripMenuItem удалитьПоКлючуToolStripMenuItem;
        private ToolStripMenuItem изменитьПоНомеруToolStripMenuItem;
        private ToolStripMenuItem изменитьПоКлючуToolStripMenuItem;
        private ToolStripMenuItem заданиеToolStripMenuItem;
        private ToolStripMenuItem дниВышеСреднейToolStripMenuItem;
        private ToolStripMenuItem отрезокСОтрицательнойТемпературойToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private DataGridView dataGridView1;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}
