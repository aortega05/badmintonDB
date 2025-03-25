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
            lstSeasons = new ListBox();
            generateSeason = new Button();
            upDownYear = new NumericUpDown();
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
            lstSeasons.Location = new Point(22, 70);
            lstSeasons.Margin = new Padding(2, 2, 2, 2);
            lstSeasons.Name = "lstSeasons";
            lstSeasons.Size = new Size(312, 604);
            lstSeasons.TabIndex = 0;
            lstSeasons.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // generateSeason
            // 
            generateSeason.Location = new Point(794, 34);
            generateSeason.Margin = new Padding(2, 2, 2, 2);
            generateSeason.Name = "generateSeason";
            generateSeason.Size = new Size(153, 36);
            generateSeason.TabIndex = 1;
            generateSeason.Text = "Generate Seasons";
            generateSeason.UseVisualStyleBackColor = true;
            generateSeason.Click += button1_Click;
            // 
            // upDownYear
            // 
            upDownYear.Location = new Point(411, 68);
            upDownYear.Margin = new Padding(2, 2, 2, 2);
            upDownYear.Name = "upDownYear";
            upDownYear.Size = new Size(110, 27);
            upDownYear.TabIndex = 4;
            upDownYear.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(356, 68);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(37, 20);
            label1.TabIndex = 5;
            label1.Text = "Year";
            // 
            // upDownNumTournaments
            // 
            upDownNumTournaments.Location = new Point(721, 66);
            upDownNumTournaments.Margin = new Padding(2, 2, 2, 2);
            upDownNumTournaments.Name = "upDownNumTournaments";
            upDownNumTournaments.Size = new Size(55, 27);
            upDownNumTournaments.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(547, 70);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(170, 20);
            label2.TabIndex = 7;
            label2.Text = "Number of Tournaments";
            // 
            // listAllTournaments
            // 
            listAllTournaments.FormattingEnabled = true;
            listAllTournaments.Location = new Point(356, 427);
            listAllTournaments.Margin = new Padding(2, 2, 2, 2);
            listAllTournaments.Name = "listAllTournaments";
            listAllTournaments.Size = new Size(205, 204);
            listAllTournaments.TabIndex = 8;
            listAllTournaments.SelectedIndexChanged += listBox1_SelectedIndexChanged_1;
            // 
            // lstSeasonTournaments
            // 
            lstSeasonTournaments.FormattingEnabled = true;
            lstSeasonTournaments.Location = new Point(356, 159);
            lstSeasonTournaments.Margin = new Padding(2, 2, 2, 2);
            lstSeasonTournaments.Name = "lstSeasonTournaments";
            lstSeasonTournaments.Size = new Size(205, 204);
            lstSeasonTournaments.TabIndex = 9;
            lstSeasonTournaments.SelectedIndexChanged += listBox2_SelectedIndexChanged;
            // 
            // button4
            // 
            button4.Location = new Point(356, 376);
            button4.Margin = new Padding(2, 2, 2, 2);
            button4.Name = "button4";
            button4.Size = new Size(60, 35);
            button4.TabIndex = 11;
            button4.Text = "Add";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(428, 377);
            button5.Margin = new Padding(2, 2, 2, 2);
            button5.Name = "button5";
            button5.Size = new Size(70, 35);
            button5.TabIndex = 12;
            button5.Text = "Clear";
            button5.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Location = new Point(968, 92);
            button7.Margin = new Padding(2, 2, 2, 2);
            button7.Name = "button7";
            button7.Size = new Size(172, 42);
            button7.TabIndex = 14;
            button7.Text = "show season ranking";
            button7.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            button8.Location = new Point(91, 680);
            button8.Margin = new Padding(2, 2, 2, 2);
            button8.Name = "button8";
            button8.Size = new Size(153, 26);
            button8.TabIndex = 15;
            button8.Text = "Remove Season";
            button8.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(116, 38);
            label3.Name = "label3";
            label3.Size = new Size(106, 20);
            label3.TabIndex = 16;
            label3.Text = "List of Seasons";
            label3.Click += label3_Click;
            // 
            // checkBoxRandom
            // 
            checkBoxRandom.AutoSize = true;
            checkBoxRandom.Location = new Point(614, 110);
            checkBoxRandom.Name = "checkBoxRandom";
            checkBoxRandom.Size = new Size(162, 24);
            checkBoxRandom.TabIndex = 17;
            checkBoxRandom.Text = "Generate Randomly";
            checkBoxRandom.UseVisualStyleBackColor = true;
            // 
            // btnClearInfo
            // 
            btnClearInfo.Location = new Point(806, 92);
            btnClearInfo.Name = "btnClearInfo";
            btnClearInfo.Size = new Size(128, 29);
            btnClearInfo.TabIndex = 18;
            btnClearInfo.Text = "Clear Info";
            btnClearInfo.UseVisualStyleBackColor = true;
            btnClearInfo.Click += button1_Click_1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(411, 127);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 19;
            label4.Text = "Tournaments";
            label4.Click += label4_Click;
            // 
            // checkBoxChooseRandom
            // 
            checkBoxChooseRandom.AutoSize = true;
            checkBoxChooseRandom.Location = new Point(514, 383);
            checkBoxChooseRandom.Name = "checkBoxChooseRandom";
            checkBoxChooseRandom.Size = new Size(151, 24);
            checkBoxChooseRandom.TabIndex = 20;
            checkBoxChooseRandom.Text = "Choose Randomly";
            checkBoxChooseRandom.UseVisualStyleBackColor = true;
            checkBoxChooseRandom.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // frmSeason
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1329, 717);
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
            Margin = new Padding(2, 2, 2, 2);
            Name = "frmSeason";
            Text = "8";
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