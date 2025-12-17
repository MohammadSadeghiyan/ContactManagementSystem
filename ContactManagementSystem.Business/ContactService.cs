using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContactManagementSystem.DataLayer;
using ContactManagementSystem.DataLayer.Context;
namespace ContactManagementSystem.Business
{
    public class ContactService
    {
        private UnitOfWork db = new UnitOfWork();

        public bool AddContact(Contact_Data contact, out string errorMessage)
        {
            if (db.ContactRepository.IsContactExist(contact.Phone_Number, contact.Email, 0))
            {
                errorMessage = "شماره تلفن یا ایمیل تکراری است";
                return false;
            }

            db.ContactRepository.InsertContact(contact);
            db.Save();
            errorMessage = null;
            return true;
        }

        public bool UpdateContact(Contact_Data contact, out string errorMessage)
        {
            if (db.ContactRepository.IsContactExist(contact.Phone_Number, contact.Email, contact.ID))
            {
                errorMessage = "شماره تلفن یا ایمیل تکراری است";
                return false;
            }

            db.ContactRepository.UpdateContact(contact);
            db.Save();
            errorMessage = null;
            return true;
        }

      
    }

}
