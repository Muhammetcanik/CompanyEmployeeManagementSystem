using ManagementSystemApp.Repo2.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystemApp.Repo2.UnitOfWorks
{
    public interface IUnitOfWork : IDisposable
    {
        IDepartmentRepo DepartmentRepo { get; }
        IEmployeeRepo EmployeeRepo { get; }
        IPositionRepo PositionRepo { get; }

        void SaveChanges();
    }
}
