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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            panel1 = new Panel();
            label5 = new Label();
            F = new ListBox();
            S = new ListBox();
            Q = new ListBox();
            ((System.ComponentModel.ISupportInitialize)upDownYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownNumTournaments).BeginInit();
            panel1.SuspendLayout();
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
            // btnGenerateSeason
            // 
            btnGenerateSeason.Cursor = Cursors.Hand;
            btnGenerateSeason.Location = new Point(994, 40);
            btnGenerateSeason.Margin = new Padding(2);
            btnGenerateSeason.Name = "btnGenerateSeason";
            btnGenerateSeason.Size = new Size(208, 64);
            btnGenerateSeason.TabIndex = 1;
            btnGenerateSeason.Text = "Generate Season";
            btnGenerateSeason.UseVisualStyleBackColor = true;
            btnGenerateSeason.Click += button1_Click;
            // 
            // upDownYear
            // 
            upDownYear.Cursor = Cursors.Hand;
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
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(445, 85);
            lblYear.Margin = new Padding(2, 0, 2, 0);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(44, 25);
            lblYear.TabIndex = 5;
            lblYear.Text = "Year";
            // 
            // upDownNumTournaments
            // 
            upDownNumTournaments.Cursor = Cursors.Hand;
            upDownNumTournaments.Location = new Point(901, 82);
            upDownNumTournaments.Margin = new Padding(2);
            upDownNumTournaments.Name = "upDownNumTournaments";
            upDownNumTournaments.Size = new Size(69, 31);
            upDownNumTournaments.TabIndex = 6;
            upDownNumTournaments.ValueChanged += upDownNumTournaments_ValueChanged;
            // 
            // lblNumTournaments
            // 
            lblNumTournaments.AutoSize = true;
            lblNumTournaments.Location = new Point(684, 88);
            lblNumTournaments.Margin = new Padding(2, 0, 2, 0);
            lblNumTournaments.Name = "lblNumTournaments";
            lblNumTournaments.Size = new Size(206, 25);
            lblNumTournaments.TabIndex = 7;
            lblNumTournaments.Text = "Number of Tournaments";
            // 
            // listAllTournaments
            // 
            listAllTournaments.FormattingEnabled = true;
            listAllTournaments.ItemHeight = 25;
            listAllTournaments.Location = new Point(441, 589);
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
            lstSeasonTournaments.Location = new Point(441, 254);
            lstSeasonTournaments.Margin = new Padding(2);
            lstSeasonTournaments.Name = "lstSeasonTournaments";
            lstSeasonTournaments.Size = new Size(255, 254);
            lstSeasonTournaments.TabIndex = 9;
            lstSeasonTournaments.SelectedIndexChanged += listBox2_SelectedIndexChanged;
            // 
            // btnAddTournament
            // 
            btnAddTournament.Cursor = Cursors.Hand;
            btnAddTournament.Location = new Point(441, 525);
            btnAddTournament.Margin = new Padding(2);
            btnAddTournament.Name = "btnAddTournament";
            btnAddTournament.Size = new Size(75, 44);
            btnAddTournament.TabIndex = 11;
            btnAddTournament.Text = "Add";
            btnAddTournament.UseVisualStyleBackColor = true;
            btnAddTournament.Click += button4_Click;
            // 
            // btnClearTournament
            // 
            btnClearTournament.Cursor = Cursors.Hand;
            btnClearTournament.Location = new Point(531, 526);
            btnClearTournament.Margin = new Padding(2);
            btnClearTournament.Name = "btnClearTournament";
            btnClearTournament.Size = new Size(88, 44);
            btnClearTournament.TabIndex = 12;
            btnClearTournament.Text = "Clear";
            btnClearTournament.UseVisualStyleBackColor = true;
            btnClearTournament.Click += button5_Click;
            // 
            // btnShowRanking
            // 
            btnShowRanking.Cursor = Cursors.Hand;
            btnShowRanking.Location = new Point(1219, 85);
            btnShowRanking.Margin = new Padding(2);
            btnShowRanking.Name = "btnShowRanking";
            btnShowRanking.Size = new Size(215, 39);
            btnShowRanking.TabIndex = 14;
            btnShowRanking.Text = "Show Season Ranking";
            btnShowRanking.UseVisualStyleBackColor = true;
            btnShowRanking.Click += button7_Click;
            // 
            // btnRemoveSeason
            // 
            btnRemoveSeason.Cursor = Cursors.Hand;
            btnRemoveSeason.Location = new Point(114, 850);
            btnRemoveSeason.Margin = new Padding(2);
            btnRemoveSeason.Name = "btnRemoveSeason";
            btnRemoveSeason.Size = new Size(191, 42);
            btnRemoveSeason.TabIndex = 15;
            btnRemoveSeason.Text = "Remove Season";
            btnRemoveSeason.UseVisualStyleBackColor = true;
            btnRemoveSeason.Click += button8_Click;
            // 
            // lblListSeasons
            // 
            lblListSeasons.AutoSize = true;
            lblListSeasons.Font = new Font("Tahoma", 14F);
            lblListSeasons.Location = new Point(114, 42);
            lblListSeasons.Margin = new Padding(4, 0, 4, 0);
            lblListSeasons.Name = "lblListSeasons";
            lblListSeasons.Size = new Size(202, 34);
            lblListSeasons.TabIndex = 16;
            lblListSeasons.Text = "List of Seasons";
            lblListSeasons.Click += label3_Click;
            // 
            // checkBoxRandom
            // 
            checkBoxRandom.AutoSize = true;
            checkBoxRandom.Location = new Point(625, 139);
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
            btnClearInfo.Cursor = Cursors.Hand;
            btnClearInfo.Location = new Point(1015, 110);
            btnClearInfo.Margin = new Padding(4);
            btnClearInfo.Name = "btnClearInfo";
            btnClearInfo.Size = new Size(170, 45);
            btnClearInfo.TabIndex = 18;
            btnClearInfo.Text = "Clear Info";
            btnClearInfo.UseVisualStyleBackColor = true;
            btnClearInfo.Click += button1_Click_1;
            // 
            // lblTournaments
            // 
            lblTournaments.AutoSize = true;
            lblTournaments.Font = new Font("Tahoma", 12F);
            lblTournaments.Location = new Point(445, 208);
            lblTournaments.Margin = new Padding(4, 0, 4, 0);
            lblTournaments.Name = "lblTournaments";
            lblTournaments.Size = new Size(247, 29);
            lblTournaments.TabIndex = 19;
            lblTournaments.Text = "Season's tournaments";
            lblTournaments.Click += label4_Click;
            // 
            // checkBoxChooseRandom
            // 
            checkBoxChooseRandom.AutoSize = true;
            checkBoxChooseRandom.Location = new Point(639, 534);
            checkBoxChooseRandom.Margin = new Padding(4);
            checkBoxChooseRandom.Name = "checkBoxChooseRandom";
            checkBoxChooseRandom.Size = new Size(184, 29);
            checkBoxChooseRandom.TabIndex = 20;
            checkBoxChooseRandom.Text = "Choose Randomly";
            checkBoxChooseRandom.UseVisualStyleBackColor = true;
            checkBoxChooseRandom.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 10F);
            label1.Location = new Point(3, 19);
            label1.Name = "label1";
            label1.Size = new Size(125, 24);
            label1.TabIndex = 21;
            label1.Text = "Quarterfinals";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 10F);
            label2.Location = new Point(3, 294);
            label2.Name = "label2";
            label2.Size = new Size(101, 24);
            label2.TabIndex = 22;
            label2.Text = "Semifinals";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 10F);
            label3.Location = new Point(12, 498);
            label3.Name = "label3";
            label3.Size = new Size(52, 24);
            label3.TabIndex = 23;
            label3.Text = "Final";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 10F);
            label4.Location = new Point(113, 637);
            label4.Name = "label4";
            label4.Size = new Size(106, 24);
            label4.TabIndex = 24;
            label4.Text = "Champion:";
            label4.Click += label4_Click_1;
            // 
            // panel1
            // 
            panel1.Controls.Add(label5);
            panel1.Controls.Add(F);
            panel1.Controls.Add(S);
            panel1.Controls.Add(Q);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(830, 189);
            panel1.Name = "panel1";
            panel1.Size = new Size(901, 693);
            panel1.TabIndex = 25;
            panel1.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(296, 637);
            label5.Name = "label5";
            label5.Size = new Size(59, 25);
            label5.TabIndex = 28;
            label5.Text = "label5";
            label5.Click += label5_Click;
            // 
            // F
            // 
            F.BackColor = SystemColors.MenuBar;
            F.BorderStyle = BorderStyle.None;
            F.FormattingEnabled = true;
            F.ItemHeight = 25;
            F.Location = new Point(12, 535);
            F.Name = "F";
            F.Size = new Size(873, 25);
            F.TabIndex = 27;
            // 
            // S
            // 
            S.BackColor = SystemColors.MenuBar;
            S.BorderStyle = BorderStyle.None;
            S.FormattingEnabled = true;
            S.ItemHeight = 25;
            S.Location = new Point(3, 336);
            S.Name = "S";
            S.Size = new Size(882, 75);
            S.TabIndex = 26;
            S.SelectedIndexChanged += S_SelectedIndexChanged;
            // 
            // Q
            // 
            Q.BackColor = SystemColors.MenuBar;
            Q.BorderStyle = BorderStyle.None;
            Q.FormattingEnabled = true;
            Q.ItemHeight = 25;
            Q.Location = new Point(3, 65);
            Q.Name = "Q";
            Q.Size = new Size(882, 150);
            Q.TabIndex = 25;
            // 
            // frmSeasons
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1743, 896);
            Controls.Add(panel1);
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
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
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
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Panel panel1;
        private ListBox S;
        private ListBox Q;
        private Label label5;
        private ListBox F;
    }
}