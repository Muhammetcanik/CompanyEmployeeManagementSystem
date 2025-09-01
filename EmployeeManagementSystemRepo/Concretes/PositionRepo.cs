using ManagementSystemApp.Repo2.Interfaces;
using StockApp.Core2.Entities;
using StockApp.Core2.Enums;
using StockApp.Repo2.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystemApp.Repo2.Concretes
{
    public class PositionRepo : GenericRepo<Position>, IPositionRepo
    {
        public PositionRepo(AppDbContext context) : base(context)
        {
        }

        public Position? GetByName(string name)
        {
            return _dbSet.FirstOrDefault(p => p.Title == name && p.Status == EntityStatus.Active);
        }
    }
}
