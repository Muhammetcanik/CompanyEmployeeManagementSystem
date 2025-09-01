using ManagementSystemApp.Service2.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystemApp.Service2.Interfaces
{
   public interface IDepartment
    {
        IEnumerable<DepartmentDTO> GetAll();
        IEnumerable<DepartmentDTO> GetAllActive();

       

        DepartmentDTO? GetById(int id);

        void Add(string name,string code);

        void Update(int id,string newName);

        void Delete(int id);

        



    }
}
