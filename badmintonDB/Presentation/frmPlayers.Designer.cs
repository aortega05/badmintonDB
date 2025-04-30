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
            label1.Location = new Point(130, 44);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(192, 34);
            label1.TabIndex = 17;
            label1.Text = "List Of Players";
            label1.Click += label1_Click;
            // 
            // lstPlayers
            // 
            lstPlayers.FormattingEnabled = true;
            lstPlayers.ItemHeight = 25;
            lstPlayers.Location = new Point(40, 98);
            lstPlayers.Margin = new Padding(4, 5, 4, 5);
            lstPlayers.Name = "lstPlayers";
            lstPlayers.Size = new Size(386, 729);
            lstPlayers.TabIndex = 0;
            lstPlayers.SelectedIndexChanged += lstPlayers_SelectedIndexChanged;
            // 
            // textPlaName
            // 
            textPlaName.Location = new Point(621, 104);
            textPlaName.Margin = new Padding(4, 5, 4, 5);
            textPlaName.Name = "textPlaName";
            textPlaName.Size = new Size(366, 31);
            textPlaName.TabIndex = 2;
            textPlaName.TextChanged += txtPlayerName_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(476, 110);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(112, 25);
            label2.TabIndex = 6;
            label2.Text = "Player name:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(474, 178);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(139, 25);
            label3.TabIndex = 7;
            label3.Text = "Player Birthdate:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(474, 252);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(131, 25);
            label4.TabIndex = 8;
            label4.Text = "Player Country:";
            // 
            // insertPlayer
            // 
            insertPlayer.Cursor = Cursors.Hand;
            insertPlayer.Location = new Point(470, 346);
            insertPlayer.Margin = new Padding(4, 5, 4, 5);
            insertPlayer.Name = "insertPlayer";
            insertPlayer.Size = new Size(108, 38);
            insertPlayer.TabIndex = 9;
            insertPlayer.Text = "Insert";
            insertPlayer.UseVisualStyleBackColor = true;
            insertPlayer.Click += InsertPlayer_Click;
            // 
            // deletePlayer
            // 
            deletePlayer.Cursor = Cursors.Hand;
            deletePlayer.Enabled = false;
            deletePlayer.Location = new Point(751, 346);
            deletePlayer.Margin = new Padding(4, 5, 4, 5);
            deletePlayer.Name = "deletePlayer";
            deletePlayer.Size = new Size(108, 38);
            deletePlayer.TabIndex = 10;
            deletePlayer.Text = "Delete";
            deletePlayer.UseVisualStyleBackColor = true;
            deletePlayer.Click += DeletePlayer_Click;
            // 
            // clearplayer
            // 
            clearplayer.Cursor = Cursors.Hand;
            clearplayer.Location = new Point(891, 346);
            clearplayer.Margin = new Padding(4, 5, 4, 5);
            clearplayer.Name = "clearplayer";
            clearplayer.Size = new Size(108, 38);
            clearplayer.TabIndex = 11;
            clearplayer.Text = "Clear";
            clearplayer.UseVisualStyleBackColor = true;
            clearplayer.Click += ClearPlayer_Click;
            // 
            // updatePlayer
            // 
            updatePlayer.Cursor = Cursors.Hand;
            updatePlayer.Enabled = false;
            updatePlayer.Location = new Point(610, 346);
            updatePlayer.Margin = new Padding(4, 5, 4, 5);
            updatePlayer.Name = "updatePlayer";
            updatePlayer.Size = new Size(108, 38);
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
            cbxPlaCountry.Location = new Point(621, 248);
            cbxPlaCountry.Margin = new Padding(2);
            cbxPlaCountry.Name = "cbxPlaCountry";
            cbxPlaCountry.Size = new Size(366, 33);
            cbxPlaCountry.TabIndex = 15;
            cbxPlaCountry.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarTitleBackColor = Color.Blue;
            dateTimePicker1.CalendarTitleForeColor = Color.Black;
            dateTimePicker1.CalendarTrailingForeColor = Color.GreenYellow;
            dateTimePicker1.Cursor = Cursors.Hand;
            dateTimePicker1.Location = new Point(621, 178);
            dateTimePicker1.Margin = new Padding(2);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(366, 31);
            dateTimePicker1.TabIndex = 16;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // lstPlayerTournaments
            // 
            lstPlayerTournaments.FormattingEnabled = true;
            lstPlayerTournaments.ItemHeight = 25;
            lstPlayerTournaments.Location = new Point(479, 472);
            lstPlayerTournaments.Margin = new Padding(4);
            lstPlayerTournaments.Name = "lstPlayerTournaments";
            lstPlayerTournaments.Size = new Size(238, 354);
            lstPlayerTournaments.TabIndex = 18;
            lstPlayerTournaments.SelectedIndexChanged += lstPlayerTournaments_SelectedIndexChanged;
            // 
            // lstPlayerEditions
            // 
            lstPlayerEditions.FormattingEnabled = true;
            lstPlayerEditions.ItemHeight = 25;
            lstPlayerEditions.Location = new Point(760, 472);
            lstPlayerEditions.Margin = new Padding(4);
            lstPlayerEditions.Name = "lstPlayerEditions";
            lstPlayerEditions.Size = new Size(238, 354);
            lstPlayerEditions.TabIndex = 19;
            lstPlayerEditions.SelectedIndexChanged += lstPlayerEditions_SelectedIndexChanged;
            // 
            // btnShowResults
            // 
            btnShowResults.Location = new Point(1041, 652);
            btnShowResults.Margin = new Padding(4);
            btnShowResults.Name = "btnShowResults";
            btnShowResults.Size = new Size(151, 36);
            btnShowResults.TabIndex = 20;
            btnShowResults.Text = "Show Results";
            btnShowResults.UseVisualStyleBackColor = true;
            btnShowResults.Click += btnShowResults_Click;
            // 
            // lblPlayerTournaments
            // 
            lblPlayerTournaments.AutoSize = true;
            lblPlayerTournaments.Font = new Font("Tahoma", 8F);
            lblPlayerTournaments.Location = new Point(534, 444);
            lblPlayerTournaments.Margin = new Padding(4, 0, 4, 0);
            lblPlayerTournaments.Name = "lblPlayerTournaments";
            lblPlayerTournaments.Size = new Size(103, 19);
            lblPlayerTournaments.TabIndex = 21;
            lblPlayerTournaments.Text = "Tournaments";
            // 
            // lblPlayerEditions
            // 
            lblPlayerEditions.AutoSize = true;
            lblPlayerEditions.Font = new Font("Tahoma", 8F);
            lblPlayerEditions.Location = new Point(840, 444);
            lblPlayerEditions.Margin = new Padding(4, 0, 4, 0);
            lblPlayerEditions.Name = "lblPlayerEditions";
            lblPlayerEditions.Size = new Size(65, 19);
            lblPlayerEditions.TabIndex = 22;
            lblPlayerEditions.Text = "Editions";
            // 
            // seasonResult
            // 
            seasonResult.AutoSize = true;
            seasonResult.Location = new Point(840, 854);
            seasonResult.Margin = new Padding(4, 0, 4, 0);
            seasonResult.Name = "seasonResult";
            seasonResult.Size = new Size(59, 25);
            seasonResult.TabIndex = 23;
            seasonResult.Text = "label5";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(1022, 582);
            comboBox1.Margin = new Padding(4);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(188, 33);
            comboBox1.TabIndex = 24;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged_1;
            // 
            // frmPlayers
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1300, 910);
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
            Margin = new Padding(4, 5, 4, 5);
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