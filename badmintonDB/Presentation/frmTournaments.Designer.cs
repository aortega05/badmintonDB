namespace badmintonDB.Presentation
{
    partial class frmTournaments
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
            lstTournaments = new ListBox();
            txtTourName = new TextBox();
            txtTourCity = new TextBox();
            lblTouName = new Label();
            lblTouCity = new Label();
            lblTouCountry = new Label();
            insertTournament = new Button();
            deleteTournament = new Button();
            clearTournament = new Button();
            updateTournament = new Button();
            cbxTourCountry = new ComboBox();
            lblListTou = new Label();
            lstEditions = new ListBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // lstTournaments
            // 
            lstTournaments.FormattingEnabled = true;
            lstTournaments.ItemHeight = 25;
            lstTournaments.Location = new Point(40, 102);
            lstTournaments.Margin = new Padding(4, 5, 4, 5);
            lstTournaments.Name = "lstTournaments";
            lstTournaments.Size = new Size(380, 504);
            lstTournaments.TabIndex = 8;
            lstTournaments.SelectedIndexChanged += lstTournaments_SelectedIndexChanged;
            // 
            // txtTourName
            // 
            txtTourName.Location = new Point(618, 54);
            txtTourName.Margin = new Padding(4, 5, 4, 5);
            txtTourName.Name = "txtTourName";
            txtTourName.Size = new Size(314, 31);
            txtTourName.TabIndex = 2;
            txtTourName.TextChanged += txtTourName_TextChanged;
            // 
            // txtTourCity
            // 
            txtTourCity.Location = new Point(618, 115);
            txtTourCity.Margin = new Padding(4, 5, 4, 5);
            txtTourCity.Name = "txtTourCity";
            txtTourCity.Size = new Size(314, 31);
            txtTourCity.TabIndex = 3;
            txtTourCity.TextChanged += txtTournamentCity_TextChanged;
            // 
            // lblTouName
            // 
            lblTouName.AutoSize = true;
            lblTouName.Location = new Point(433, 58);
            lblTouName.Margin = new Padding(4, 0, 4, 0);
            lblTouName.Name = "lblTouName";
            lblTouName.Size = new Size(158, 25);
            lblTouName.TabIndex = 6;
            lblTouName.Text = "Tournament Name";
            lblTouName.Click += label2_Click;
            // 
            // lblTouCity
            // 
            lblTouCity.AutoSize = true;
            lblTouCity.Location = new Point(433, 124);
            lblTouCity.Margin = new Padding(4, 0, 4, 0);
            lblTouCity.Name = "lblTouCity";
            lblTouCity.Size = new Size(141, 25);
            lblTouCity.TabIndex = 7;
            lblTouCity.Text = "Tournament City";
            lblTouCity.Click += label3_Click;
            // 
            // lblTouCountry
            // 
            lblTouCountry.AutoSize = true;
            lblTouCountry.Location = new Point(433, 195);
            lblTouCountry.Margin = new Padding(4, 0, 4, 0);
            lblTouCountry.Name = "lblTouCountry";
            lblTouCountry.Size = new Size(174, 25);
            lblTouCountry.TabIndex = 8;
            lblTouCountry.Text = "Tournament Country";
            // 
            // insertTournament
            // 
            insertTournament.Cursor = Cursors.Hand;
            insertTournament.Location = new Point(449, 285);
            insertTournament.Margin = new Padding(4, 5, 4, 5);
            insertTournament.Name = "insertTournament";
            insertTournament.Size = new Size(108, 38);
            insertTournament.TabIndex = 9;
            insertTournament.Text = "Insert";
            insertTournament.UseVisualStyleBackColor = true;
            insertTournament.Click += InsertTournament_Click;
            // 
            // deleteTournament
            // 
            deleteTournament.Cursor = Cursors.Hand;
            deleteTournament.Enabled = false;
            deleteTournament.Location = new Point(726, 285);
            deleteTournament.Margin = new Padding(4, 5, 4, 5);
            deleteTournament.Name = "deleteTournament";
            deleteTournament.Size = new Size(108, 38);
            deleteTournament.TabIndex = 10;
            deleteTournament.Text = "Delete";
            deleteTournament.UseVisualStyleBackColor = true;
            deleteTournament.Click += DeleteTournament_Click;
            // 
            // clearTournament
            // 
            clearTournament.Cursor = Cursors.Hand;
            clearTournament.Location = new Point(862, 285);
            clearTournament.Margin = new Padding(4, 5, 4, 5);
            clearTournament.Name = "clearTournament";
            clearTournament.Size = new Size(108, 38);
            clearTournament.TabIndex = 11;
            clearTournament.Text = "Clear";
            clearTournament.UseVisualStyleBackColor = true;
            clearTournament.Click += ClearTournament_Click;
            // 
            // updateTournament
            // 
            updateTournament.Cursor = Cursors.Hand;
            updateTournament.Enabled = false;
            updateTournament.Location = new Point(586, 285);
            updateTournament.Margin = new Padding(4, 5, 4, 5);
            updateTournament.Name = "updateTournament";
            updateTournament.Size = new Size(108, 38);
            updateTournament.TabIndex = 12;
            updateTournament.Text = "Update";
            updateTournament.UseVisualStyleBackColor = true;
            updateTournament.Click += UpdateTournament_Click;
            // 
            // cbxTourCountry
            // 
            cbxTourCountry.Cursor = Cursors.Hand;
            cbxTourCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxTourCountry.FormattingEnabled = true;
            cbxTourCountry.Location = new Point(618, 195);
            cbxTourCountry.Margin = new Padding(2);
            cbxTourCountry.Name = "cbxTourCountry";
            cbxTourCountry.Size = new Size(314, 33);
            cbxTourCountry.TabIndex = 13;
            cbxTourCountry.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // lblListTou
            // 
            lblListTou.AutoSize = true;
            lblListTou.Font = new Font("Tahoma", 14F);
            lblListTou.Location = new Point(80, 50);
            lblListTou.Margin = new Padding(4, 0, 4, 0);
            lblListTou.Name = "lblListTou";
            lblListTou.Size = new Size(269, 34);
            lblListTou.TabIndex = 14;
            lblListTou.Text = "List Of Tournaments";
            lblListTou.Click += label1_Click;
            // 
            // lstEditions
            // 
            lstEditions.FormattingEnabled = true;
            lstEditions.ItemHeight = 25;
            lstEditions.Location = new Point(467, 387);
            lstEditions.Name = "lstEditions";
            lstEditions.Size = new Size(237, 279);
            lstEditions.TabIndex = 15;
            lstEditions.SelectedIndexChanged += Editions_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 10F);
            label1.Location = new Point(490, 348);
            label1.Name = "label1";
            label1.Size = new Size(195, 24);
            label1.TabIndex = 16;
            label1.Text = "Tournament Editions";
            label1.Click += label1_Click_2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 10F);
            label2.Location = new Point(780, 462);
            label2.Name = "label2";
            label2.Size = new Size(99, 24);
            label2.TabIndex = 17;
            label2.Text = "Champion";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(780, 495);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 18;
            label3.Text = "label3";
            label3.Click += label3_Click_1;
            // 
            // button1
            // 
            button1.Location = new Point(780, 586);
            button1.Name = "button1";
            button1.Size = new Size(202, 38);
            button1.TabIndex = 19;
            button1.Text = "View Edition Matches";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // frmTournaments
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1068, 678);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lstEditions);
            Controls.Add(lblListTou);
            Controls.Add(cbxTourCountry);
            Controls.Add(updateTournament);
            Controls.Add(clearTournament);
            Controls.Add(deleteTournament);
            Controls.Add(insertTournament);
            Controls.Add(lblTouCountry);
            Controls.Add(lblTouCity);
            Controls.Add(lblTouName);
            Controls.Add(txtTourCity);
            Controls.Add(txtTourName);
            Controls.Add(lstTournaments);
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmTournaments";
            Text = "frmTournaments";
            Load += frmTournaments_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstTournaments;
        private TextBox txtTourName;
        private TextBox txtTourCity;
        private Label lblTouName;
        private Label lblTouCity;
        private Label lblTouCountry;
        private Button insertTournament;
        private Button deleteTournament;
        private Button clearTournament;
        private Button updateTournament;
        private ComboBox cbxTourCountry;
        private Label lblListTou;
        private ListBox lstEditions;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
    }
}
