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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            insertTournament = new Button();
            deleteTournament = new Button();
            clearTournament = new Button();
            updateTournament = new Button();
            cbxTourCountry = new ComboBox();
            SuspendLayout();
            // 
            // lstTournaments
            // 
            lstTournaments.FormattingEnabled = true;
            lstTournaments.Location = new Point(30, 62);
            lstTournaments.Margin = new Padding(3, 4, 3, 4);
            lstTournaments.Name = "lstTournaments";
            lstTournaments.Size = new Size(367, 444);
            lstTournaments.TabIndex = 0;
            lstTournaments.SelectedIndexChanged += lstTournaments_SelectedIndexChanged;
            // 
            // txtTourName
            // 
            txtTourName.Location = new Point(555, 124);
            txtTourName.Margin = new Padding(3, 4, 3, 4);
            txtTourName.Name = "txtTourName";
            txtTourName.Size = new Size(252, 27);
            txtTourName.TabIndex = 2;
            txtTourName.TextChanged += txtTourName_TextChanged;
            // 
            // txtTourCity
            // 
            txtTourCity.Location = new Point(555, 174);
            txtTourCity.Margin = new Padding(3, 4, 3, 4);
            txtTourCity.Name = "txtTourCity";
            txtTourCity.Size = new Size(252, 27);
            txtTourCity.TabIndex = 3;
            txtTourCity.TextChanged += txtTournamentCity_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(417, 128);
            label2.Name = "label2";
            label2.Size = new Size(132, 20);
            label2.TabIndex = 6;
            label2.Text = "Tournament Name";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(430, 184);
            label3.Name = "label3";
            label3.Size = new Size(117, 20);
            label3.TabIndex = 7;
            label3.Text = "Tournament City";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(405, 238);
            label4.Name = "label4";
            label4.Size = new Size(143, 20);
            label4.TabIndex = 8;
            label4.Text = "Tournament Country";
            // 
            // insertTournament
            // 
            insertTournament.Location = new Point(442, 310);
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
            deleteTournament.Location = new Point(555, 310);
            deleteTournament.Enabled = false;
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
            clearTournament.Location = new Point(659, 310);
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
            updateTournament.Location = new Point(762, 310);
            updateTournament.Enabled = false;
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
            cbxTourCountry.FormattingEnabled = true;
            cbxTourCountry.Location = new Point(555, 238);
            cbxTourCountry.Margin = new Padding(2, 2, 2, 2);
            cbxTourCountry.Name = "cbxTourCountry";
            cbxTourCountry.Size = new Size(252, 28);
            cbxTourCountry.TabIndex = 13;
            cbxTourCountry.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            cbxTourCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // frmTournaments
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(888, 596);
            Controls.Add(cbxTourCountry);
            Controls.Add(updateTournament);
            Controls.Add(clearTournament);
            Controls.Add(deleteTournament);
            Controls.Add(insertTournament);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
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
        private Label label2;
        private Label label3;
        private Label label4;
        private Button insertTournament;
        private Button deleteTournament;
        private Button clearTournament;
        private Button updateTournament;
        private ComboBox cbxTourCountry;
    }
}
