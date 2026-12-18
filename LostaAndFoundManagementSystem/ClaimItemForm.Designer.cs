namespace LostAndFoundForms
{
    partial class ClaimItemForm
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
            label1 = new Label();
            label2 = new Label();
            txtClaimNumber = new TextBox();
            btnFind = new Button();
            lblLookupItem = new Label();
            grpLookup = new Panel();
            label3 = new Label();
            txtItemName = new TextBox();
            grpItemDetails = new Panel();
            txtStatus = new TextBox();
            lblStatus = new Label();
            txtDateFound = new TextBox();
            lblDateFound = new Label();
            lblItemDetails = new Label();
            chkVerified = new CheckBox();
            lblClaimantName = new Label();
            txtclaimantName = new TextBox();
            lblClaimantContact = new Label();
            txtClaimantContact = new TextBox();
            panel1 = new Panel();
            btnBack = new Button();
            btnConfirm = new Button();
            grpLookup.SuspendLayout();
            grpItemDetails.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Small", 20.25F, FontStyle.Bold);
            label1.Location = new Point(328, 33);
            label1.Name = "label1";
            label1.Size = new Size(307, 40);
            label1.TabIndex = 0;
            label1.Text = "Claim/ Release Item";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.LightGray;
            label2.Location = new Point(13, 63);
            label2.Name = "label2";
            label2.Size = new Size(88, 15);
            label2.TabIndex = 0;
            label2.Text = "Claim Number:";
            // 
            // txtClaimNumber
            // 
            txtClaimNumber.Location = new Point(13, 100);
            txtClaimNumber.Name = "txtClaimNumber";
            txtClaimNumber.Size = new Size(100, 23);
            txtClaimNumber.TabIndex = 1;
            // 
            // btnFind
            // 
            btnFind.BackColor = Color.LightGray;
            btnFind.Location = new Point(187, 100);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(75, 23);
            btnFind.TabIndex = 2;
            btnFind.Text = "Find";
            btnFind.UseVisualStyleBackColor = false;
            // 
            // lblLookupItem
            // 
            lblLookupItem.AutoSize = true;
            lblLookupItem.BackColor = SystemColors.Control;
            lblLookupItem.Font = new Font("Sitka Small", 10.15F, FontStyle.Bold);
            lblLookupItem.Location = new Point(13, 20);
            lblLookupItem.Name = "lblLookupItem";
            lblLookupItem.Size = new Size(102, 20);
            lblLookupItem.TabIndex = 3;
            lblLookupItem.Text = "Lookup Item";
            // 
            // grpLookup
            // 
            grpLookup.Controls.Add(lblLookupItem);
            grpLookup.Controls.Add(btnFind);
            grpLookup.Controls.Add(txtClaimNumber);
            grpLookup.Controls.Add(label2);
            grpLookup.Location = new Point(84, 110);
            grpLookup.Name = "grpLookup";
            grpLookup.Size = new Size(317, 214);
            grpLookup.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.LightGray;
            label3.Location = new Point(20, 66);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 0;
            label3.Text = "Item Name:";
            // 
            // txtItemName
            // 
            txtItemName.Location = new Point(200, 63);
            txtItemName.Name = "txtItemName";
            txtItemName.ReadOnly = true;
            txtItemName.Size = new Size(100, 23);
            txtItemName.TabIndex = 1;
            // 
            // grpItemDetails
            // 
            grpItemDetails.Controls.Add(txtStatus);
            grpItemDetails.Controls.Add(lblStatus);
            grpItemDetails.Controls.Add(txtDateFound);
            grpItemDetails.Controls.Add(lblDateFound);
            grpItemDetails.Controls.Add(lblItemDetails);
            grpItemDetails.Controls.Add(txtItemName);
            grpItemDetails.Controls.Add(label3);
            grpItemDetails.Location = new Point(570, 110);
            grpItemDetails.Name = "grpItemDetails";
            grpItemDetails.Size = new Size(325, 214);
            grpItemDetails.TabIndex = 3;
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(200, 142);
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.Size = new Size(100, 23);
            txtStatus.TabIndex = 6;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.LightGray;
            lblStatus.Location = new Point(27, 142);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(42, 15);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status:";
            // 
            // txtDateFound
            // 
            txtDateFound.Location = new Point(200, 101);
            txtDateFound.Name = "txtDateFound";
            txtDateFound.ReadOnly = true;
            txtDateFound.Size = new Size(100, 23);
            txtDateFound.TabIndex = 4;
            // 
            // lblDateFound
            // 
            lblDateFound.AutoSize = true;
            lblDateFound.BackColor = Color.LightGray;
            lblDateFound.Location = new Point(20, 100);
            lblDateFound.Name = "lblDateFound";
            lblDateFound.Size = new Size(71, 15);
            lblDateFound.TabIndex = 3;
            lblDateFound.Text = "Date Found:";
            // 
            // lblItemDetails
            // 
            lblItemDetails.AutoSize = true;
            lblItemDetails.Font = new Font("Sitka Small", 10.15F, FontStyle.Bold);
            lblItemDetails.Location = new Point(20, 20);
            lblItemDetails.Name = "lblItemDetails";
            lblItemDetails.Size = new Size(99, 20);
            lblItemDetails.TabIndex = 2;
            lblItemDetails.Text = "Item Details";
            // 
            // chkVerified
            // 
            chkVerified.AutoSize = true;
            chkVerified.Location = new Point(19, 18);
            chkVerified.Name = "chkVerified";
            chkVerified.Size = new Size(125, 19);
            chkVerified.TabIndex = 4;
            chkVerified.Text = "Ownership Verified";
            chkVerified.UseVisualStyleBackColor = true;
            // 
            // lblClaimantName
            // 
            lblClaimantName.AutoSize = true;
            lblClaimantName.BackColor = Color.LightGray;
            lblClaimantName.Location = new Point(19, 56);
            lblClaimantName.Name = "lblClaimantName";
            lblClaimantName.Size = new Size(93, 15);
            lblClaimantName.TabIndex = 5;
            lblClaimantName.Text = "Claimant Name:";
            // 
            // txtclaimantName
            // 
            txtclaimantName.Location = new Point(238, 48);
            txtclaimantName.Name = "txtclaimantName";
            txtclaimantName.Size = new Size(100, 23);
            txtclaimantName.TabIndex = 6;
            // 
            // lblClaimantContact
            // 
            lblClaimantContact.AutoSize = true;
            lblClaimantContact.BackColor = Color.LightGray;
            lblClaimantContact.Location = new Point(19, 100);
            lblClaimantContact.Name = "lblClaimantContact";
            lblClaimantContact.Size = new Size(146, 15);
            lblClaimantContact.TabIndex = 7;
            lblClaimantContact.Text = "ID Number / Contact No. :";
            // 
            // txtClaimantContact
            // 
            txtClaimantContact.Location = new Point(238, 92);
            txtClaimantContact.Name = "txtClaimantContact";
            txtClaimantContact.Size = new Size(100, 23);
            txtClaimantContact.TabIndex = 8;
            txtClaimantContact.TextChanged += txtClaimantContact_TextChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnConfirm);
            panel1.Controls.Add(chkVerified);
            panel1.Controls.Add(txtClaimantContact);
            panel1.Controls.Add(lblClaimantName);
            panel1.Controls.Add(txtclaimantName);
            panel1.Controls.Add(lblClaimantContact);
            panel1.Location = new Point(153, 370);
            panel1.Name = "panel1";
            panel1.Size = new Size(690, 187);
            panel1.TabIndex = 9;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.LightGray;
            btnBack.Location = new Point(554, 130);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 10;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.LightGray;
            btnConfirm.Location = new Point(431, 130);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(75, 23);
            btnConfirm.TabIndex = 9;
            btnConfirm.Text = "Confirm Claim";
            btnConfirm.UseVisualStyleBackColor = false;
            // 
            // ClaimItemForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(986, 582);
            Controls.Add(panel1);
            Controls.Add(grpItemDetails);
            Controls.Add(grpLookup);
            Controls.Add(label1);
            Name = "ClaimItemForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ClaimItemForm";
            TopMost = true;
            grpLookup.ResumeLayout(false);
            grpLookup.PerformLayout();
            grpItemDetails.ResumeLayout(false);
            grpItemDetails.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtClaimNumber;
        private Button btnFind;
        private Label lblLookupItem;
        private Panel grpLookup;
        private Label label3;
        private TextBox txtItemName;
        private Panel grpItemDetails;
        private Label lblStatus;
        private TextBox txtDateFound;
        private Label lblDateFound;
        private Label lblItemDetails;
        private TextBox txtStatus;
        private CheckBox chkVerified;
        private Label lblClaimantName;
        private TextBox txtclaimantName;
        private Label lblClaimantContact;
        private TextBox txtClaimantContact;
        private Panel panel1;
        private Button btnBack;
        private Button btnConfirm;
    }
}