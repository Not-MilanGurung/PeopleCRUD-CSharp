using Forms.Middleware;
using Forms.Model;

namespace Forms
{
    public partial class RegisterForm : Form
    {
        private DatabaseConnection connection;
        public RegisterForm()
        {
            InitializeComponent();
            connection = new DatabaseConnection();
            connection.connect();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Person person = new Person()
            {
                Name = this.txtName.Text,
                Address = this.txtAddress.Text,
                Email = this.txtEmail.Text,
                Phone = this.txtPhone.Text
            };

            if (connection.addPerson(person))
            {
                MessageBox.Show("Added personal info sucessfully", "Sucess",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Could not add info", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtName.Clear();
            this.txtAddress.Clear();
            this.txtEmail.Clear();
            this.txtPhone.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Program.DataForm.Show();
            Program.DataForm.RefreshData();
            this.Hide();
        }
    }
}
