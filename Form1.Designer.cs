namespace MagicDates
{
    partial class Form_magicDates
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
            dateTimePicker1 = new DateTimePicker();
            lbl_chooseDate = new Label();
            lbl_day = new Label();
            lbl_month = new Label();
            lbl_sum = new Label();
            lbl_year = new Label();
            lbl_magic = new Label();
            SuspendLayout();
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(12, 57);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 0;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // lbl_chooseDate
            // 
            lbl_chooseDate.AutoSize = true;
            lbl_chooseDate.Location = new Point(12, 28);
            lbl_chooseDate.Name = "lbl_chooseDate";
            lbl_chooseDate.Size = new Size(83, 15);
            lbl_chooseDate.TabIndex = 1;
            lbl_chooseDate.Text = "Choose a Date";
            // 
            // lbl_day
            // 
            lbl_day.AutoSize = true;
            lbl_day.Location = new Point(261, 28);
            lbl_day.Name = "lbl_day";
            lbl_day.Size = new Size(30, 15);
            lbl_day.TabIndex = 2;
            lbl_day.Text = "Day:";
            // 
            // lbl_month
            // 
            lbl_month.AutoSize = true;
            lbl_month.Location = new Point(356, 28);
            lbl_month.Name = "lbl_month";
            lbl_month.Size = new Size(46, 15);
            lbl_month.TabIndex = 3;
            lbl_month.Text = "Month:";
            // 
            // lbl_sum
            // 
            lbl_sum.AutoSize = true;
            lbl_sum.Location = new Point(472, 28);
            lbl_sum.Name = "lbl_sum";
            lbl_sum.Size = new Size(34, 15);
            lbl_sum.TabIndex = 4;
            lbl_sum.Text = "Sum:";
            // 
            // lbl_year
            // 
            lbl_year.AutoSize = true;
            lbl_year.Location = new Point(472, 75);
            lbl_year.Name = "lbl_year";
            lbl_year.Size = new Size(32, 15);
            lbl_year.TabIndex = 5;
            lbl_year.Text = "Year:";
            // 
            // lbl_magic
            // 
            lbl_magic.AutoSize = true;
            lbl_magic.Location = new Point(261, 114);
            lbl_magic.Name = "lbl_magic";
            lbl_magic.Size = new Size(170, 15);
            lbl_magic.TabIndex = 6;
            lbl_magic.Text = "Nothing special about the date";
            // 
            // Form_magicDates
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(637, 188);
            Controls.Add(lbl_magic);
            Controls.Add(lbl_year);
            Controls.Add(lbl_sum);
            Controls.Add(lbl_month);
            Controls.Add(lbl_day);
            Controls.Add(lbl_chooseDate);
            Controls.Add(dateTimePicker1);
            Name = "Form_magicDates";
            Text = "Magic Dates";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePicker1;
        private Label lbl_chooseDate;
        private Label lbl_day;
        private Label lbl_month;
        private Label lbl_sum;
        private Label lbl_year;
        private Label lbl_magic;
    }
}
