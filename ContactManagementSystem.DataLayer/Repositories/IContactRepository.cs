using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManagementSystem.DataLayer.Repositories
{
    public interface IContactRepository
    {
        List<Contact_Data> GetAllContacts();
        Contact_Data GetContactByID(int contactId);
        bool InsertContact(Contact_Data contact);
        bool UpdateContact(Contact_Data contact);
        bool DeleteContact(Contact_Data contact);
        bool DeleteContact(int contactId);
        bool IsContactExist(string mobile, string email,int contactId);

        IEnumerable<Contact_Data> GetCustomersByFilter(string parametr);

        void Save();
    }
}
