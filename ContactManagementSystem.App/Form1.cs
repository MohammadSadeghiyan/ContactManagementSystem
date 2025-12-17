using ContactManagementSystem.App.AddOrEditContact;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ContactManagementSystem.Utility.Convertor;
namespace ContactManagementSystem.App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddContact_Click(object sender, EventArgs e)
        {
            AddOrEditContacts frm=new AddOrEditContacts();
            frm.ShowDialog();

        }

        private void btnEditContact_Click(object sender, EventArgs e)
        {
            ListOfEditableContacts frm=new ListOfEditableContacts();
            frm.ShowDialog();   
        }

        private void btnShowAllContacts_Click(object sender, EventArgs e)
        {
            ListOfEditableContacts frm=new ListOfEditableContacts();
            frm.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblDate.Text = dateConvertor.ToShamsi(DateTime.Now);
            lblTime.Text = DateTime.Now.ToString("HH:MM:ss");
        }
    }
}
