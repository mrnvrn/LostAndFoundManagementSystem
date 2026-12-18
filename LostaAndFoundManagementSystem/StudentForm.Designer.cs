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
            btnBack = new Button();
            txtKeyword = new TextBox();
            cboCategory = new ComboBox();
            cboStatus = new ComboBox();
            btnSearch = new Button();
            dgvItems = new DataGridView();
            lblKeyword = new Label();
            lblCategory = new Label();
            lblStatus = new Label();
            lblCheckMyItem = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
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
            // txtKeyword
            // 
            txtKeyword.Location = new Point(29, 160);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(100, 23);
            txtKeyword.TabIndex = 6;
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(214, 160);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(121, 23);
            cboCategory.TabIndex = 7;
            // 
            // cboStatus
            // 
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(437, 160);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(121, 23);
            cboStatus.TabIndex = 8;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.LightGray;
            btnSearch.Location = new Point(653, 155);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(96, 28);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // dgvItems
            // 
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Location = new Point(4, 214);
            dgvItems.Name = "dgvItems";
            dgvItems.Size = new Size(817, 224);
            dgvItems.TabIndex = 10;
            // 
            // lblKeyword
            // 
            lblKeyword.AutoSize = true;
            lblKeyword.BackColor = Color.LightGray;
            lblKeyword.Location = new Point(29, 126);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(56, 15);
            lblKeyword.TabIndex = 11;
            lblKeyword.Text = "Keyword:";
            lblKeyword.TextChanged += lblKeyword_TextChanged;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.BackColor = Color.LightGray;
            lblCategory.Location = new Point(214, 126);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(58, 15);
            lblCategory.TabIndex = 12;
            lblCategory.Text = "Category:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.LightGray;
            lblStatus.Location = new Point(437, 126);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(42, 15);
            lblStatus.TabIndex = 13;
            lblStatus.Text = "Status:";
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(833, 450);
            Controls.Add(lblStatus);
            Controls.Add(lblCategory);
            Controls.Add(lblKeyword);
            Controls.Add(dgvItems);
            Controls.Add(btnSearch);
            Controls.Add(cboStatus);
            Controls.Add(cboCategory);
            Controls.Add(txtKeyword);
            Controls.Add(lblCheckMyItem);
            Controls.Add(btnBack);
            Name = "StudentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Check My Item";
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnBack;
        private TextBox txtKeyword;
        private ComboBox cboCategory;
        private ComboBox cboStatus;
        private Button btnSearch;
        private DataGridView dgvItems;
        private Label lblKeyword;
        private Label lblCategory;
        private Label lblStatus;
    }
}