namespace badmintonDB.Presentation
{
    partial class frmSeason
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
            Seasons = new ListBox();
            button1 = new Button();
            button2 = new Button();
            numericUpDown1 = new NumericUpDown();
            label1 = new Label();
            numericUpDown2 = new NumericUpDown();
            label2 = new Label();
            listBox1 = new ListBox();
            listBox2 = new ListBox();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            SuspendLayout();
            // 
            // Seasons
            // 
            Seasons.FormattingEnabled = true;
            Seasons.ItemHeight = 25;
            Seasons.Location = new Point(23, 21);
            Seasons.Name = "Seasons";
            Seasons.Size = new Size(208, 404);
            Seasons.TabIndex = 0;
            Seasons.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.Location = new Point(712, 11);
            button1.Name = "button1";
            button1.Size = new Size(146, 34);
            button1.TabIndex = 1;
            button1.Text = "Generate";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(543, 124);
            button2.Name = "button2";
            button2.Size = new Size(149, 36);
            button2.TabIndex = 2;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = true;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(304, 48);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(138, 31);
            numericUpDown1.TabIndex = 4;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(324, 20);
            label1.Name = "label1";
            label1.Size = new Size(44, 25);
            label1.TabIndex = 5;
            label1.Text = "Year";
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(295, 129);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(159, 31);
            numericUpDown2.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(285, 101);
            label2.Name = "label2";
            label2.Size = new Size(157, 25);
            label2.TabIndex = 7;
            label2.Text = "Num tournaments";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 25;
            listBox1.Location = new Point(283, 284);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(176, 104);
            listBox1.TabIndex = 8;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.ItemHeight = 25;
            listBox2.Location = new Point(285, 206);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(142, 29);
            listBox2.TabIndex = 9;
            // 
            // button3
            // 
            button3.Location = new Point(495, 199);
            button3.Name = "button3";
            button3.Size = new Size(31, 43);
            button3.TabIndex = 10;
            button3.Text = "Ramdon generation";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(277, 247);
            button4.Name = "button4";
            button4.Size = new Size(75, 25);
            button4.TabIndex = 11;
            button4.Text = "Add";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(376, 249);
            button5.Name = "button5";
            button5.Size = new Size(88, 28);
            button5.TabIndex = 12;
            button5.Text = "Clear";
            button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(483, 84);
            button6.Name = "button6";
            button6.Size = new Size(43, 32);
            button6.TabIndex = 13;
            button6.Text = "Ramdon";
            button6.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Location = new Point(752, 84);
            button7.Name = "button7";
            button7.Size = new Size(215, 32);
            button7.TabIndex = 14;
            button7.Text = "show season ranking";
            button7.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            button8.Location = new Point(37, 440);
            button8.Name = "button8";
            button8.Size = new Size(191, 33);
            button8.TabIndex = 15;
            button8.Text = "Remove Season";
            button8.UseVisualStyleBackColor = true;
            // 
            // frmSeason
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1348, 734);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(listBox2);
            Controls.Add(listBox1);
            Controls.Add(label2);
            Controls.Add(numericUpDown2);
            Controls.Add(label1);
            Controls.Add(numericUpDown1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(Seasons);
            Name = "frmSeason";
            Text = "frmSeason";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox Seasons;
        private Button button1;
        private Button button2;
        private NumericUpDown numericUpDown1;
        private Label label1;
        private NumericUpDown numericUpDown2;
        private Label label2;
        private ListBox listBox1;
        private ListBox listBox2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
    }
}