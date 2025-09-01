using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystemApp.Service2.DTOs
{
   public class EmployeeDTO
    {

        public int Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Tc { get; set; }

        public string Email { get; set; }

        public decimal Salary { get; set; }

        public int DepartmantId { get; set; }

        public int PositionId { get; set; }

        public  DateTime Hire { get; set; }

        public  string Phone { get; set; }
    }
}
