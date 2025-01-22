using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.KeeperFolder
{
    public class KeeperRepository : Repository<Keeper>, IKeeperRepository
    {
        public KeeperRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addKeeper(Keeper keeper)
        {
            dBContextManagement.Keepers.Add(keeper);
            dBContextManagement.SaveChanges();
        }

        public void deleteKeeper(int id)
        {
            dBContextManagement.Keepers.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override Keeper GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.KeeeperId == id);
        }

        public void updateKeeper(int id, string name, DateTime dateofBirth, string email, string phone, string comment)
        {
            var keeper = GetOne(id);
            keeper.Name = name;
            keeper.DateOfBirth = dateofBirth;
            keeper.Phone = phone;
            keeper.Email = email;
            keeper.Comment = comment;
            dBContextManagement.SaveChanges();
        }
    }
}
