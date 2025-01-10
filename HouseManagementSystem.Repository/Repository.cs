using HouseManagementSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace HouseManagementSystem.Repository
{
    public abstract class Repository<T> : IRepository<T> where T : class
    {
        protected HouseManagementSystemContext dBContextManagement;

        public Repository(HouseManagementSystemContext managementDBContext)
        {
            this.dBContextManagement = managementDBContext;
        }
        public void Add(T item)
        {
            dBContextManagement.Set<T>().Add(item);
            dBContextManagement.SaveChanges();
        }

        public IQueryable<T> GetAll()
        {
            return dBContextManagement.Set<T>();
        }

        public abstract T GetOne(int id);

        public void Remove(int id)
        {
            dBContextManagement.Set<T>().Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }
    }
}
