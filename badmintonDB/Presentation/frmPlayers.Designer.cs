namespace badmintonDB.Presentation
{
    partial class frmPlayers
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
            lstPlayers = new ListBox();
            textPlaName = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            insertPlayer = new Button();
            deletePlayer = new Button();
            clearplayer = new Button();
            updatePlayer = new Button();
            CldPlaBirthdate = new MonthCalendar();
            cbxPlaCountry = new ComboBox();
            SuspendLayout();
            // 
            // lstPlayers
            // 
            lstPlayers.FormattingEnabled = true;
            lstPlayers.Location = new Point(14, 42);
            lstPlayers.Margin = new Padding(3, 4, 3, 4);
            lstPlayers.Name = "lstPlayers";
            lstPlayers.Size = new Size(292, 404);
            lstPlayers.TabIndex = 0;
            lstPlayers.SelectedIndexChanged += lstPlayers_SelectedIndexChanged;
            // 
            // textPlaName
            // 
            textPlaName.Location = new Point(479, 80);
            textPlaName.Margin = new Padding(3, 4, 3, 4);
            textPlaName.Name = "textPlaName";
            textPlaName.Size = new Size(239, 27);
            textPlaName.TabIndex = 2;
            textPlaName.TextChanged += txtPlayerName_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(386, 85);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 6;
            label2.Text = "Player name";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(374, 139);
            label3.Name = "label3";
            label3.Size = new Size(114, 20);
            label3.TabIndex = 7;
            label3.Text = "Player Birthdate";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(374, 374);
            label4.Name = "label4";
            label4.Size = new Size(104, 20);
            label4.TabIndex = 8;
            label4.Text = "Player Country";
            // 
            // insertPlayer
            // 
            insertPlayer.Location = new Point(359, 462);
            insertPlayer.Margin = new Padding(3, 4, 3, 4);
            insertPlayer.Name = "insertPlayer";
            insertPlayer.Size = new Size(86, 30);
            insertPlayer.TabIndex = 9;
            insertPlayer.Text = "Insert";
            insertPlayer.UseVisualStyleBackColor = true;
            insertPlayer.Click += InsertPlayer_Click;
            // 
            // deletePlayer
            // 
            deletePlayer.Location = new Point(479, 462);
            deletePlayer.Enabled = false;
            deletePlayer.Margin = new Padding(3, 4, 3, 4);
            deletePlayer.Name = "deletePlayer";
            deletePlayer.Size = new Size(86, 30);
            deletePlayer.TabIndex = 10;
            deletePlayer.Text = "Delete";
            deletePlayer.UseVisualStyleBackColor = true;
            deletePlayer.Click += DeletePlayer_Click;
            // 
            // clearplayer
            // 
            clearplayer.Location = new Point(586, 462);
            clearplayer.Margin = new Padding(3, 4, 3, 4);
            clearplayer.Name = "clearplayer";
            clearplayer.Size = new Size(86, 30);
            clearplayer.TabIndex = 11;
            clearplayer.Text = "Clear";
            clearplayer.UseVisualStyleBackColor = true;
            clearplayer.Click += ClearPlayer_Click;
            // 
            // updatePlayer
            // 
            updatePlayer.Location = new Point(700, 462);
            updatePlayer.Enabled = false;
            updatePlayer.Margin = new Padding(3, 4, 3, 4);
            updatePlayer.Name = "updatePlayer";
            updatePlayer.Size = new Size(86, 30);
            updatePlayer.TabIndex = 12;
            updatePlayer.Text = "Update";
            updatePlayer.UseVisualStyleBackColor = true;
            updatePlayer.Click += UpdatePlayer_Click;
            // 
            // CldPlaBirthdate
            // 
            CldPlaBirthdate.Location = new Point(502, 139);
            CldPlaBirthdate.Margin = new Padding(7, 7, 7, 7);
            CldPlaBirthdate.Name = "CldPlaBirthdate";
            CldPlaBirthdate.TabIndex = 13;
            // 
            // cbxPlaCountry
            // 
            cbxPlaCountry.FormattingEnabled = true;
            cbxPlaCountry.Location = new Point(492, 371);
            cbxPlaCountry.Margin = new Padding(2, 2, 2, 2);
            cbxPlaCountry.Name = "cbxPlaCountry";
            cbxPlaCountry.Size = new Size(216, 28);
            cbxPlaCountry.TabIndex = 15;
            cbxPlaCountry.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // frmPlayers
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1140, 600);
            Controls.Add(cbxPlaCountry);
            Controls.Add(CldPlaBirthdate);
            Controls.Add(updatePlayer);
            Controls.Add(clearplayer);
            Controls.Add(deletePlayer);
            Controls.Add(insertPlayer);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textPlaName);
            Controls.Add(lstPlayers);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmPlayers";
            Text = "frmPlayers";
            Load += frmPlayers_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstPlayers;
        private TextBox textPlaName;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button insertPlayer;
        private Button deletePlayer;
        private Button clearplayer;
        private Button updatePlayer;
        private MonthCalendar CldPlaBirthdate;
        private ComboBox cbxPlaCountry;
        private TextBox txtPlaName;
        private TextBox txtPlaId;
    }
}