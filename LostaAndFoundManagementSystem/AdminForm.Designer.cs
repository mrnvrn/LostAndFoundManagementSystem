namespace LostAndFoundForms
{
    partial class AdminForm
    {
       
        private System.ComponentModel.IContainer components = null;

        
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblClaimNumber = new Label();
            txtClaimNumber = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnSave = new Button();
            btnBack = new Button();
            lblRecordFoundItem = new Label();
            panel1 = new Panel();
            lblDateFound = new Label();
            dtpDateFound = new DateTimePicker();
            lblLocationFound = new Label();
            txtLocationFound = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblItemName = new Label();
            txtItemName = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            
            lblClaimNumber.AutoSize = true;
            lblClaimNumber.BackColor = Color.LightGray;
            lblClaimNumber.Font = new Font("Segoe UI", 10F);
            lblClaimNumber.Location = new Point(64, 36);
            lblClaimNumber.Name = "lblClaimNumber";
            lblClaimNumber.Size = new Size(100, 19);
            lblClaimNumber.TabIndex = 0;
            lblClaimNumber.Text = "Claim Number:";
            lblClaimNumber.Click += lblClaimNumber_Click;
            
            txtClaimNumber.Location = new Point(359, 32);
            txtClaimNumber.Name = "txtClaimNumber";
            txtClaimNumber.Size = new Size(166, 23);
            txtClaimNumber.TabIndex = 1;
            txtClaimNumber.TextChanged += txtClaimNumber_TextChanged;
            
            lblDescription.AutoSize = true;
            lblDescription.BackColor = Color.LightGray;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.Location = new Point(64, 290);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(113, 19);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Item Description:";
             
            txtDescription.Location = new Point(359, 286);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(166, 23);
            txtDescription.TabIndex = 3;
             
            btnSave.BackColor = Color.LightGray;
            btnSave.Font = new Font("Constantia", 9.75F, FontStyle.Italic);
            btnSave.Location = new Point(64, 348);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(73, 23);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click_1;
           
            btnBack.BackColor = Color.LightGray;
            btnBack.Font = new Font("Constantia", 9.75F, FontStyle.Italic);
            btnBack.Location = new Point(359, 348);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            
            lblRecordFoundItem.AutoSize = true;
            lblRecordFoundItem.Font = new Font("Sitka Small", 20.25F, FontStyle.Bold);
            lblRecordFoundItem.Location = new Point(272, 38);
            lblRecordFoundItem.Name = "lblRecordFoundItem";
            lblRecordFoundItem.Size = new Size(288, 40);
            lblRecordFoundItem.TabIndex = 6;
            lblRecordFoundItem.Text = "Record Found Item";
            
            panel1.BackColor = SystemColors.ControlLightLight;
            panel1.Controls.Add(lblDateFound);
            panel1.Controls.Add(dtpDateFound);
            panel1.Controls.Add(lblLocationFound);
            panel1.Controls.Add(txtLocationFound);
            panel1.Controls.Add(lblCategory);
            panel1.Controls.Add(cboCategory);
            panel1.Controls.Add(lblItemName);
            panel1.Controls.Add(txtItemName);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(lblDescription);
            panel1.Controls.Add(txtDescription);
            panel1.Controls.Add(lblClaimNumber);
            panel1.Controls.Add(txtClaimNumber);
            panel1.Location = new Point(110, 100);
            panel1.Name = "panel1";
            panel1.Size = new Size(608, 417);
            panel1.TabIndex = 7;
            
            lblDateFound.AutoSize = true;
            lblDateFound.BackColor = Color.LightGray;
            lblDateFound.Location = new Point(64, 253);
            lblDateFound.Name = "lblDateFound";
            lblDateFound.Size = new Size(68, 15);
            lblDateFound.TabIndex = 13;
            lblDateFound.Text = "DateFound:";
            
            dtpDateFound.Location = new Point(359, 247);
            dtpDateFound.Name = "dtpDateFound";
            dtpDateFound.Size = new Size(200, 23);
            dtpDateFound.TabIndex = 12;
            
            lblLocationFound.AutoSize = true;
            lblLocationFound.BackColor = Color.LightGray;
            lblLocationFound.Location = new Point(64, 211);
            lblLocationFound.Name = "lblLocationFound";
            lblLocationFound.Size = new Size(93, 15);
            lblLocationFound.TabIndex = 11;
            lblLocationFound.Text = "Location Found:";
             
            txtLocationFound.Location = new Point(359, 203);
            txtLocationFound.Name = "txtLocationFound";
            txtLocationFound.Size = new Size(166, 23);
            txtLocationFound.TabIndex = 10;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.BackColor = Color.LightGray;
            lblCategory.Location = new Point(64, 151);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(58, 15);
            lblCategory.TabIndex = 9;
            lblCategory.Text = "Category:";
            
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(359, 143);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(166, 23);
            cboCategory.TabIndex = 8;
             
            lblItemName.AutoSize = true;
            lblItemName.BackColor = Color.LightGray;
            lblItemName.Location = new Point(64, 91);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(69, 15);
            lblItemName.TabIndex = 7;
            lblItemName.Text = "Item Name:";
             
            txtItemName.Location = new Point(359, 91);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(166, 23);
            txtItemName.TabIndex = 6;
             
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(800, 529);
            Controls.Add(panel1);
            Controls.Add(lblRecordFoundItem);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "5";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblClaimNumber;
        private TextBox txtClaimNumber;
        private Label lblDescription;
        private TextBox txtDescription;
        private Button btnSave;
        private Button btnBack;
        private Label lblRecordFoundItem;
        private Panel panel1;
        private TextBox txtLocationFound;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Label lblItemName;
        private TextBox txtItemName;
        private Label lblDateFound;
        private DateTimePicker dtpDateFound;
        private Label lblLocationFound;
    }
}