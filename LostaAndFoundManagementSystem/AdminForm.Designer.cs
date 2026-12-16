namespace LostAndFoundForms
{
    partial class AdminForm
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
            lblClaimNumber = new Label();
            txtClaimNumber = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnSave = new Button();
            btnBack = new Button();
            lblRecordFoundItem = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblClaimNumber
            // 
            lblClaimNumber.AutoSize = true;
            lblClaimNumber.BackColor = Color.LightGray;
            lblClaimNumber.Font = new Font("Segoe UI", 10F);
            lblClaimNumber.Location = new Point(172, 25);
            lblClaimNumber.Name = "lblClaimNumber";
            lblClaimNumber.Size = new Size(97, 19);
            lblClaimNumber.TabIndex = 0;
            lblClaimNumber.Text = "Claim Number";
            lblClaimNumber.Click += lblClaimNumber_Click;
            // 
            // txtClaimNumber
            // 
            txtClaimNumber.Location = new Point(138, 59);
            txtClaimNumber.Name = "txtClaimNumber";
            txtClaimNumber.Size = new Size(166, 23);
            txtClaimNumber.TabIndex = 1;
            txtClaimNumber.TextChanged += txtClaimNumber_TextChanged;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.BackColor = Color.LightGray;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.Location = new Point(172, 109);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(113, 19);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Item Description:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(138, 148);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(166, 23);
            txtDescription.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.LightGray;
            btnSave.Font = new Font("Constantia", 9.75F, FontStyle.Italic);
            btnSave.Location = new Point(77, 189);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(73, 23);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.LightGray;
            btnBack.Font = new Font("Constantia", 9.75F, FontStyle.Italic);
            btnBack.Location = new Point(290, 189);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // lblRecordFoundItem
            // 
            lblRecordFoundItem.AutoSize = true;
            lblRecordFoundItem.Font = new Font("Sitka Small", 20.25F, FontStyle.Bold);
            lblRecordFoundItem.Location = new Point(272, 38);
            lblRecordFoundItem.Name = "lblRecordFoundItem";
            lblRecordFoundItem.Size = new Size(288, 40);
            lblRecordFoundItem.TabIndex = 6;
            lblRecordFoundItem.Text = "Record Found Item";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLightLight;
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(lblDescription);
            panel1.Controls.Add(txtDescription);
            panel1.Controls.Add(lblClaimNumber);
            panel1.Controls.Add(txtClaimNumber);
            panel1.Location = new Point(195, 122);
            panel1.Name = "panel1";
            panel1.Size = new Size(438, 243);
            panel1.TabIndex = 7;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(lblRecordFoundItem);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Record Found Item";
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
    }
}