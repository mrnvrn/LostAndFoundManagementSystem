using LostAndFoundBusinessLogic;

namespace LostAndFoundForms
{
    public partial class AdminForm : Form
    {
        private ItemLogic logic = new ItemLogic();

        public AdminForm()
        {
            InitializeComponent();

            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Items.AddRange(new object[] { "Wallet", "ID", "Phone", "Keys", "Tumbler", "Bag", "Others" });
            cboCategory.SelectedIndex = 0;


            dtpDateFound.MaxDate = DateTime.Today;
            dtpDateFound.Value = DateTime.Today;

            txtClaimNumber.ReadOnly = true;
            ShowNextClaimNumber();

            btnSave.Click += btnSave_Click;
            btnBack.Click += btnBack_Click;
        }

        private void ShowNextClaimNumber()
        {
            txtClaimNumber.Text = logic.GetNextClaimNumber();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool saved = logic.RecordFoundItem(
                txtClaimNumber.Text,
                txtItemName.Text,
                cboCategory.Text,
                txtLocationFound.Text,
                dtpDateFound.Value,
                txtDescription.Text);

            if (saved)
            {
                MessageBox.Show("Item recorded. Claim number: " + txtClaimNumber.Text);
                txtItemName.Clear();
                txtLocationFound.Clear();
                txtDescription.Clear();
                cboCategory.SelectedIndex = 0;
                dtpDateFound.Value = DateTime.Today;
                ShowNextClaimNumber();
            }
            else
            {
                MessageBox.Show("Please fill in the item name, location, and description.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblClaimNumber_Click(object sender, EventArgs e)
        {
        }

        private void txtClaimNumber_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {

        }

        private void btnClaim_Click(object sender, EventArgs e)
        {
            new ClaimItemForm().ShowDialog();
        }
    }
}
