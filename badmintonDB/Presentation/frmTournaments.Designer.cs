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
            SuspendLayout();
            // 
            // lstTournaments
            // 
            lstTournaments.FormattingEnabled = true;
            lstTournaments.Location = new Point(32, 82);
            lstTournaments.Margin = new Padding(3, 4, 3, 4);
            lstTournaments.Name = "lstTournaments";
            lstTournaments.Size = new Size(305, 404);
            lstTournaments.TabIndex = 8;
            lstTournaments.SelectedIndexChanged += lstTournaments_SelectedIndexChanged;
            // 
            // txtTourName
            // 
            txtTourName.Location = new Point(515, 145);
            txtTourName.Margin = new Padding(3, 4, 3, 4);
            txtTourName.Name = "txtTourName";
            txtTourName.Size = new Size(252, 27);
            txtTourName.TabIndex = 2;
            txtTourName.TextChanged += txtTourName_TextChanged;
            // 
            // txtTourCity
            // 
            txtTourCity.Location = new Point(515, 194);
            txtTourCity.Margin = new Padding(3, 4, 3, 4);
            txtTourCity.Name = "txtTourCity";
            txtTourCity.Size = new Size(252, 27);
            txtTourCity.TabIndex = 3;
            txtTourCity.TextChanged += txtTournamentCity_TextChanged;
            // 
            // lblTouName
            // 
            lblTouName.AutoSize = true;
            lblTouName.Location = new Point(367, 148);
            lblTouName.Name = "lblTouName";
            lblTouName.Size = new Size(132, 20);
            lblTouName.TabIndex = 6;
            lblTouName.Text = "Tournament Name";
            lblTouName.Click += label2_Click;
            // 
            // lblTouCity
            // 
            lblTouCity.AutoSize = true;
            lblTouCity.Location = new Point(367, 201);
            lblTouCity.Name = "lblTouCity";
            lblTouCity.Size = new Size(117, 20);
            lblTouCity.TabIndex = 7;
            lblTouCity.Text = "Tournament City";
            lblTouCity.Click += label3_Click;
            // 
            // lblTouCountry
            // 
            lblTouCountry.AutoSize = true;
            lblTouCountry.Location = new Point(367, 258);
            lblTouCountry.Name = "lblTouCountry";
            lblTouCountry.Size = new Size(143, 20);
            lblTouCountry.TabIndex = 8;
            lblTouCountry.Text = "Tournament Country";
            // 
            // insertTournament
            // 
            insertTournament.Cursor = Cursors.Hand;
            insertTournament.Location = new Point(380, 330);
            insertTournament.Margin = new Padding(3, 4, 3, 4);
            insertTournament.Name = "insertTournament";
            insertTournament.Size = new Size(86, 30);
            insertTournament.TabIndex = 9;
            insertTournament.Text = "Insert";
            insertTournament.UseVisualStyleBackColor = true;
            insertTournament.Click += InsertTournament_Click;
            // 
            // deleteTournament
            // 
            deleteTournament.Cursor = Cursors.Hand;
            deleteTournament.Enabled = false;
            deleteTournament.Location = new Point(602, 330);
            deleteTournament.Margin = new Padding(3, 4, 3, 4);
            deleteTournament.Name = "deleteTournament";
            deleteTournament.Size = new Size(86, 30);
            deleteTournament.TabIndex = 10;
            deleteTournament.Text = "Delete";
            deleteTournament.UseVisualStyleBackColor = true;
            deleteTournament.Click += DeleteTournament_Click;
            // 
            // clearTournament
            // 
            clearTournament.Cursor = Cursors.Hand;
            clearTournament.Location = new Point(710, 330);
            clearTournament.Margin = new Padding(3, 4, 3, 4);
            clearTournament.Name = "clearTournament";
            clearTournament.Size = new Size(86, 30);
            clearTournament.TabIndex = 11;
            clearTournament.Text = "Clear";
            clearTournament.UseVisualStyleBackColor = true;
            clearTournament.Click += ClearTournament_Click;
            // 
            // updateTournament
            // 
            updateTournament.Cursor = Cursors.Hand;
            updateTournament.Enabled = false;
            updateTournament.Location = new Point(490, 330);
            updateTournament.Margin = new Padding(3, 4, 3, 4);
            updateTournament.Name = "updateTournament";
            updateTournament.Size = new Size(86, 30);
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
            cbxTourCountry.Location = new Point(515, 258);
            cbxTourCountry.Margin = new Padding(2);
            cbxTourCountry.Name = "cbxTourCountry";
            cbxTourCountry.Size = new Size(252, 28);
            cbxTourCountry.TabIndex = 13;
            cbxTourCountry.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // lblListTou
            // 
            lblListTou.AutoSize = true;
            lblListTou.Font = new Font("Tahoma", 14F);
            lblListTou.Location = new Point(64, 40);
            lblListTou.Name = "lblListTou";
            lblListTou.Size = new Size(230, 29);
            lblListTou.TabIndex = 14;
            lblListTou.Text = "List Of Tournaments";
            lblListTou.Click += label1_Click;
            // 
            // frmTournaments
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(854, 542);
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
            Margin = new Padding(3, 4, 3, 4);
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
    }
}
