namespace LostAndFoundForms
{
    partial class StudentForm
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
            Label lblCheckMyItem;
            lblClaimNumber = new Label();
            txtClaimNumber = new TextBox();
            btnCheck = new Button();
            btnBack = new Button();
            lblResult = new Label();
            panel1 = new Panel();
            lblCheckMyItem = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblCheckMyItem
            // 
            lblCheckMyItem.AutoSize = true;
            lblCheckMyItem.Font = new Font("Sitka Small", 20.25F, FontStyle.Bold);
            lblCheckMyItem.Location = new Point(311, 46);
            lblCheckMyItem.Name = "lblCheckMyItem";
            lblCheckMyItem.Size = new Size(229, 40);
            lblCheckMyItem.TabIndex = 5;
            lblCheckMyItem.Text = "Check My Item";
            // 
            // lblClaimNumber
            // 
            lblClaimNumber.AutoSize = true;
            lblClaimNumber.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClaimNumber.Location = new Point(335, 136);
            lblClaimNumber.Name = "lblClaimNumber";
            lblClaimNumber.Size = new Size(185, 21);
            lblClaimNumber.TabIndex = 0;
            lblClaimNumber.Text = "Enter your claim number:";
            lblClaimNumber.Click += lblClaimNumber_Click;
            // 
            // txtClaimNumber
            // 
            txtClaimNumber.Location = new Point(258, 182);
            txtClaimNumber.Name = "txtClaimNumber";
            txtClaimNumber.Size = new Size(339, 23);
            txtClaimNumber.TabIndex = 1;
            txtClaimNumber.TextChanged += textBox1_TextChanged;
            // 
            // btnCheck
            // 
            btnCheck.BackColor = Color.LightGray;
            btnCheck.Font = new Font("Constantia", 9.75F, FontStyle.Italic);
            btnCheck.Location = new Point(385, 251);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(75, 23);
            btnCheck.TabIndex = 2;
            btnCheck.Text = "Check";
            btnCheck.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.LightGray;
            btnBack.Font = new Font("Constantia", 9.75F, FontStyle.Italic);
            btnBack.Location = new Point(29, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.BackColor = Color.LightGray;
            lblResult.Font = new Font("Segoe UI", 12F);
            lblResult.Location = new Point(15, 15);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(170, 21);
            lblResult.TabIndex = 4;
            lblResult.Text = "Status will appear here:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(lblResult);
            panel1.Location = new Point(258, 316);
            panel1.Name = "panel1";
            panel1.Size = new Size(339, 98);
            panel1.TabIndex = 6;
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(lblCheckMyItem);
            Controls.Add(btnBack);
            Controls.Add(btnCheck);
            Controls.Add(txtClaimNumber);
            Controls.Add(lblClaimNumber);
            Name = "StudentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Check My Item";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblClaimNumber;
        private TextBox txtClaimNumber;
        private Button btnCheck;
        private Button btnBack;
        private Label lblResult;
        private Panel panel1;
    }
}