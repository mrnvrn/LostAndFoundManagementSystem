namespace AdminLoginForms.cs
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblAdminNumber = new Label();
            txtAdminNumber = new TextBox();
            btnLogin = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblAdminNumber
            // 
            lblAdminNumber.AutoSize = true;
            lblAdminNumber.BackColor = SystemColors.Menu;
            lblAdminNumber.Font = new Font("Constantia", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAdminNumber.Location = new Point(267, 59);
            lblAdminNumber.Name = "lblAdminNumber";
            lblAdminNumber.Size = new Size(148, 19);
            lblAdminNumber.TabIndex = 0;
            lblAdminNumber.Text = "Enter admin number";
            // 
            // txtAdminNumber
            // 
            txtAdminNumber.Location = new Point(289, 119);
            txtAdminNumber.Name = "txtAdminNumber";
            txtAdminNumber.PasswordChar = '*';
            txtAdminNumber.Size = new Size(100, 23);
            txtAdminNumber.TabIndex = 1;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(289, 175);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(99, 23);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(289, 248);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnLogin);
            Controls.Add(txtAdminNumber);
            Controls.Add(lblAdminNumber);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAdminNumber;
        private TextBox txtAdminNumber;
        private Button btnLogin;
        private Button btnBack;
    }
}
