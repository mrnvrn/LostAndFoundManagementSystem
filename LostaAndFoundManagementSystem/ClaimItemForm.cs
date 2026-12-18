using LostAndFoundBusinessLogic;
using LostAndFoundData;

namespace LostAndFoundForms
{
    public partial class ClaimItemForm : Form
    {
        private ItemLogic logic = new ItemLogic();

        public ClaimItemForm()
        {
            InitializeComponent();

            txtItemName.ReadOnly = true;
            txtDateFound.ReadOnly = true;
            txtStatus.ReadOnly = true;

            btnFind.Click += btnFind_Click;
            btnConfirm.Click += btnConfirm_Click;
            btnBack.Click += btnBack_Click;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            Item item = logic.CheckItem(txtClaimNumber.Text);

            if (item == null)
            {
                ClearItemInfo();
                MessageBox.Show("No item found for that claim number.");
                return;
            }

            txtItemName.Text = item.ItemName;
            txtDateFound.Text = item.DateFound.ToShortDateString();
            txtStatus.Text = item.Status;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            string error = logic.ClaimItem(
                txtClaimNumber.Text,
                txtclaimantName.Text,
                txtClaimantContact.Text,
                chkVerified.Checked,
                "Admin");

            if (error != null)
            {
                MessageBox.Show(error);
                return;
            }

            MessageBox.Show("Item released. Status is now Claimed.");
            ClearAll();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearItemInfo()
        {
            txtItemName.Clear();
            txtDateFound.Clear();
            txtStatus.Clear();
        }

        private void ClearAll()
        {
            txtClaimNumber.Clear();
            ClearItemInfo();
            txtclaimantName.Clear();
            txtClaimantContact.Clear();
            chkVerified.Checked = false;
        }

        private void txtClaimNumber_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtClaimantName_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtClaimantContact_TextChanged(object sender, EventArgs e)
        {
        }
    }
}