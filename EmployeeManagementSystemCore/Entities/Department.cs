using StockApp.Core2.BaseEntities;
using StockApp.Core2.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core2.Entities
{
    public class Department : BaseEntity
    {
        private string _name;
        private string _code;

        public Department()
        {
                
        }
        public Department(string name, string code)
        {
            Name = name;
            Code = code;
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _name = value;
                }
                else
                {
                    throw new CoreValidationException("İsim boş geçilemez", nameof(Name));
                }

            }
        }
        public string? Description { get; set; }

        public string Code 
        {
            get { return _code; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _code = value;
                }
                else
                {
                    throw new CoreValidationException("Kodu boş bırakamazsınız", nameof(Code));
                }
            }  
        }

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();



    }
}
