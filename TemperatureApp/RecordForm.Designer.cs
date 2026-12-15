namespace TemperatureApp
{
    partial class RecordForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            textBoxDay = new TextBox();
            textBoxTemp = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(76, 50);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 0;
            label1.Text = "День";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(76, 89);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 1;
            label2.Text = "Температура\r\n";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(76, 137);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(75, 23);
            buttonSave.TabIndex = 2;
            buttonSave.Text = "Сохранить\r\n";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(185, 137);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 3;
            buttonCancel.Text = "Отмена\r\n";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // textBoxDay
            // 
            textBoxDay.Location = new Point(160, 47);
            textBoxDay.Name = "textBoxDay";
            textBoxDay.Size = new Size(100, 23);
            textBoxDay.TabIndex = 4;
            textBoxDay.Text = "\r\n";
            // 
            // textBoxTemp
            // 
            textBoxTemp.Location = new Point(160, 86);
            textBoxTemp.Name = "textBoxTemp";
            textBoxTemp.Size = new Size(100, 23);
            textBoxTemp.TabIndex = 5;
            textBoxTemp.TextChanged += textBox2_TextChanged;
            // 
            // RecordForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(334, 211);
            Controls.Add(textBoxTemp);
            Controls.Add(textBoxDay);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "RecordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Запись";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button buttonSave;
        private Button buttonCancel;
        private TextBox textBoxDay;
        private TextBox textBoxTemp;
    }
}