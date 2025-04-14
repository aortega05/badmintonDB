namespace badmintonDB.Presentation
{
    partial class frmResultPlayers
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
            Tournament = new DataGridViewTextBoxColumn();
            Result = new DataGridViewTextBoxColumn();
            Round = new DataGridViewTextBoxColumn();
            Rival = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Tournament, Result, Round, Rival });
            dataGridView1.Location = new Point(79, 110);
            dataGridView1.Margin = new Padding(4, 4, 4, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(691, 325);
            dataGridView1.TabIndex = 0;
            // 
            // Tournament
            // 
            Tournament.HeaderText = "Tournament";
            Tournament.MinimumWidth = 6;
            Tournament.Name = "Tournament";
            Tournament.Width = 125;
            // 
            // Result
            // 
            Result.HeaderText = "Result";
            Result.MinimumWidth = 6;
            Result.Name = "Result";
            Result.Width = 125;
            // 
            // Round
            // 
            Round.HeaderText = "Round";
            Round.MinimumWidth = 6;
            Round.Name = "Round";
            Round.Width = 125;
            // 
            // Rival
            // 
            Rival.HeaderText = "Rival";
            Rival.MinimumWidth = 6;
            Rival.Name = "Rival";
            Rival.Width = 125;
            // 
            // frmResultPlayers
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 562);
            Controls.Add(dataGridView1);
            Margin = new Padding(4, 4, 4, 4);
            Name = "frmResultPlayers";
            Text = "frmResultPlayers";
            Load += frmResultPlayers_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Tournament;
        private DataGridViewTextBoxColumn Result;
        private DataGridViewTextBoxColumn Round;
        private DataGridViewTextBoxColumn Rival;
    }
}