using ManagementSystemApp.Service2.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystemApp.Service2.Interfaces
{
    public interface IEmployee
    {

        void Add(string firstName, string lastName, string Tc, string email,decimal salary,int depId,int posId, DateTime hire,string phone);
        void Update(int id, string newName);

        void Delete(int id);

        IEnumerable<EmployeeDTO> GetAll();

        IEnumerable<EmployeeDTO> GetAllActive();

        EmployeeDTO? GetById(int id);


    }
}
