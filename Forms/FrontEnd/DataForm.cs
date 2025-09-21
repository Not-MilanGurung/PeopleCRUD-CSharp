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
    public partial class DataForm : Form
    {
        private DatabaseConnection connection;
        public DataForm()
        {
            InitializeComponent();
            connection = Program.Connection;
            this.Load += LoadData;
        }

        public void LoadData(object? sender, EventArgs e)
        {
            RefreshData();
        }

        public void RefreshData()
        {
            this.dataGridView1.DataSource = null;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AutoGenerateColumns = true;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.DataSource = connection.getPeopleList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("No Rows Selected", "Select a Row",
                    MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }

            string selectedEmail = dataGridView1.CurrentRow.Cells["Email"].Value.ToString() ?? "Null";

            var confirmDelete = MessageBox.Show($"Do you want to delete {selectedEmail}?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmDelete == DialogResult.Yes)
            {
                connection.removePerson(selectedEmail);
            }
            RefreshData();
        }

        private void registerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Program.RegisterForm.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("No Rows Selected", "Select a Row",
                    MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }
            Person personSelected = new Person()
            {
                Name = dataGridView1.CurrentRow.Cells["Name"].Value.ToString() ?? "Null",
                Email = dataGridView1.CurrentRow.Cells["Email"].Value.ToString() ?? "Null",
                Address = dataGridView1.CurrentRow.Cells["Address"].Value.ToString() ?? "Null",
                Phone = dataGridView1.CurrentRow.Cells["Phone"].Value.ToString() ?? "Null"

            };
            EditForm editForm = new EditForm(personSelected);
            editForm.Show();
            this.Hide();
        }
    }
}
