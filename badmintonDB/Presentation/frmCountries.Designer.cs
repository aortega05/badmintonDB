namespace badmintonDB.Presentation
{
    partial class frmCountries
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
            lstCountries = new ListBox();
            label1 = new Label();
            txtCouId = new TextBox();
            txtCouName = new TextBox();
            Country_Id = new Label();
            label2 = new Label();
            insertCountry = new Button();
            updateCountry = new Button();
            deleteCountry = new Button();
            clearCountry = new Button();
            SuspendLayout();
            // 
            // lstCountries
            // 
            lstCountries.FormattingEnabled = true;
            lstCountries.Location = new Point(25, 70);
            lstCountries.Name = "lstCountries";
            lstCountries.Size = new Size(300, 404);
            lstCountries.TabIndex = 0;
            lstCountries.SelectedIndexChanged += lstCountries_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 14F);
            label1.Location = new Point(77, 27);
            label1.Name = "label1";
            label1.Size = new Size(189, 29);
            label1.TabIndex = 1;
            label1.Text = "List Of Countries";
            // 
            // txtCouId
            // 
            txtCouId.Cursor = Cursors.No;
            txtCouId.Enabled = false;
            txtCouId.Location = new Point(472, 162);
            txtCouId.Name = "txtCouId";
            txtCouId.Size = new Size(103, 27);
            txtCouId.TabIndex = 2;
            txtCouId.TextChanged += txtCouId_TextChanged;
            // 
            // txtCouName
            // 
            txtCouName.Location = new Point(472, 211);
            txtCouName.Name = "txtCouName";
            txtCouName.Size = new Size(329, 27);
            txtCouName.TabIndex = 3;
            txtCouName.Click += txtCouName_Click;
            txtCouName.TextChanged += txtCouName_TextChanged;
            // 
            // Country_Id
            // 
            Country_Id.AutoSize = true;
            Country_Id.Location = new Point(350, 165);
            Country_Id.Name = "Country_Id";
            Country_Id.Size = new Size(82, 20);
            Country_Id.TabIndex = 4;
            Country_Id.Text = "Country ID:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(350, 214);
            label2.Name = "label2";
            label2.Size = new Size(107, 20);
            label2.TabIndex = 5;
            label2.Text = "Country Name:";
            label2.Click += label2_Click;
            // 
            // insertCountry
            // 
            insertCountry.Cursor = Cursors.Hand;
            insertCountry.Location = new Point(349, 285);
            insertCountry.Name = "insertCountry";
            insertCountry.Size = new Size(110, 29);
            insertCountry.TabIndex = 6;
            insertCountry.Text = "Insert";
            insertCountry.UseVisualStyleBackColor = true;
            insertCountry.Click += insertCountry_Click;
            // 
            // updateCountry
            // 
            updateCountry.Cursor = Cursors.Hand;
            updateCountry.Enabled = false;
            updateCountry.Location = new Point(711, 285);
            updateCountry.Name = "updateCountry";
            updateCountry.Size = new Size(110, 29);
            updateCountry.TabIndex = 7;
            updateCountry.Text = "Update";
            updateCountry.UseVisualStyleBackColor = true;
            updateCountry.Click += updateCountry_Click;
            // 
            // deleteCountry
            // 
            deleteCountry.Cursor = Cursors.Hand;
            deleteCountry.Location = new Point(465, 285);
            deleteCountry.Name = "deleteCountry";
            deleteCountry.Size = new Size(110, 29);
            deleteCountry.TabIndex = 8;
            deleteCountry.Text = "Delete";
            deleteCountry.UseVisualStyleBackColor = true;
            deleteCountry.Click += deleteCountry_Click;
            // 
            // clearCountry
            // 
            clearCountry.Cursor = Cursors.Hand;
            clearCountry.Location = new Point(587, 285);
            clearCountry.Name = "clearCountry";
            clearCountry.Size = new Size(110, 29);
            clearCountry.TabIndex = 9;
            clearCountry.Text = "Clear";
            clearCountry.UseVisualStyleBackColor = true;
            clearCountry.Click += clearCountry_Click;
            // 
            // frmCountries
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(865, 516);
            Controls.Add(clearCountry);
            Controls.Add(deleteCountry);
            Controls.Add(updateCountry);
            Controls.Add(insertCountry);
            Controls.Add(label2);
            Controls.Add(Country_Id);
            Controls.Add(txtCouName);
            Controls.Add(txtCouId);
            Controls.Add(label1);
            Controls.Add(lstCountries);
            Name = "frmCountries";
            Text = "frmCountries";
            Load += frmCountries_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstCountries;
        private Label label1;
        private TextBox txtCouId;
        private TextBox txtCouName;
        private Label Country_Id;
        private Label label2;
        private Button insertCountry;
        private Button updateCountry;
        private Button deleteCountry;
        private Button clearCountry;
    }
}
