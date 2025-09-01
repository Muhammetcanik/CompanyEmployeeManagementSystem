using StockApp.Core2.BaseEntities;
using StockApp.Core2.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core2.Entities
{
   public class Position : BaseEntity
    {

        private string _title;
        private decimal _minSalary;
        private decimal _maxSalary;

        public Position()
        {
                
        }
        public Position(string title,decimal minsalary,decimal maxsalary)
        {
            Title = title;
            MinSalary = minsalary;
            MaxSalary = maxsalary;

        }
        public string Title
        {
            get { return _title; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _title = value;
                }
                else
                {
                    throw new CoreValidationException("Boş Geçilemez", nameof(Title));
                }
            }
        }

        public decimal MinSalary 
        {
            get { return _minSalary;}
            set
            {
                if (value>=2200)
                {
                    _minSalary = value;
                }
                else
                {
                    throw new CoreValidationException("Minimum ücret 2200 TL den az olamaz", nameof(MinSalary));
                }
            }
        }

        public decimal MaxSalary
        {
            get { return _maxSalary;}
            set
            {
                if (value>=2200 && value<=120000)
                {
                    _maxSalary = value;
                }
                else
                {
                    throw new CoreValidationException("Çalışanın maaşı 2.200 - 120.000 TL arasında olmalıdır.", nameof(MaxSalary));
                }
            }
        }

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();




    }
}
