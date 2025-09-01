using ManagementSystemApp.Repo2.Interfaces;
using Microsoft.EntityFrameworkCore;
using StockApp.Core2.Entities;
using StockApp.Repo2.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystemApp.Repo2.Concretes
{
    public class DepartmentRepo : GenericRepo<Department>, IDepartmentRepo
    {
        public DepartmentRepo(AppDbContext context) : base(context)
        {
        }

        public IEnumerable<Department> GetDepartmentsWithEmployees()
        {
            return _context.Departments.Include(e => e.Employees).ToList();
        }
    }
}
