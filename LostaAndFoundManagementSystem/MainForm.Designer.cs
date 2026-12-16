namespace LostAndFoundForms
{
    partial class MainForm : Form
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
            lblTitle = new Label();
            btnAdmin = new Button();
            btnStudent = new Button();
            btnExit = new Button();
            pnlCard = new Panel();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Sitka Small", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(213, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(546, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Lost and Found Management System";
            // 
            // btnAdmin
            // 
            btnAdmin.BackColor = Color.LightGray;
            btnAdmin.Font = new Font("Constantia", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAdmin.Location = new Point(82, 23);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(192, 43);
            btnAdmin.TabIndex = 1;
            btnAdmin.Text = "Admin / guard Login";
            btnAdmin.UseVisualStyleBackColor = false;
            // 
            // btnStudent
            // 
            btnStudent.BackColor = Color.LightGray;
            btnStudent.Font = new Font("Constantia", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnStudent.Location = new Point(82, 106);
            btnStudent.Name = "btnStudent";
            btnStudent.Size = new Size(192, 39);
            btnStudent.TabIndex = 2;
            btnStudent.Text = "Check My Item";
            btnStudent.UseVisualStyleBackColor = false;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.LightGray;
            btnExit.Font = new Font("Constantia", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(82, 186);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(192, 36);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // pnlCard
            // 
            pnlCard.Controls.Add(btnAdmin);
            pnlCard.Controls.Add(btnExit);
            pnlCard.Controls.Add(btnStudent);
            pnlCard.Location = new Point(317, 110);
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(20);
            pnlCard.Size = new Size(350, 260);
            pnlCard.TabIndex = 4;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(911, 510);
            Controls.Add(pnlCard);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lost And Found Management Sytem";
            pnlCard.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnAdmin;
        private Button btnStudent;
        private Button btnExit;
        private Panel pnlCard;
    }
}
