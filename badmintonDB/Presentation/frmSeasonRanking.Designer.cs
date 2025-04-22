namespace badmintonDB.Presentation
{
    partial class frmSeasonRanking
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
            dataGridView1 = new DataGridView();
            Player = new DataGridViewTextBoxColumn();
            PointsWon = new DataGridViewTextBoxColumn();
            TournamentsWon = new DataGridViewTextBoxColumn();
            FinalsPlayed = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Player, PointsWon, TournamentsWon, FinalsPlayed });
            dataGridView1.Location = new Point(34, 61);
            dataGridView1.Margin = new Padding(2, 2, 2, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(664, 226);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Player
            // 
            Player.HeaderText = "Player";
            Player.MinimumWidth = 8;
            Player.Name = "Player";
            Player.Width = 150;
            // 
            // PointsWon
            // 
            PointsWon.HeaderText = "Points Won";
            PointsWon.MinimumWidth = 8;
            PointsWon.Name = "PointsWon";
            PointsWon.Width = 150;
            // 
            // TournamentsWon
            // 
            TournamentsWon.HeaderText = "Tournaments Won";
            TournamentsWon.MinimumWidth = 8;
            TournamentsWon.Name = "TournamentsWon";
            TournamentsWon.Width = 150;
            // 
            // FinalsPlayed
            // 
            FinalsPlayed.HeaderText = "Finals Played";
            FinalsPlayed.MinimumWidth = 8;
            FinalsPlayed.Name = "FinalsPlayed";
            FinalsPlayed.Width = 150;
            // 
            // frmSeasonRanking
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(725, 360);
            Controls.Add(dataGridView1);
            Margin = new Padding(2, 2, 2, 2);
            Name = "frmSeasonRanking";
            Text = "frmSeasonRanking";
            Load += frmSeasonRanking_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Player;
        private DataGridViewTextBoxColumn PointsWon;
        private DataGridViewTextBoxColumn TournamentsWon;
        private DataGridViewTextBoxColumn FinalsPlayed;
    }
}