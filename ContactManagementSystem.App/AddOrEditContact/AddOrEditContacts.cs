using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ContactManagementSystem.DataLayer;
using ContactManagementSystem.DataLayer.Context;
using ContactManagementSystem.DataLayer.Services;
using ContactManagementSystem.Utility;
using ContactManagementSystem.Business;
namespace ContactManagementSystem.App.AddOrEditContact
{
    public partial class AddOrEditContacts : Form
    {
        private ContactService service = new ContactService();

        UnitOfWork db = new UnitOfWork();

        public int contactId = 0;
        public AddOrEditContacts()
        {
            InitializeComponent();
        }   

 

        private void AddContacts_Load(object sender, EventArgs e)
        {
            if (contactId != 0)
            {
                this.Text = "ویرایش شخص";
                btnSave.Text = "ویرایش";
                var contact = db.ContactRepository.GetContactByID(contactId);
                txtName.Text = contact.Name;
                txtEmail.Text = contact.Phone_Number;
                txtMobile.Text = contact.Email;
                txtFamily.Text = contact.Family;


            }
            else this.Text = "افزودن شخص";
        
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Contact_Data contact = new Contact_Data()
            {
                ID = contactId,
                Name = txtName.Text,
                Family = txtFamily.Text,
                Email = txtEmail.Text,
                Phone_Number = txtMobile.Text
            };

            bool result;
            string errorMessage;

            if (contactId == 0)
                result = service.AddContact(contact, out errorMessage);
            else
                result = service.UpdateContact(contact, out errorMessage);

            if (!result)
                RtlMessageBox.Show(errorMessage);
            else
                if (contactId !=0)
                RtlMessageBox.Show("کاربر با موفقیت ویرایش شد");
                else
                RtlMessageBox.Show("کاربر با موفقیت ثبت نام شد");

            DialogResult = DialogResult.OK;
            
        }


        private void txtMobile_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
