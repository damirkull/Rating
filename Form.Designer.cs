namespace Rating
{
    partial class Form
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
            this.listBoxSchedule = new System.Windows.Forms.ListBox();
            this.comboBoxQueryDay = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // listBoxSchedule
            // 
            this.listBoxSchedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBoxSchedule.FormattingEnabled = true;
            this.listBoxSchedule.ItemHeight = 18;
            this.listBoxSchedule.Location = new System.Drawing.Point(12, 118);
            this.listBoxSchedule.Name = "listBoxSchedule";
            this.listBoxSchedule.Size = new System.Drawing.Size(641, 418);
            this.listBoxSchedule.TabIndex = 0;
            // 
            // comboBoxQueryDay
            // 
            this.comboBoxQueryDay.FormattingEnabled = true;
            this.comboBoxQueryDay.Location = new System.Drawing.Point(12, 552);
            this.comboBoxQueryDay.Name = "comboBoxQueryDay";
            this.comboBoxQueryDay.Size = new System.Drawing.Size(279, 21);
            this.comboBoxQueryDay.TabIndex = 3;
            // 
            // Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(665, 688);
            this.Controls.Add(this.comboBoxQueryDay);
            this.Controls.Add(this.listBoxSchedule);
            this.Name = "Form";
            this.Text = "Form";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxSchedule;
        private System.Windows.Forms.ComboBox comboBoxQueryDay;
    }
}

