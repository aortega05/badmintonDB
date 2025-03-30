namespace badmintonDB.Presentation
{
    partial class frmMain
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
            txtAction = new Label();
            manageCountries = new Button();
            managePlayers = new Button();
            manageTournaments = new Button();
            manageSeasons = new Button();
            SuspendLayout();
            // 
            // txtAction
            // 
            txtAction.AutoSize = true;
            txtAction.Font = new Font("Tahoma", 18F);
            txtAction.Location = new Point(125, 60);
            txtAction.Name = "txtAction";
            txtAction.Size = new Size(523, 36);
            txtAction.TabIndex = 0;
            txtAction.Text = "Which action do you want to perform?";
            txtAction.Click += txtAction_Click;
            // 
            // manageCountries
            // 
            manageCountries.Cursor = Cursors.Hand;
            manageCountries.Font = new Font("Tahoma", 12F);
            manageCountries.Location = new Point(96, 132);
            manageCountries.Name = "manageCountries";
            manageCountries.Size = new Size(260, 109);
            manageCountries.TabIndex = 1;
            manageCountries.Text = "Manage Countries";
            manageCountries.UseVisualStyleBackColor = true;
            manageCountries.Click += manageCountries_Click;
            // 
            // managePlayers
            // 
            managePlayers.Cursor = Cursors.Hand;
            managePlayers.Font = new Font("Tahoma", 12F);
            managePlayers.Location = new Point(406, 132);
            managePlayers.Name = "managePlayers";
            managePlayers.Size = new Size(260, 109);
            managePlayers.TabIndex = 2;
            managePlayers.Text = "Manage Players";
            managePlayers.UseVisualStyleBackColor = true;
            managePlayers.Click += managePlayers_Click;
            // 
            // manageTournaments
            // 
            manageTournaments.Cursor = Cursors.Hand;
            manageTournaments.Font = new Font("Tahoma", 12F);
            manageTournaments.Location = new Point(96, 290);
            manageTournaments.Name = "manageTournaments";
            manageTournaments.Size = new Size(260, 114);
            manageTournaments.TabIndex = 3;
            manageTournaments.Text = "Manage Tournaments";
            manageTournaments.UseVisualStyleBackColor = true;
            manageTournaments.Click += manageTournaments_Click;
            // 
            // manageSeasons
            // 
            manageSeasons.Cursor = Cursors.Hand;
            manageSeasons.Font = new Font("Tahoma", 12F);
            manageSeasons.Location = new Point(406, 290);
            manageSeasons.Name = "manageSeasons";
            manageSeasons.Size = new Size(260, 114);
            manageSeasons.TabIndex = 4;
            manageSeasons.Text = "Manage Seasons";
            manageSeasons.UseVisualStyleBackColor = true;
            manageSeasons.Click += manageSeasons_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 474);
            Controls.Add(manageSeasons);
            Controls.Add(manageTournaments);
            Controls.Add(managePlayers);
            Controls.Add(manageCountries);
            Controls.Add(txtAction);
            Name = "frmMain";
            Text = "frmMain";
            Load += frmMain_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtAction;
        private Button manageCountries;
        private Button managePlayers;
        private Button manageTournaments;
        private Button manageSeasons;
    }
}