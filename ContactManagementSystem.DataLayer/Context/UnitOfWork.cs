using ContactManagementSystem.DataLayer.Repositories;
using ContactManagementSystem.DataLayer.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManagementSystem.DataLayer.Context
{
    public class UnitOfWork : IDisposable
    {
        private ContactManagementSystem_DBEntities db = new ContactManagementSystem_DBEntities();
        private IContactRepository _contactRepository;

        public IContactRepository ContactRepository
        {
            get
            {
                if (_contactRepository == null)
                    _contactRepository = new ContactRepository(db);
                return _contactRepository;
            }
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Dispose()
        {
            db.Dispose();
        }
    }

}
