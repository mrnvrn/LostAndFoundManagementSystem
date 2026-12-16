using LostAndFoundBussinessLogic;

namespace LostAndFoundForms
{
    public partial class AdminLoginForm : Form
    {
        private AuthenticationLogic auth = new AuthenticationLogic();

        public AdminLoginForm()
        {
            InitializeComponent();
            btnLogin.Click += btnLogin_Click;
            btnBack.Click += btnBack_Click;
        }

        private void txtAdminNumber_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (auth.IsAdminNumberCorrect(txtAdminNumber.Text))
            {
                this.Hide();
                new AdminForm().ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Wrong admin number");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}