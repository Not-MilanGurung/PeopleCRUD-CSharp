using Forms.Middleware;
using Forms.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms
{
    public partial class EditForm : Form
    {
        private Person personOld;
        private DatabaseConnection connection;
        public EditForm(Person personOld)
        {
            InitializeComponent();
            this.personOld = personOld;
            this.connection = Program.Connection;
            this.Load += LoadData;
        }
        public void LoadData(object? sender, EventArgs e)
        {
            this.txtName.Text = personOld.Name;
            this.txtAddress.Text = personOld.Address;
            this.txtEmail.Text = personOld.Email;
            this.txtPhone.Text = personOld.Phone;
        }

        public void btnUpdate(object? sender, EventArgs e)
        {
            var confirmUpdate = MessageBox.Show("Do you want to update?", "Confirm Update",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmUpdate == DialogResult.Yes)
            {
                Person personNew = new Person()
                {
                    Name = this.txtName.Text,
                    Address = this.txtAddress.Text,
                    Email = this.txtEmail.Text,
                    Phone = this.txtPhone.Text,
                };
                if (this.connection.updatePerson(this.personOld.Email, personNew))
                {
                    MessageBox.Show("Data Updated", "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DataForm form = new DataForm();
                    form.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Could not update", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
            Program.DataForm.Show();
            Program.DataForm.RefreshData();
            this.Hide();
        }
    }
}
