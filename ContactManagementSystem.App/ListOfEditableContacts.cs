using ContactManagementSystem.DataLayer.Context;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContactManagementSystem.App.AddOrEditContact
{
    public partial class ListOfEditableContacts : Form
    {
        public ListOfEditableContacts()
        {
            InitializeComponent();
        }

        private void frmListOfEditableContacts_Load(object sender, EventArgs e)
        {

            BindGrid();
        }
        void BindGrid()
        {
            using (UnitOfWork db = new UnitOfWork())
            {
                dgvContacts.DataSource = db.ContactRepository.GetAllContacts();
            }
        }
        private void dgvContacts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnNewContact_Click(object sender, EventArgs e)
        {
            AddOrEditContacts frm = new AddOrEditContacts();
      
            if (frm.ShowDialog() == DialogResult.OK)
            {
                BindGrid();
            }
        }

        private void btnEditContact_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow != null)
            {

                string name = dgvContacts.CurrentRow.Cells[1].Value.ToString();
                if (RtlMessageBox.Show($"آیا از ویرایش {name} مطمئن هستید؟ ", "توجه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int contactId = int.Parse(dgvContacts.CurrentRow.Cells[0].Value.ToString());
                    AddOrEditContacts frm = new AddOrEditContacts();
                    frm.contactId = contactId;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        BindGrid();
                    }

                }

            }
            else
            {
                RtlMessageBox.Show("لطفا شخصی را انتخاب کنید");
            }
        }

        private void btnDeleteContact_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow != null)
            {
                using (UnitOfWork db = new UnitOfWork())
                {
                    string name = dgvContacts.CurrentRow.Cells[1].Value.ToString();
                    if (RtlMessageBox.Show($"آیا از حذف {name} مطمئن هستید؟ ", "توجه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        int contactId = int.Parse(dgvContacts.CurrentRow.Cells[0].Value.ToString());
                        db.ContactRepository.DeleteContact(contactId);
                        db.Save();
                        BindGrid();
                    }
                }

            }
        }

        private void btnRefreshContact_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void txtSearchContact_TextChanged(object sender, EventArgs e)
        {
            using (UnitOfWork db = new UnitOfWork())
            {
                dgvContacts.DataSource = db.ContactRepository.GetCustomersByFilter(txtSearchContact.Text).ToList();
            }
        }
    }
}
