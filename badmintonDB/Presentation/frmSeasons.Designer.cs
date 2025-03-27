namespace badmintonDB.Presentation
{
    partial class frmSeasons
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
            lstSeasons = new ListBox();
            generateSeason = new Button();
            upDownYear = new NumericUpDown();
            upDownYear.Minimum = 0;
            upDownYear.Maximum = 9999;
            label1 = new Label();
            upDownNumTournaments = new NumericUpDown();
            label2 = new Label();
            listAllTournaments = new ListBox();
            lstSeasonTournaments = new ListBox();
            button4 = new Button();
            button5 = new Button();
            button7 = new Button();
            button8 = new Button();
            label3 = new Label();
            checkBoxRandom = new CheckBox();
            btnClearInfo = new Button();
            label4 = new Label();
            checkBoxChooseRandom = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)upDownYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownNumTournaments).BeginInit();
            SuspendLayout();
            // 
            // lstSeasons
            // 
            lstSeasons.FormattingEnabled = true;
            lstSeasons.ItemHeight = 25;
            lstSeasons.Location = new Point(28, 88);
            lstSeasons.Margin = new Padding(2);
            lstSeasons.Name = "lstSeasons";
            lstSeasons.Size = new Size(389, 754);
            lstSeasons.TabIndex = 0;
            lstSeasons.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // generateSeason
            // 
            generateSeason.Location = new Point(992, 42);
            generateSeason.Margin = new Padding(2);
            generateSeason.Name = "generateSeason";
            generateSeason.Size = new Size(191, 45);
            generateSeason.TabIndex = 1;
            generateSeason.Text = "Generate Seasons";
            generateSeason.UseVisualStyleBackColor = true;
            generateSeason.Click += button1_Click;
            // 
            // upDownYear
            // 
            upDownYear.Location = new Point(514, 85);
            upDownYear.Margin = new Padding(2);
            upDownYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            upDownYear.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            upDownYear.Name = "upDownYear";
            upDownYear.Size = new Size(138, 31);
            upDownYear.TabIndex = 4;
            upDownYear.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            upDownYear.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(445, 85);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(44, 25);
            label1.TabIndex = 5;
            label1.Text = "Year";
            // 
            // upDownNumTournaments
            // 
            upDownNumTournaments.Location = new Point(901, 82);
            upDownNumTournaments.Margin = new Padding(2);
            upDownNumTournaments.Name = "upDownNumTournaments";
            upDownNumTournaments.Size = new Size(69, 31);
            upDownNumTournaments.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(684, 88);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(206, 25);
            label2.TabIndex = 7;
            label2.Text = "Number of Tournaments";
            // 
            // listAllTournaments
            // 
            listAllTournaments.FormattingEnabled = true;
            listAllTournaments.ItemHeight = 25;
            listAllTournaments.Location = new Point(445, 534);
            listAllTournaments.Margin = new Padding(2);
            listAllTournaments.Name = "listAllTournaments";
            listAllTournaments.Size = new Size(255, 254);
            listAllTournaments.TabIndex = 8;
            listAllTournaments.SelectedIndexChanged += listBox1_SelectedIndexChanged_1;
            // 
            // lstSeasonTournaments
            // 
            lstSeasonTournaments.FormattingEnabled = true;
            lstSeasonTournaments.ItemHeight = 25;
            lstSeasonTournaments.Location = new Point(445, 199);
            lstSeasonTournaments.Margin = new Padding(2);
            lstSeasonTournaments.Name = "lstSeasonTournaments";
            lstSeasonTournaments.Size = new Size(255, 254);
            lstSeasonTournaments.TabIndex = 9;
            lstSeasonTournaments.SelectedIndexChanged += listBox2_SelectedIndexChanged;
            // 
            // button4
            // 
            button4.Location = new Point(445, 470);
            button4.Margin = new Padding(2);
            button4.Name = "button4";
            button4.Size = new Size(75, 44);
            button4.TabIndex = 11;
            button4.Text = "Add";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(535, 471);
            button5.Margin = new Padding(2);
            button5.Name = "button5";
            button5.Size = new Size(88, 44);
            button5.TabIndex = 12;
            button5.Text = "Clear";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button7
            // 
            button7.Location = new Point(1207, 85);
            button7.Margin = new Padding(2);
            button7.Name = "button7";
            button7.Size = new Size(215, 52);
            button7.TabIndex = 14;
            button7.Text = "show season ranking";
            button7.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            button8.Location = new Point(114, 850);
            button8.Margin = new Padding(2);
            button8.Name = "button8";
            button8.Size = new Size(191, 32);
            button8.TabIndex = 15;
            button8.Text = "Remove Season";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(145, 48);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(130, 25);
            label3.TabIndex = 16;
            label3.Text = "List of Seasons";
            label3.Click += label3_Click;
            // 
            // checkBoxRandom
            // 
            checkBoxRandom.AutoSize = true;
            checkBoxRandom.Location = new Point(768, 138);
            checkBoxRandom.Margin = new Padding(4);
            checkBoxRandom.Name = "checkBoxRandom";
            checkBoxRandom.Size = new Size(194, 29);
            checkBoxRandom.TabIndex = 17;
            checkBoxRandom.Text = "Generate Randomly";
            checkBoxRandom.UseVisualStyleBackColor = true;
            checkBoxRandom.CheckedChanged += checkBoxRandom_CheckedChanged;
            // 
            // btnClearInfo
            // 
            btnClearInfo.Location = new Point(1008, 115);
            btnClearInfo.Margin = new Padding(4);
            btnClearInfo.Name = "btnClearInfo";
            btnClearInfo.Size = new Size(160, 36);
            btnClearInfo.TabIndex = 18;
            btnClearInfo.Text = "Clear Info";
            btnClearInfo.UseVisualStyleBackColor = true;
            btnClearInfo.Click += button1_Click_1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(514, 159);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(114, 25);
            label4.TabIndex = 19;
            label4.Text = "Tournaments";
            label4.Click += label4_Click;
            // 
            // checkBoxChooseRandom
            // 
            checkBoxChooseRandom.AutoSize = true;
            checkBoxChooseRandom.Location = new Point(642, 479);
            checkBoxChooseRandom.Margin = new Padding(4);
            checkBoxChooseRandom.Name = "checkBoxChooseRandom";
            checkBoxChooseRandom.Size = new Size(184, 29);
            checkBoxChooseRandom.TabIndex = 20;
            checkBoxChooseRandom.Text = "Choose Randomly";
            checkBoxChooseRandom.UseVisualStyleBackColor = true;
            checkBoxChooseRandom.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // frmSeasons
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1661, 896);
            Controls.Add(checkBoxChooseRandom);
            Controls.Add(label4);
            Controls.Add(btnClearInfo);
            Controls.Add(checkBoxRandom);
            Controls.Add(label3);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(lstSeasonTournaments);
            Controls.Add(listAllTournaments);
            Controls.Add(label2);
            Controls.Add(upDownNumTournaments);
            Controls.Add(label1);
            Controls.Add(upDownYear);
            Controls.Add(generateSeason);
            Controls.Add(lstSeasons);
            Margin = new Padding(2);
            Name = "frmSeasons";
            Text = "8";
            Load += frmSeasons_Load;
            ((System.ComponentModel.ISupportInitialize)upDownYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownNumTournaments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstSeasons;
        private Button generateSeason;
        private NumericUpDown upDownYear;
        private Label label1;
        private NumericUpDown upDownNumTournaments;
        private Label label2;
        private ListBox listAllTournaments;
        private ListBox lstSeasonTournaments;
        private Button button4;
        private Button button5;
        private Button button7;
        private Button button8;
        private Label label3;
        private CheckBox checkBoxRandom;
        private Button btnClearInfo;
        private Label label4;
        private CheckBox checkBoxChooseRandom;
    }
}