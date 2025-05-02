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
            lblChampions = new Label();
            lblQuarterfinals = new ListBox();
            lblSemifinals = new ListBox();
            lblFinal = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 10F);
            label1.Location = new Point(22, 29);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(106, 21);
            label1.TabIndex = 0;
            label1.Text = "Quarterfinals";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 10F);
            label2.Location = new Point(22, 155);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(85, 21);
            label2.TabIndex = 1;
            label2.Text = "Semifinals";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 10F);
            label3.Location = new Point(22, 240);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(45, 21);
            label3.TabIndex = 2;
            label3.Text = "Final";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 10F);
            label4.Location = new Point(22, 309);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(89, 21);
            label4.TabIndex = 3;
            label4.Text = "Champion:";
            // 
            // lblChampions
            // 
            lblChampions.AutoSize = true;
            lblChampions.Location = new Point(112, 309);
            lblChampions.Margin = new Padding(2, 0, 2, 0);
            lblChampions.Name = "lblChampions";
            lblChampions.Size = new Size(50, 20);
            lblChampions.TabIndex = 4;
            lblChampions.Text = "label5";
            // 
            // lblQuarterfinals
            // 
            lblQuarterfinals.BackColor = SystemColors.MenuBar;
            lblQuarterfinals.BorderStyle = BorderStyle.None;
            lblQuarterfinals.FormattingEnabled = true;
            lblQuarterfinals.Location = new Point(22, 50);
            lblQuarterfinals.Margin = new Padding(2);
            lblQuarterfinals.Name = "lblQuarterfinals";
            lblQuarterfinals.Size = new Size(804, 100);
            lblQuarterfinals.TabIndex = 5;
            // 
            // lblSemifinals
            // 
            lblSemifinals.BackColor = SystemColors.MenuBar;
            lblSemifinals.BorderStyle = BorderStyle.None;
            lblSemifinals.FormattingEnabled = true;
            lblSemifinals.Location = new Point(22, 178);
            lblSemifinals.Margin = new Padding(2);
            lblSemifinals.Name = "lblSemifinals";
            lblSemifinals.Size = new Size(804, 60);
            lblSemifinals.TabIndex = 6;
            // 
            // lblFinal
            // 
            lblFinal.BackColor = SystemColors.MenuBar;
            lblFinal.BorderStyle = BorderStyle.None;
            lblFinal.FormattingEnabled = true;
            lblFinal.Location = new Point(22, 262);
            lblFinal.Margin = new Padding(2);
            lblFinal.Name = "lblFinal";
            lblFinal.Size = new Size(804, 20);
            lblFinal.TabIndex = 7;
            // 
            // frmEditionMatches
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(859, 373);
            Controls.Add(lblFinal);
            Controls.Add(lblSemifinals);
            Controls.Add(lblQuarterfinals);
            Controls.Add(lblChampions);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(2);
            Name = "frmEditionMatches";
            Text = "frmEditionMatches";
            Load += frmEditionMatches_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblChampions;
        private ListBox lblQuarterfinals;
        private ListBox lblSemifinals;
        private ListBox lblFinal;
    }
}