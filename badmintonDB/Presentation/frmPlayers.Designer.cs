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
            Label label1;
            lstPlayers = new ListBox();
            textPlaName = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            insertPlayer = new Button();
            deletePlayer = new Button();
            clearplayer = new Button();
            updatePlayer = new Button();
            cbxPlaCountry = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            lstPlayerTournaments = new ListBox();
            lstPlayerEditions = new ListBox();
            btnShowResults = new Button();
            lblPlayerTournaments = new Label();
            lblPlayerEditions = new Label();
            seasonResult = new Label();
            comboBox1 = new ComboBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 14F);
            label1.Location = new Point(104, 35);
            label1.Name = "label1";
            label1.Size = new Size(166, 29);
            label1.TabIndex = 17;
            label1.Text = "List Of Players";
            label1.Click += label1_Click;
            // 
            // lstPlayers
            // 
            lstPlayers.FormattingEnabled = true;
            lstPlayers.Location = new Point(32, 78);
            lstPlayers.Margin = new Padding(3, 4, 3, 4);
            lstPlayers.Name = "lstPlayers";
            lstPlayers.Size = new Size(310, 584);
            lstPlayers.TabIndex = 0;
            lstPlayers.SelectedIndexChanged += lstPlayers_SelectedIndexChanged;
            // 
            // textPlaName
            // 
            textPlaName.Location = new Point(497, 83);
            textPlaName.Margin = new Padding(3, 4, 3, 4);
            textPlaName.Name = "textPlaName";
            textPlaName.Size = new Size(294, 27);
            textPlaName.TabIndex = 2;
            textPlaName.TextChanged += txtPlayerName_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(381, 88);
            label2.Name = "label2";
            label2.Size = new Size(93, 20);
            label2.TabIndex = 6;
            label2.Text = "Player name:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(379, 142);
            label3.Name = "label3";
            label3.Size = new Size(117, 20);
            label3.TabIndex = 7;
            label3.Text = "Player Birthdate:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(379, 202);
            label4.Name = "label4";
            label4.Size = new Size(107, 20);
            label4.TabIndex = 8;
            label4.Text = "Player Country:";
            // 
            // insertPlayer
            // 
            insertPlayer.Cursor = Cursors.Hand;
            insertPlayer.Location = new Point(376, 277);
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
            deletePlayer.Cursor = Cursors.Hand;
            deletePlayer.Enabled = false;
            deletePlayer.Location = new Point(601, 277);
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
            clearplayer.Cursor = Cursors.Hand;
            clearplayer.Location = new Point(713, 277);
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
            updatePlayer.Cursor = Cursors.Hand;
            updatePlayer.Enabled = false;
            updatePlayer.Location = new Point(488, 277);
            updatePlayer.Margin = new Padding(3, 4, 3, 4);
            updatePlayer.Name = "updatePlayer";
            updatePlayer.Size = new Size(86, 30);
            updatePlayer.TabIndex = 12;
            updatePlayer.Text = "Update";
            updatePlayer.UseVisualStyleBackColor = true;
            updatePlayer.Click += UpdatePlayer_Click;
            // 
            // cbxPlaCountry
            // 
            cbxPlaCountry.Cursor = Cursors.Hand;
            cbxPlaCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxPlaCountry.FormattingEnabled = true;
            cbxPlaCountry.Location = new Point(497, 198);
            cbxPlaCountry.Margin = new Padding(2);
            cbxPlaCountry.Name = "cbxPlaCountry";
            cbxPlaCountry.Size = new Size(294, 28);
            cbxPlaCountry.TabIndex = 15;
            cbxPlaCountry.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarTitleBackColor = Color.Blue;
            dateTimePicker1.CalendarTitleForeColor = Color.Black;
            dateTimePicker1.CalendarTrailingForeColor = Color.GreenYellow;
            dateTimePicker1.Cursor = Cursors.Hand;
            dateTimePicker1.Location = new Point(497, 142);
            dateTimePicker1.Margin = new Padding(2);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(294, 27);
            dateTimePicker1.TabIndex = 16;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // lstPlayerTournaments
            // 
            lstPlayerTournaments.FormattingEnabled = true;
            lstPlayerTournaments.Location = new Point(383, 378);
            lstPlayerTournaments.Name = "lstPlayerTournaments";
            lstPlayerTournaments.Size = new Size(191, 284);
            lstPlayerTournaments.TabIndex = 18;
            lstPlayerTournaments.SelectedIndexChanged += lstPlayerTournaments_SelectedIndexChanged;
            // 
            // lstPlayerEditions
            // 
            lstPlayerEditions.FormattingEnabled = true;
            lstPlayerEditions.Location = new Point(608, 378);
            lstPlayerEditions.Name = "lstPlayerEditions";
            lstPlayerEditions.Size = new Size(191, 284);
            lstPlayerEditions.TabIndex = 19;
            lstPlayerEditions.SelectedIndexChanged += lstPlayerEditions_SelectedIndexChanged;
            // 
            // btnShowResults
            // 
            btnShowResults.Location = new Point(833, 522);
            btnShowResults.Name = "btnShowResults";
            btnShowResults.Size = new Size(121, 29);
            btnShowResults.TabIndex = 20;
            btnShowResults.Text = "Show Results";
            btnShowResults.UseVisualStyleBackColor = true;
            // 
            // lblPlayerTournaments
            // 
            lblPlayerTournaments.AutoSize = true;
            lblPlayerTournaments.Font = new Font("Tahoma", 8F);
            lblPlayerTournaments.Location = new Point(427, 355);
            lblPlayerTournaments.Name = "lblPlayerTournaments";
            lblPlayerTournaments.Size = new Size(90, 17);
            lblPlayerTournaments.TabIndex = 21;
            lblPlayerTournaments.Text = "Tournaments";
            // 
            // lblPlayerEditions
            // 
            lblPlayerEditions.AutoSize = true;
            lblPlayerEditions.Font = new Font("Tahoma", 8F);
            lblPlayerEditions.Location = new Point(672, 355);
            lblPlayerEditions.Name = "lblPlayerEditions";
            lblPlayerEditions.Size = new Size(55, 17);
            lblPlayerEditions.TabIndex = 22;
            lblPlayerEditions.Text = "Editions";
            // 
            // seasonResult
            // 
            seasonResult.AutoSize = true;
            seasonResult.Location = new Point(672, 683);
            seasonResult.Name = "seasonResult";
            seasonResult.Size = new Size(50, 20);
            seasonResult.TabIndex = 23;
            seasonResult.Text = "label5";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(818, 466);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 24;
            // 
            // frmPlayers
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 728);
            Controls.Add(comboBox1);
            Controls.Add(seasonResult);
            Controls.Add(lblPlayerEditions);
            Controls.Add(lblPlayerTournaments);
            Controls.Add(btnShowResults);
            Controls.Add(lstPlayerEditions);
            Controls.Add(lstPlayerTournaments);
            Controls.Add(label1);
            Controls.Add(dateTimePicker1);
            Controls.Add(cbxPlaCountry);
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
        private ComboBox cbxPlaCountry;
        private TextBox txtPlaName;
        private TextBox txtPlaId;
        private DateTimePicker dateTimePicker1;
        private Label label1;
        private ListBox lstPlayerTournaments;
        private ListBox lstPlayerEditions;
        private Button btnShowResults;
        private Label lblPlayerTournaments;
        private Label lblPlayerEditions;
        private Label seasonResult;
        private ComboBox comboBox1;
    }
}