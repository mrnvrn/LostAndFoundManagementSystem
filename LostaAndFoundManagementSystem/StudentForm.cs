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
            btnCheck.Click += btnCheck_Click;
            btnBack.Click += btnBack_Click;
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            Item item = logic.CheckItem(txtClaimNumber.Text);

            if (item == null)
                lblResult.Text = "Item not found";
            else
                lblResult.Text = "Item found:" + item.Description;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblClaimNumber_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
