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
            cbxPlaCountry = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            SuspendLayout();
            // 
            // lstPlayers
            // 
            lstPlayers.FormattingEnabled = true;
            lstPlayers.ItemHeight = 25;
            lstPlayers.Location = new Point(18, 52);
            lstPlayers.Margin = new Padding(4, 5, 4, 5);
            lstPlayers.Name = "lstPlayers";
            lstPlayers.Size = new Size(364, 504);
            lstPlayers.TabIndex = 0;
            lstPlayers.SelectedIndexChanged += lstPlayers_SelectedIndexChanged;
            // 
            // textPlaName
            // 
            textPlaName.Location = new Point(599, 100);
            textPlaName.Margin = new Padding(4, 5, 4, 5);
            textPlaName.Name = "textPlaName";
            textPlaName.Size = new Size(298, 31);
            textPlaName.TabIndex = 2;
            textPlaName.TextChanged += txtPlayerName_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(482, 106);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(108, 25);
            label2.TabIndex = 6;
            label2.Text = "Player name";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(468, 174);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(135, 25);
            label3.TabIndex = 7;
            label3.Text = "Player Birthdate";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(468, 282);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(127, 25);
            label4.TabIndex = 8;
            label4.Text = "Player Country";
            // 
            // insertPlayer
            // 
            insertPlayer.Location = new Point(449, 392);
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
            deletePlayer.Enabled = false;
            deletePlayer.Location = new Point(599, 392);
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
            clearplayer.Location = new Point(732, 392);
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
            updatePlayer.Enabled = false;
            updatePlayer.Location = new Point(875, 392);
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
            cbxPlaCountry.FormattingEnabled = true;
            cbxPlaCountry.Location = new Point(615, 278);
            cbxPlaCountry.Margin = new Padding(2);
            cbxPlaCountry.Name = "cbxPlaCountry";
            cbxPlaCountry.Size = new Size(269, 33);
            cbxPlaCountry.TabIndex = 15;
            cbxPlaCountry.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            cbxPlaCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(615, 174);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(282, 31);
            dateTimePicker1.TabIndex = 16;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // frmPlayers
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1425, 750);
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
    }
}