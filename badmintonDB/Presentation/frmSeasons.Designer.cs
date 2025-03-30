using System.Windows.Forms;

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
            btnGenerateSeason = new Button();
            upDownYear = new NumericUpDown();
            lblYear = new Label();
            upDownNumTournaments = new NumericUpDown();
            lblNumTournaments = new Label();
            listAllTournaments = new ListBox();
            lstSeasonTournaments = new ListBox();
            btnAddTournament = new Button();
            btnClearTournament = new Button();
            btnShowRanking = new Button();
            btnRemoveSeason = new Button();
            lblListSeasons = new Label();
            checkBoxRandom = new CheckBox();
            btnClearInfo = new Button();
            lblTournaments = new Label();
            checkBoxChooseRandom = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)upDownYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownNumTournaments).BeginInit();
            SuspendLayout();
            // 
            // lstSeasons
            // 
            lstSeasons.FormattingEnabled = true;
            lstSeasons.Location = new Point(22, 70);
            lstSeasons.Margin = new Padding(2);
            lstSeasons.Name = "lstSeasons";
            lstSeasons.Size = new Size(312, 604);
            lstSeasons.TabIndex = 0;
            lstSeasons.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // btnGenerateSeason
            // 
            btnGenerateSeason.Cursor = Cursors.Hand;
            btnGenerateSeason.Location = new Point(795, 32);
            btnGenerateSeason.Margin = new Padding(2);
            btnGenerateSeason.Name = "btnGenerateSeason";
            btnGenerateSeason.Size = new Size(153, 39);
            btnGenerateSeason.TabIndex = 1;
            btnGenerateSeason.Text = "Generate Seasons";
            btnGenerateSeason.UseVisualStyleBackColor = true;
            btnGenerateSeason.Click += button1_Click;
            // 
            // upDownYear
            // 
            upDownYear.Cursor = Cursors.Hand;
            upDownYear.Controls[1].Enabled = false;
            upDownYear.Location = new Point(411, 68);
            upDownYear.Margin = new Padding(2);
            upDownYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            upDownYear.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            upDownYear.Name = "upDownYear";
            upDownYear.Size = new Size(110, 27);
            upDownYear.TabIndex = 4;
            upDownYear.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            upDownYear.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(356, 68);
            lblYear.Margin = new Padding(2, 0, 2, 0);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(37, 20);
            lblYear.TabIndex = 5;
            lblYear.Text = "Year";
            // 
            // upDownNumTournaments
            // 
            upDownNumTournaments.Cursor = Cursors.Hand;
            upDownNumTournaments.Controls[1].Enabled = false;
            upDownNumTournaments.Location = new Point(721, 66);
            upDownNumTournaments.Margin = new Padding(2);
            upDownNumTournaments.Name = "upDownNumTournaments";
            upDownNumTournaments.Size = new Size(55, 27);
            upDownNumTournaments.TabIndex = 6;
            upDownNumTournaments.ValueChanged += upDownNumTournaments_ValueChanged;
            // 
            // lblNumTournaments
            // 
            lblNumTournaments.AutoSize = true;
            lblNumTournaments.Location = new Point(547, 70);
            lblNumTournaments.Margin = new Padding(2, 0, 2, 0);
            lblNumTournaments.Name = "lblNumTournaments";
            lblNumTournaments.Size = new Size(170, 20);
            lblNumTournaments.TabIndex = 7;
            lblNumTournaments.Text = "Number of Tournaments";
            // 
            // listAllTournaments
            // 
            listAllTournaments.FormattingEnabled = true;
            listAllTournaments.Location = new Point(353, 471);
            listAllTournaments.Margin = new Padding(2);
            listAllTournaments.Name = "listAllTournaments";
            listAllTournaments.Size = new Size(205, 204);
            listAllTournaments.TabIndex = 8;
            listAllTournaments.SelectedIndexChanged += listBox1_SelectedIndexChanged_1;
            // 
            // lstSeasonTournaments
            // 
            lstSeasonTournaments.FormattingEnabled = true;
            lstSeasonTournaments.Location = new Point(353, 203);
            lstSeasonTournaments.Margin = new Padding(2);
            lstSeasonTournaments.Name = "lstSeasonTournaments";
            lstSeasonTournaments.Size = new Size(205, 204);
            lstSeasonTournaments.TabIndex = 9;
            lstSeasonTournaments.SelectedIndexChanged += listBox2_SelectedIndexChanged;
            // 
            // btnAddTournament
            // 
            btnAddTournament.Cursor = Cursors.Hand;
            btnAddTournament.Location = new Point(353, 420);
            btnAddTournament.Margin = new Padding(2);
            btnAddTournament.Name = "btnAddTournament";
            btnAddTournament.Size = new Size(60, 35);
            btnAddTournament.TabIndex = 11;
            btnAddTournament.Text = "Add";
            btnAddTournament.UseVisualStyleBackColor = true;
            btnAddTournament.Click += button4_Click;
            // 
            // btnClearTournament
            // 
            btnClearTournament.Cursor = Cursors.Hand;
            btnClearTournament.Location = new Point(425, 421);
            btnClearTournament.Margin = new Padding(2);
            btnClearTournament.Name = "btnClearTournament";
            btnClearTournament.Size = new Size(70, 35);
            btnClearTournament.TabIndex = 12;
            btnClearTournament.Text = "Clear";
            btnClearTournament.UseVisualStyleBackColor = true;
            btnClearTournament.Click += button5_Click;
            // 
            // btnShowRanking
            // 
            btnShowRanking.Cursor = Cursors.Hand;
            btnShowRanking.Location = new Point(964, 59);
            btnShowRanking.Margin = new Padding(2);
            btnShowRanking.Name = "btnShowRanking";
            btnShowRanking.Size = new Size(172, 42);
            btnShowRanking.TabIndex = 14;
            btnShowRanking.Text = "Show season ranking";
            btnShowRanking.UseVisualStyleBackColor = true;
            btnShowRanking.Click += button7_Click;
            // 
            // btnRemoveSeason
            // 
            btnRemoveSeason.Cursor = Cursors.Hand;
            btnRemoveSeason.Location = new Point(91, 680);
            btnRemoveSeason.Margin = new Padding(2);
            btnRemoveSeason.Name = "btnRemoveSeason";
            btnRemoveSeason.Size = new Size(153, 34);
            btnRemoveSeason.TabIndex = 15;
            btnRemoveSeason.Text = "Remove Season";
            btnRemoveSeason.UseVisualStyleBackColor = true;
            btnRemoveSeason.Click += button8_Click;
            // 
            // lblListSeasons
            // 
            lblListSeasons.AutoSize = true;
            lblListSeasons.Font = new Font("Tahoma", 14F);
            lblListSeasons.Location = new Point(91, 34);
            lblListSeasons.Name = "lblListSeasons";
            lblListSeasons.Size = new Size(173, 29);
            lblListSeasons.TabIndex = 16;
            lblListSeasons.Text = "List of Seasons";
            lblListSeasons.Click += label3_Click;
            // 
            // checkBoxRandom
            // 
            checkBoxRandom.AutoSize = true;
            checkBoxRandom.Location = new Point(485, 110);
            checkBoxRandom.Name = "checkBoxRandom";
            checkBoxRandom.Size = new Size(162, 24);
            checkBoxRandom.TabIndex = 17;
            checkBoxRandom.Text = "Generate Randomly";
            checkBoxRandom.UseVisualStyleBackColor = true;
            checkBoxRandom.CheckedChanged += checkBoxRandom_CheckedChanged;
            // 
            // btnClearInfo
            // 
            btnClearInfo.Cursor = Cursors.Hand;
            btnClearInfo.Location = new Point(795, 88);
            btnClearInfo.Name = "btnClearInfo";
            btnClearInfo.Size = new Size(153, 36);
            btnClearInfo.TabIndex = 18;
            btnClearInfo.Text = "Clear Info";
            btnClearInfo.UseVisualStyleBackColor = true;
            btnClearInfo.Click += button1_Click_1;
            // 
            // lblTournaments
            // 
            lblTournaments.AutoSize = true;
            lblTournaments.Font = new Font("Tahoma", 12F);
            lblTournaments.Location = new Point(356, 166);
            lblTournaments.Name = "lblTournaments";
            lblTournaments.Size = new Size(206, 24);
            lblTournaments.TabIndex = 19;
            lblTournaments.Text = "Season's tournaments";
            lblTournaments.Click += label4_Click;
            // 
            // checkBoxChooseRandom
            // 
            checkBoxChooseRandom.AutoSize = true;
            checkBoxChooseRandom.Location = new Point(511, 427);
            checkBoxChooseRandom.Name = "checkBoxChooseRandom";
            checkBoxChooseRandom.Size = new Size(151, 24);
            checkBoxChooseRandom.TabIndex = 20;
            checkBoxChooseRandom.Text = "Choose Randomly";
            checkBoxChooseRandom.UseVisualStyleBackColor = true;
            checkBoxChooseRandom.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // frmSeasons
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1329, 717);
            Controls.Add(checkBoxChooseRandom);
            Controls.Add(lblTournaments);
            Controls.Add(btnClearInfo);
            Controls.Add(checkBoxRandom);
            Controls.Add(lblListSeasons);
            Controls.Add(btnRemoveSeason);
            Controls.Add(btnShowRanking);
            Controls.Add(btnClearTournament);
            Controls.Add(btnAddTournament);
            Controls.Add(lstSeasonTournaments);
            Controls.Add(listAllTournaments);
            Controls.Add(lblNumTournaments);
            Controls.Add(upDownNumTournaments);
            Controls.Add(lblYear);
            Controls.Add(upDownYear);
            Controls.Add(btnGenerateSeason);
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
        private Button btnGenerateSeason;
        private NumericUpDown upDownYear;
        private Label lblYear;
        private NumericUpDown upDownNumTournaments;
        private Label lblNumTournaments;
        private ListBox listAllTournaments;
        private ListBox lstSeasonTournaments;
        private Button btnAddTournament;
        private Button btnClearTournament;
        private Button btnShowRanking;
        private Button btnRemoveSeason;
        private Label lblListSeasons;
        private CheckBox checkBoxRandom;
        private Button btnClearInfo;
        private Label lblTournaments;
        private CheckBox checkBoxChooseRandom;
    }
}