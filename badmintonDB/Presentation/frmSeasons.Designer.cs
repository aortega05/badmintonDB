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
            lstSeasons.Location = new Point(22, 70);
            lstSeasons.Margin = new Padding(2);
            lstSeasons.Name = "lstSeasons";
            lstSeasons.Size = new Size(312, 604);
            lstSeasons.TabIndex = 0;
            lstSeasons.SelectedIndexChanged += lstSeasons_SelectedIndexChanged;
            // 
            // btnGenerateSeason
            // 
            btnGenerateSeason.Cursor = Cursors.Hand;
            btnGenerateSeason.Location = new Point(795, 32);
            btnGenerateSeason.Margin = new Padding(2);
            btnGenerateSeason.Name = "btnGenerateSeason";
            btnGenerateSeason.Size = new Size(166, 51);
            btnGenerateSeason.TabIndex = 1;
            btnGenerateSeason.Text = "Generate Season";
            btnGenerateSeason.UseVisualStyleBackColor = true;
            btnGenerateSeason.Click += btnGenerateSeason_Click;
            // 
            // upDownYear
            // 
            upDownYear.Cursor = Cursors.Hand;
            upDownYear.Location = new Point(411, 68);
            upDownYear.Margin = new Padding(2);
            upDownYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            upDownYear.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            upDownYear.Name = "upDownYear";
            upDownYear.Size = new Size(110, 27);
            upDownYear.TabIndex = 4;
            upDownYear.Value = new decimal(new int[] { 2000, 0, 0, 0 });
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
            upDownNumTournaments.Location = new Point(721, 66);
            upDownNumTournaments.Margin = new Padding(2);
            upDownNumTournaments.Name = "upDownNumTournaments";
            upDownNumTournaments.Size = new Size(55, 27);
            upDownNumTournaments.TabIndex = 6;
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
            // 
            // lstSeasonTournaments
            // 
            lstSeasonTournaments.FormattingEnabled = true;
            lstSeasonTournaments.Location = new Point(353, 203);
            lstSeasonTournaments.Margin = new Padding(2);
            lstSeasonTournaments.Name = "lstSeasonTournaments";
            lstSeasonTournaments.Size = new Size(205, 204);
            lstSeasonTournaments.TabIndex = 9;
            lstSeasonTournaments.SelectedIndexChanged += lstSeasonTournaments_SelectedIndexChanged;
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
            btnAddTournament.Click += btnAddTournament_Click;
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
            btnClearTournament.Click += btnClearTournament_Click;
            // 
            // btnShowRanking
            // 
            btnShowRanking.Cursor = Cursors.Hand;
            btnShowRanking.Location = new Point(975, 68);
            btnShowRanking.Margin = new Padding(2);
            btnShowRanking.Name = "btnShowRanking";
            btnShowRanking.Size = new Size(172, 31);
            btnShowRanking.TabIndex = 14;
            btnShowRanking.Text = "Show Season Ranking";
            btnShowRanking.UseVisualStyleBackColor = true;
            btnShowRanking.Click += btnShowRanking_Click;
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
            btnRemoveSeason.Click += btnRemoveSeason_Click;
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
            // 
            // checkBoxRandom
            // 
            checkBoxRandom.AutoSize = true;
            checkBoxRandom.Location = new Point(500, 111);
            checkBoxRandom.Name = "checkBoxRandom";
            checkBoxRandom.Size = new Size(162, 24);
            checkBoxRandom.TabIndex = 17;
            checkBoxRandom.Text = "Generate Randomly";
            checkBoxRandom.UseVisualStyleBackColor = true;
            // 
            // btnClearInfo
            // 
            btnClearInfo.Cursor = Cursors.Hand;
            btnClearInfo.Location = new Point(812, 88);
            btnClearInfo.Name = "btnClearInfo";
            btnClearInfo.Size = new Size(136, 36);
            btnClearInfo.TabIndex = 18;
            btnClearInfo.Text = "Clear Info";
            btnClearInfo.UseVisualStyleBackColor = true;
            btnClearInfo.Click += btnClearInfo_Click;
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
            checkBoxChooseRandom.CheckedChanged += checkBoxChooseRandom_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 10F);
            label1.Location = new Point(2, 15);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(106, 21);
            label1.TabIndex = 21;
            label1.Text = "Quarterfinals";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 10F);
            label2.Location = new Point(2, 235);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(85, 21);
            label2.TabIndex = 22;
            label2.Text = "Semifinals";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 10F);
            label3.Location = new Point(10, 398);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(45, 21);
            label3.TabIndex = 23;
            label3.Text = "Final";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 10F);
            label4.Location = new Point(90, 510);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(89, 21);
            label4.TabIndex = 24;
            label4.Text = "Champion:";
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
            panel1.Location = new Point(664, 151);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(721, 554);
            panel1.TabIndex = 25;
            panel1.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(237, 510);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 28;
            label5.Text = "label5";
            // 
            // F
            // 
            F.BackColor = SystemColors.MenuBar;
            F.BorderStyle = BorderStyle.None;
            F.FormattingEnabled = true;
            F.Location = new Point(10, 428);
            F.Margin = new Padding(2);
            F.Name = "F";
            F.Size = new Size(698, 20);
            F.TabIndex = 27;
            // 
            // S
            // 
            S.BackColor = SystemColors.MenuBar;
            S.BorderStyle = BorderStyle.None;
            S.FormattingEnabled = true;
            S.Location = new Point(2, 269);
            S.Margin = new Padding(2);
            S.Name = "S";
            S.Size = new Size(706, 60);
            S.TabIndex = 26;
            // 
            // Q
            // 
            Q.BackColor = SystemColors.MenuBar;
            Q.BorderStyle = BorderStyle.None;
            Q.FormattingEnabled = true;
            Q.Location = new Point(2, 52);
            Q.Margin = new Padding(2);
            Q.Name = "Q";
            Q.Size = new Size(706, 120);
            Q.TabIndex = 25;
            // 
            // frmSeasons
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1394, 717);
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