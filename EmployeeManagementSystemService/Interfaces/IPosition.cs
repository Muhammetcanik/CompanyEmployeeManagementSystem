using ManagementSystemApp.Service2.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystemApp.Service2.Interfaces
{
   public interface IPosition
    {
        void Add(string title, decimal minsalary, decimal maxsalary);

        void Delete(int id);

        PositionDTO? GetById(int id);

        IEnumerable<PositionDTO>GetAllActive();

    }
}
