using ManagementSystemApp.Repo2.Concretes;
using ManagementSystemApp.Repo2.Interfaces;
using StockApp.Repo2.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystemApp.Repo2.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        private readonly Lazy<IDepartmentRepo> _departmentRepo;
        private readonly Lazy<IEmployeeRepo> _employeeRepo;
        private readonly Lazy<IPositionRepo> _positionRepo;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            
            _departmentRepo = new Lazy<IDepartmentRepo>(() => new DepartmentRepo(_context));
            _employeeRepo = new Lazy<IEmployeeRepo>(() => new EmployeeRepo(_context));
            _positionRepo = new Lazy<IPositionRepo>(() => new PositionRepo(_context));
        }

        public IDepartmentRepo DepartmentRepo => _departmentRepo.Value;

        public IEmployeeRepo EmployeeRepo => _employeeRepo.Value;


        public IPositionRepo PositionRepo => _positionRepo.Value;

        public void Dispose()
        {
            _context.Dispose();
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
