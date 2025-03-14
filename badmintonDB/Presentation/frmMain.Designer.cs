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
            SuspendLayout();
            // 
            // txtAction
            // 
            txtAction.AutoSize = true;
            txtAction.Font = new Font("Tahoma", 14F);
            txtAction.Location = new Point(145, 46);
            txtAction.Name = "txtAction";
            txtAction.Size = new Size(421, 29);
            txtAction.TabIndex = 0;
            txtAction.Text = "Which action do you want to perform?";
            // 
            // manageCountries
            // 
            manageCountries.Location = new Point(239, 109);
            manageCountries.Name = "manageCountries";
            manageCountries.Size = new Size(198, 67);
            manageCountries.TabIndex = 1;
            manageCountries.Text = "Manage Countries";
            manageCountries.UseVisualStyleBackColor = true;
            manageCountries.Click += manageCountries_Click;
            // 
            // managePlayers
            // 
            managePlayers.Location = new Point(239, 200);
            managePlayers.Name = "managePlayers";
            managePlayers.Size = new Size(198, 72);
            managePlayers.TabIndex = 2;
            managePlayers.Text = "Manage Players";
            managePlayers.UseVisualStyleBackColor = true;
            managePlayers.Click += managePlayers_Click;
            // 
            // manageTournaments
            // 
            manageTournaments.Location = new Point(239, 296);
            manageTournaments.Name = "manageTournaments";
            manageTournaments.Size = new Size(198, 75);
            manageTournaments.TabIndex = 3;
            manageTournaments.Text = "Manage Tournaments";
            manageTournaments.UseVisualStyleBackColor = true;
            manageTournaments.Click += manageTournaments_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(705, 444);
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
    }
}