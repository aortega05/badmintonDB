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
            lstCountries.ItemHeight = 15;
            lstCountries.Location = new Point(10, 33);
            lstCountries.Margin = new Padding(3, 2, 3, 2);
            lstCountries.Name = "lstCountries";
            lstCountries.Size = new Size(218, 274);
            lstCountries.TabIndex = 0;
            lstCountries.SelectedIndexChanged += lstCountries_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 16);
            label1.Name = "label1";
            label1.Size = new Size(93, 15);
            label1.TabIndex = 1;
            label1.Text = "List of Countries";
            // 
            // txtCouId
            // 
            txtCouId.Cursor = Cursors.No;
            txtCouId.Enabled = false;
            txtCouId.Location = new Point(340, 33);
            txtCouId.Margin = new Padding(3, 2, 3, 2);
            txtCouId.Name = "txtCouId";
            txtCouId.Size = new Size(110, 23);
            txtCouId.TabIndex = 2;
            txtCouId.TextChanged += txtCouId_TextChanged;
            // 
            // txtCouName
            // 
            txtCouName.Location = new Point(340, 70);
            txtCouName.Margin = new Padding(3, 2, 3, 2);
            txtCouName.Name = "txtCouName";
            txtCouName.Size = new Size(156, 23);
            txtCouName.TabIndex = 3;
            txtCouName.Click += txtCouName_Click;
            txtCouName.TextChanged += txtCouName_TextChanged;
            // 
            // Country_Id
            // 
            Country_Id.AutoSize = true;
            Country_Id.Location = new Point(234, 35);
            Country_Id.Name = "Country_Id";
            Country_Id.Size = new Size(67, 15);
            Country_Id.TabIndex = 4;
            Country_Id.Text = "Country ID:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(234, 72);
            label2.Name = "label2";
            label2.Size = new Size(88, 15);
            label2.TabIndex = 5;
            label2.Text = "Country Name:";
            label2.Click += label2_Click;
            // 
            // insertCountry
            // 
            insertCountry.Cursor = Cursors.Hand;
            insertCountry.Location = new Point(267, 121);
            insertCountry.Margin = new Padding(3, 2, 3, 2);
            insertCountry.Name = "insertCountry";
            insertCountry.Size = new Size(82, 22);
            insertCountry.TabIndex = 6;
            insertCountry.Text = "Insert";
            insertCountry.UseVisualStyleBackColor = true;
            insertCountry.Click += insertCountry_Click;
            // 
            // updateCountry
            // 
            updateCountry.Cursor = Cursors.Hand;
            updateCountry.Enabled = false;
            updateCountry.Location = new Point(584, 121);
            updateCountry.Margin = new Padding(3, 2, 3, 2);
            updateCountry.Name = "updateCountry";
            updateCountry.Size = new Size(82, 22);
            updateCountry.TabIndex = 7;
            updateCountry.Text = "Update";
            updateCountry.UseVisualStyleBackColor = true;
            updateCountry.Click += updateCountry_Click;
            // 
            // deleteCountry
            // 
            deleteCountry.Cursor = Cursors.Hand;
            deleteCountry.Location = new Point(368, 121);
            deleteCountry.Margin = new Padding(3, 2, 3, 2);
            deleteCountry.Name = "deleteCountry";
            deleteCountry.Size = new Size(82, 22);
            deleteCountry.TabIndex = 8;
            deleteCountry.Text = "Delete";
            deleteCountry.UseVisualStyleBackColor = true;
            deleteCountry.Click += deleteCountry_Click;
            // 
            // clearCountry
            // 
            clearCountry.Cursor = Cursors.Hand;
            clearCountry.Location = new Point(475, 121);
            clearCountry.Margin = new Padding(3, 2, 3, 2);
            clearCountry.Name = "clearCountry";
            clearCountry.Size = new Size(82, 22);
            clearCountry.TabIndex = 9;
            clearCountry.Text = "Clear";
            clearCountry.UseVisualStyleBackColor = true;
            clearCountry.Click += clearCountry_Click;
            // 
            // frmCountries
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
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
            Margin = new Padding(3, 2, 3, 2);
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
