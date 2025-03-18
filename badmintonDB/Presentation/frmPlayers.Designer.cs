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
            lstPlayers.Size = new Size(386, 504);
            lstPlayers.TabIndex = 0;
            lstPlayers.SelectedIndexChanged += lstPlayers_SelectedIndexChanged;
            // 
            // textPlaName
            // 
            textPlaName.Location = new Point(628, 198);
            textPlaName.Margin = new Padding(4, 5, 4, 5);
            textPlaName.Name = "textPlaName";
            textPlaName.Size = new Size(366, 31);
            textPlaName.TabIndex = 2;
            textPlaName.TextChanged += txtPlayerName_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(482, 204);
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
            label3.Location = new Point(480, 271);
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
            label4.Location = new Point(480, 346);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(131, 25);
            label4.TabIndex = 8;
            label4.Text = "Player Country:";
            // 
            // insertPlayer
            // 
            insertPlayer.Location = new Point(476, 440);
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
            deletePlayer.Location = new Point(758, 440);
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
            clearplayer.Location = new Point(898, 440);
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
            updatePlayer.Location = new Point(616, 440);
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
            cbxPlaCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxPlaCountry.FormattingEnabled = true;
            cbxPlaCountry.Location = new Point(628, 341);
            cbxPlaCountry.Margin = new Padding(2);
            cbxPlaCountry.Name = "cbxPlaCountry";
            cbxPlaCountry.Size = new Size(366, 33);
            cbxPlaCountry.TabIndex = 15;
            cbxPlaCountry.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(628, 271);
            dateTimePicker1.Margin = new Padding(2);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(366, 31);
            dateTimePicker1.TabIndex = 16;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // frmPlayers
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1112, 665);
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
    }
}