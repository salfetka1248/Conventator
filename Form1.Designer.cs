namespace Conventator
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.valueTextBox = new System.Windows.Forms.TextBox();
            this.convertButton = new System.Windows.Forms.Button();
            this.value1ComboBox = new System.Windows.Forms.ComboBox();
            this.value2ComboBox = new System.Windows.Forms.ComboBox();
            this.resultLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // valueTextBox
            // 
            this.valueTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.valueTextBox.Location = new System.Drawing.Point(49, 41);
            this.valueTextBox.Multiline = true;
            this.valueTextBox.Name = "valueTextBox";
            this.valueTextBox.Size = new System.Drawing.Size(241, 41);
            this.valueTextBox.TabIndex = 0;
            this.valueTextBox.Text = "1";
            this.valueTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // convertButton
            // 
            this.convertButton.Location = new System.Drawing.Point(82, 185);
            this.convertButton.Name = "convertButton";
            this.convertButton.Size = new System.Drawing.Size(182, 43);
            this.convertButton.TabIndex = 1;
            this.convertButton.Text = "Конвертировать";
            this.convertButton.UseVisualStyleBackColor = true;
            this.convertButton.Click += new System.EventHandler(this.convertButton_Click);
            // 
            // value1ComboBox
            // 
            this.value1ComboBox.FormattingEnabled = true;
            this.value1ComboBox.Items.AddRange(new object[] {
            "Метры",
            "Сантиметры",
            "Миллиметры",
            "Километры",
            "Мили",
            "Ярды",
            "Футы",
            "Дюймы"});
            this.value1ComboBox.Location = new System.Drawing.Point(49, 121);
            this.value1ComboBox.Name = "value1ComboBox";
            this.value1ComboBox.Size = new System.Drawing.Size(121, 24);
            this.value1ComboBox.TabIndex = 2;
            // 
            // value2ComboBox
            // 
            this.value2ComboBox.FormattingEnabled = true;
            this.value2ComboBox.Items.AddRange(new object[] {
            "Метры",
            "Сантиметры",
            "Миллиметры",
            "Километры",
            "Мили",
            "Ярды",
            "Футы",
            "Дюймы"});
            this.value2ComboBox.Location = new System.Drawing.Point(176, 121);
            this.value2ComboBox.Name = "value2ComboBox";
            this.value2ComboBox.Size = new System.Drawing.Size(121, 24);
            this.value2ComboBox.TabIndex = 3;
            // 
            // resultLabel
            // 
            this.resultLabel.AutoSize = true;
            this.resultLabel.Location = new System.Drawing.Point(46, 85);
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.Size = new System.Drawing.Size(0, 16);
            this.resultLabel.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(322, 450);
            this.Controls.Add(this.resultLabel);
            this.Controls.Add(this.value2ComboBox);
            this.Controls.Add(this.value1ComboBox);
            this.Controls.Add(this.convertButton);
            this.Controls.Add(this.valueTextBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Конвентатор";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox valueTextBox;
        private System.Windows.Forms.Button convertButton;
        private System.Windows.Forms.ComboBox value1ComboBox;
        private System.Windows.Forms.ComboBox value2ComboBox;
        private System.Windows.Forms.Label resultLabel;
    }
}

