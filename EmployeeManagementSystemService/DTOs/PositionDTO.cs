using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystemApp.Service2.DTOs
{
   public class PositionDTO
    {
        public  int Id { get; set; }
        public  string Title { get; set; }

        public decimal MaxSalary { get; set; }

        public decimal MinSalary { get; set; }
    }
}
