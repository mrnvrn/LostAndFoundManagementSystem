using LostAndFoundBusinessLogic;

namespace LostAndFoundForms
{
    public partial class AdminForm : Form
    {
        private ItemLogic logic = new ItemLogic();

        public AdminForm()
        {
            InitializeComponent();
            btnSave.Click += btnSave_Click;
            btnBack.Click += btnBack_Click;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (logic.RecordFoundItem(txtClaimNumber.Text, txtDescription.Text))
        { 
         
               MessageBox.Show("Item recorded successfully");
               txtClaimNumber.Clear();
               txtDescription.Clear();
            }
            else
            {
                MessageBox.Show("Failed to record item");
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
    }
}
