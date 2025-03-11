namespace badmintonDB.Presentation
{
    partial class frmMain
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
            txtAction = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // txtAction
            // 
            txtAction.AutoSize = true;
            txtAction.Location = new Point(139, 50);
            txtAction.Name = "txtAction";
            txtAction.Size = new Size(258, 20);
            txtAction.TabIndex = 0;
            txtAction.Text = "What action do you want to perform?";
            // 
            // button1
            // 
            button1.Location = new Point(175, 93);
            button1.Name = "button1";
            button1.Size = new Size(185, 56);
            button1.TabIndex = 1;
            button1.Text = "Manage Countries";
            button1.UseVisualStyleBackColor = true;
            button1.Click += manageCountries_Click;
            // 
            // button2
            // 
            button2.Location = new Point(175, 176);
            button2.Name = "button2";
            button2.Size = new Size(185, 54);
            button2.TabIndex = 2;
            button2.Text = "Manage Players";
            button2.UseVisualStyleBackColor = true;
            button2.Click += managePlayers_Click;
            // 
            // button3
            // 
            button3.Location = new Point(175, 260);
            button3.Name = "button3";
            button3.Size = new Size(183, 58);
            button3.TabIndex = 3;
            button3.Text = "Manage Tournaments";
            button3.UseVisualStyleBackColor = true;
            button3.Click += manageTournaments_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(541, 389);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtAction);
            Name = "frmMain";
            Text = "frmMain";
            Load += frmMain_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtAction;
        private Button button1;
        private Button button2;
        private Button button3;
    }
}