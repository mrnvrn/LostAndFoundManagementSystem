namespace LostAndFoundForms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            btnAdmin.Click += btnAdmin_Click;
            btnStudent.Click += btnStudent_Click;
            btnExit.Click += btnExit_Click;
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            this.Hide();
            new AdminLoginForm().ShowDialog();
            this.Show();
        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
            this.Hide();
            new StudentForm().ShowDialog();
            this.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
       
        }
    }
