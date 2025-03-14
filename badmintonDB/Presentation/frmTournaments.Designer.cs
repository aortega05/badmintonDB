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
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            comboBox1 = new ComboBox();
            SuspendLayout();
            // 
            // lstTournaments
            // 
            lstTournaments.FormattingEnabled = true;
            lstTournaments.ItemHeight = 25;
            lstTournaments.Location = new Point(37, 78);
            lstTournaments.Margin = new Padding(4, 5, 4, 5);
            lstTournaments.Name = "lstTournaments";
            lstTournaments.Size = new Size(458, 554);
            lstTournaments.TabIndex = 0;
            lstTournaments.SelectedIndexChanged += lstTournaments_SelectedIndexChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(694, 155);
            textBox2.Margin = new Padding(4, 5, 4, 5);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(314, 31);
            textBox2.TabIndex = 2;
            textBox2.TextChanged += txtTourName_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(694, 217);
            textBox3.Margin = new Padding(4, 5, 4, 5);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(314, 31);
            textBox3.TabIndex = 3;
            textBox3.TextChanged += txtTournamentCity_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(521, 160);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(158, 25);
            label2.TabIndex = 6;
            label2.Text = "Tournament Name";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(537, 230);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(141, 25);
            label3.TabIndex = 7;
            label3.Text = "Tournament City";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(506, 298);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(174, 25);
            label4.TabIndex = 8;
            label4.Text = "Tournament Country";
            // 
            // button1
            // 
            button1.Location = new Point(553, 388);
            button1.Margin = new Padding(4, 5, 4, 5);
            button1.Name = "button1";
            button1.Size = new Size(107, 38);
            button1.TabIndex = 9;
            button1.Text = "Insert";
            button1.UseVisualStyleBackColor = true;
            button1.Click += InsertTournament_Click;
            // 
            // button2
            // 
            button2.Location = new Point(694, 388);
            button2.Margin = new Padding(4, 5, 4, 5);
            button2.Name = "button2";
            button2.Size = new Size(107, 38);
            button2.TabIndex = 10;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = true;
            button2.Click += DeleteTournament_Click;
            // 
            // button3
            // 
            button3.Location = new Point(824, 388);
            button3.Margin = new Padding(4, 5, 4, 5);
            button3.Name = "button3";
            button3.Size = new Size(107, 38);
            button3.TabIndex = 11;
            button3.Text = "Clear";
            button3.UseVisualStyleBackColor = true;
            button3.Click += ClearTournament_Click;
            // 
            // button4
            // 
            button4.Location = new Point(953, 388);
            button4.Margin = new Padding(4, 5, 4, 5);
            button4.Name = "button4";
            button4.Size = new Size(107, 38);
            button4.TabIndex = 12;
            button4.Text = "Update";
            button4.UseVisualStyleBackColor = true;
            button4.Click += UpdateTournament_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(694, 298);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(314, 33);
            comboBox1.TabIndex = 13;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // frmTournaments
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1110, 745);
            Controls.Add(comboBox1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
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
        private TextBox textBox2;
        private TextBox txtTourId;
        private TextBox txtTourName;
        private TextBox txtTournamentCity;
        private TextBox txtTourID;
        private TextBox txtTourCountry;
        //private TextBox txtTourCountry;
        private TextBox textBox3;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private ComboBox comboBox1;
    }
}