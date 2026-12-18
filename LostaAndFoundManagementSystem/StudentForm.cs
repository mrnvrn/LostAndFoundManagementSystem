using LostAndFoundBusinessLogic;
using LostAndFoundData;

namespace LostAndFoundForms
{
    public partial class StudentForm : Form
    {
        private ItemLogic logic = new ItemLogic();

        public StudentForm()
        {
            InitializeComponent();

            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Items.AddRange(new object[] { "All", "Wallet", "ID", "Phone", "Keys", "Tumbler", "Bag", "Others" });
            cboCategory.SelectedIndex = 0;

            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "All", "Unclaimed", "Claimed" });
            cboStatus.SelectedIndex = 0;

            dgvItems.ReadOnly = true;
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.RowHeadersVisible = false;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.MultiSelect = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnSearch.Click += btnSearch_Click;
            btnBack.Click += btnBack_Click;

            PerformSearch();
        }

        private void PerformSearch()
        {
            var items = logic.SearchItems(txtKeyword.Text, cboCategory.Text, cboStatus.Text);

            dgvItems.DataSource = items
                .Select(i => new
                {
                    ClaimNo = i.ClaimNumber,
                    ItemName = i.ItemName,
                    Category = i.Category,
                    LocationFound = i.LocationFound,
                    DateFound = i.DateFound.ToShortDateString(),
                    Status = i.Status
                })
                .ToList();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Mga lumang handler mula sa Designer. Hayaan lang, hindi sila nakakasama.
        private void lblClaimNumber_Click(object sender, EventArgs e)
        {
        }

        private void txtClaimNumber_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblKeyword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}