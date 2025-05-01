namespace badmintonDB.Presentation
{
    partial class frmEditionMatches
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lstQuarterfinals = new ListBox();
            lstSemifinals = new ListBox();
            lstFinal = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 10F);
            label1.Location = new Point(28, 36);
            label1.Name = "label1";
            label1.Size = new Size(125, 24);
            label1.TabIndex = 0;
            label1.Text = "Quarterfinals";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 10F);
            label2.Location = new Point(28, 194);
            label2.Name = "label2";
            label2.Size = new Size(101, 24);
            label2.TabIndex = 1;
            label2.Text = "Semifinals";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 10F);
            label3.Location = new Point(28, 300);
            label3.Name = "label3";
            label3.Size = new Size(52, 24);
            label3.TabIndex = 2;
            label3.Text = "Final";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 10F);
            label4.Location = new Point(28, 386);
            label4.Name = "label4";
            label4.Size = new Size(106, 24);
            label4.TabIndex = 3;
            label4.Text = "Champion:";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(140, 386);
            label5.Name = "label5";
            label5.Size = new Size(59, 25);
            label5.TabIndex = 4;
            label5.Text = "label5";
            label5.Click += label5_Click;
            // 
            // lstQuarterfinals
            // 
            lstQuarterfinals.BackColor = SystemColors.MenuBar;
            lstQuarterfinals.BorderStyle = BorderStyle.None;
            lstQuarterfinals.FormattingEnabled = true;
            lstQuarterfinals.ItemHeight = 25;
            lstQuarterfinals.Location = new Point(28, 62);
            lstQuarterfinals.Name = "lstQuarterfinals";
            lstQuarterfinals.Size = new Size(1005, 125);
            lstQuarterfinals.TabIndex = 5;
            lstQuarterfinals.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // lstSemifinals
            // 
            lstSemifinals.BackColor = SystemColors.MenuBar;
            lstSemifinals.BorderStyle = BorderStyle.None;
            lstSemifinals.FormattingEnabled = true;
            lstSemifinals.ItemHeight = 25;
            lstSemifinals.Location = new Point(28, 222);
            lstSemifinals.Name = "lstSemifinals";
            lstSemifinals.Size = new Size(1005, 75);
            lstSemifinals.TabIndex = 6;
            lstSemifinals.SelectedIndexChanged += lstSemifinals_SelectedIndexChanged;
            // 
            // lstFinal
            // 
            lstFinal.BackColor = SystemColors.MenuBar;
            lstFinal.BorderStyle = BorderStyle.None;
            lstFinal.FormattingEnabled = true;
            lstFinal.ItemHeight = 25;
            lstFinal.Location = new Point(28, 328);
            lstFinal.Name = "lstFinal";
            lstFinal.Size = new Size(1005, 25);
            lstFinal.TabIndex = 7;
            lstFinal.SelectedIndexChanged += lstFinal_SelectedIndexChanged;
            // 
            // frmEditionMatches
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1074, 466);
            Controls.Add(lstFinal);
            Controls.Add(lstSemifinals);
            Controls.Add(lstQuarterfinals);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmEditionMatches";
            Text = "frmEditionMatches";
            Load += frmEditionMatches_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ListBox lstQuarterfinals;
        private ListBox lstSemifinals;
        private ListBox lstFinal;
    }
}