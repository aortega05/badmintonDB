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
            btnEditionMatches = new Button();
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
            txtTourName.Location = new Point(494, 43);
            txtTourName.Margin = new Padding(3, 4, 3, 4);
            txtTourName.Name = "txtTourName";
            txtTourName.Size = new Size(252, 27);
            txtTourName.TabIndex = 2;
            // 
            // txtTourCity
            // 
            txtTourCity.Location = new Point(494, 92);
            txtTourCity.Margin = new Padding(3, 4, 3, 4);
            txtTourCity.Name = "txtTourCity";
            txtTourCity.Size = new Size(252, 27);
            txtTourCity.TabIndex = 3;
            // 
            // lblTouName
            // 
            lblTouName.AutoSize = true;
            lblTouName.Location = new Point(346, 46);
            lblTouName.Name = "lblTouName";
            lblTouName.Size = new Size(132, 20);
            lblTouName.TabIndex = 6;
            lblTouName.Text = "Tournament Name";
            // 
            // lblTouCity
            // 
            lblTouCity.AutoSize = true;
            lblTouCity.Location = new Point(346, 99);
            lblTouCity.Name = "lblTouCity";
            lblTouCity.Size = new Size(117, 20);
            lblTouCity.TabIndex = 7;
            lblTouCity.Text = "Tournament City";
            // 
            // lblTouCountry
            // 
            lblTouCountry.AutoSize = true;
            lblTouCountry.Location = new Point(346, 156);
            lblTouCountry.Name = "lblTouCountry";
            lblTouCountry.Size = new Size(143, 20);
            lblTouCountry.TabIndex = 8;
            lblTouCountry.Text = "Tournament Country";
            // 
            // insertTournament
            // 
            insertTournament.Cursor = Cursors.Hand;
            insertTournament.Location = new Point(359, 228);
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
            deleteTournament.Location = new Point(581, 228);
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
            clearTournament.Location = new Point(690, 228);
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
            updateTournament.Location = new Point(469, 228);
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
            cbxTourCountry.Location = new Point(494, 156);
            cbxTourCountry.Margin = new Padding(2);
            cbxTourCountry.Name = "cbxTourCountry";
            cbxTourCountry.Size = new Size(252, 28);
            cbxTourCountry.TabIndex = 13;
            cbxTourCountry.SelectedIndexChanged += cboxTourCountry_SelectedIndexChanged;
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
            // 
            // lstEditions
            // 
            lstEditions.FormattingEnabled = true;
            lstEditions.Location = new Point(374, 310);
            lstEditions.Margin = new Padding(2);
            lstEditions.Name = "lstEditions";
            lstEditions.Size = new Size(190, 224);
            lstEditions.TabIndex = 15;
            lstEditions.SelectedIndexChanged += Editions_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 10F);
            label1.Location = new Point(392, 278);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(164, 21);
            label1.TabIndex = 16;
            label1.Text = "Tournament Editions";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 10F);
            label2.Location = new Point(624, 370);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(83, 21);
            label2.TabIndex = 17;
            label2.Text = "Champion";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(624, 396);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 18;
            label3.Text = "label3";
            // 
            // btnEditionMatches
            // 
            btnEditionMatches.Location = new Point(624, 469);
            btnEditionMatches.Margin = new Padding(2);
            btnEditionMatches.Name = "btnEditionMatches";
            btnEditionMatches.Size = new Size(162, 30);
            btnEditionMatches.TabIndex = 19;
            btnEditionMatches.Text = "View Edition Matches";
            btnEditionMatches.UseVisualStyleBackColor = true;
            btnEditionMatches.Click += btnEditionMatches_Click;
            // 
            // frmTournaments
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(854, 542);
            Controls.Add(btnEditionMatches);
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
        private ListBox lstEditions;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnEditionMatches;
    }
}
