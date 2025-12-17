using ContactManagementSystem.DataLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
namespace ContactManagementSystem.DataLayer.Services
{
    public class ContactRepository : IContactRepository
    {
        ContactManagementSystem_DBEntities db = new ContactManagementSystem_DBEntities();
        public ContactRepository(ContactManagementSystem_DBEntities context)
        {
            db=context;
        }
        public bool DeleteContact(Contact_Data contact)
        {
            try
            {
                db.Entry(contact).State = EntityState.Deleted;
                return true;

            }
            catch
            {
                return false;

            }
        }

        public bool DeleteContact(int contactId)
        {
            try
            {
                Contact_Data contact = db.Contact_Data.Find(contactId);
                if (contact == null) return false;
                db.Contact_Data.Remove(contact);
                return true;

            }
            catch {
                return false;
            }

        }

        public List<Contact_Data> GetAllContacts()
        {
            return db.Contact_Data.ToList();
        }

        public Contact_Data GetContactByID(int contactId)
        {
            return db.Contact_Data.Find(contactId);
        }

        public IEnumerable<Contact_Data> GetCustomersByFilter(string parametr)
        {
            return db.Contact_Data.Where(c => c.Name.Contains(parametr) || c.Phone_Number.Contains(parametr)||c.Family.Contains(parametr));
        }

   
        public bool InsertContact(Contact_Data contact)
        {
            try
            {
                db.Contact_Data.Add(contact);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool IsContactExist(string mobile, string email, int contactId = 0)
        {
            if (contactId != 0)
                return db.Contact_Data.Any(c => (c.Phone_Number == mobile && c.ID != contactId)
                                              || (c.Email == email && c.ID != contactId));
            return db.Contact_Data.Any(c => c.Phone_Number == mobile || c.Email == email);
        }



        public void Save()
        {
            throw new NotImplementedException();
        }

        public bool UpdateContact(Contact_Data contact)
        {
            var local = db.Set<Contact_Data>().Local.FirstOrDefault(f => f.ID == contact.ID);
            if (local != null)
            {
                db.Entry(local).State = EntityState.Detached;

            }

            db.Entry(contact).State = EntityState.Modified;
            return true;
        }
        
    }
}
