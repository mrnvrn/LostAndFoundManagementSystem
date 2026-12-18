namespace LostAndFoundForms
{
    partial class AdminLoginForm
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
            lblAdminNumber = new Label();
            txtAdminNumber = new TextBox();
            btnLogin = new Button();
            btnBack = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            
            lblAdminNumber.AutoSize = true;
            lblAdminNumber.BackColor = Color.LightGray;
            lblAdminNumber.Font = new Font("Constantia", 9.75F, FontStyle.Italic);
            lblAdminNumber.Location = new Point(190, 61);
            lblAdminNumber.Name = "lblAdminNumber";
            lblAdminNumber.Size = new Size(125, 15);
            lblAdminNumber.TabIndex = 0;
            lblAdminNumber.Text = "Enter admin number:";
            
            txtAdminNumber.Font = new Font("Constantia", 9.75F, FontStyle.Italic);
            txtAdminNumber.Location = new Point(165, 111);
            txtAdminNumber.Name = "txtAdminNumber";
            txtAdminNumber.PasswordChar = '*';
            txtAdminNumber.Size = new Size(181, 23);
            txtAdminNumber.TabIndex = 1;
            txtAdminNumber.TextChanged += txtAdminNumber_TextChanged;
             
            btnLogin.BackColor = Color.LightGray;
            btnLogin.Font = new Font("Constantia", 9.75F, FontStyle.Italic);
            btnLogin.Location = new Point(86, 174);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(147, 34);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
             
            btnBack.BackColor = Color.LightGray;
            btnBack.Font = new Font("Constantia", 9.75F, FontStyle.Italic);
            btnBack.Location = new Point(290, 176);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(153, 32);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
             
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblAdminNumber);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(txtAdminNumber);
            panel1.Controls.Add(btnLogin);
            panel1.Location = new Point(231, 82);
            panel1.Name = "panel1";
            panel1.Size = new Size(520, 265);
            panel1.TabIndex = 4;
            
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(911, 450);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "AdminLoginForm";
            Padding = new Padding(20, 23, 20, 23);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdminLoginForms";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblAdminNumber;
        private TextBox txtAdminNumber;
        private Button btnLogin;
        private Button btnBack;
        private Panel panel1;
    }
}