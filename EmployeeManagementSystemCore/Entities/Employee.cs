using StockApp.Core2.BaseEntities;
using StockApp.Core2.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core2.Entities
{
    public class Employee : BaseEntity
    {
        private string _tc;
        private string _phone;
        private string _firstName;
        private string _lastName;
        private string _email;

        private DateTime _hireDate;
        private decimal _salary;

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public int PositionId { get; set; }

        public Position Position { get; set; }

        public Employee()
        {
                
        }
        public Employee(string firstName,string lastName,string tc,string email,decimal salary,int depId,int posId, DateTime h,string phone)
        {
            FirstName = firstName;
            LastName = lastName;
            Tc = tc;
            Email = email;
            Salary = salary;

            DepartmentId = depId;
            PositionId = posId;
            HireDate = DateTime.Now.AddDays(1);
            Phone = phone;

        }
        public string FirstName 
        {
            get { return _firstName; }
            set { _firstName = value; }
        
        }

        public string LastName 
        {
            get { return _lastName; }
            set {  _lastName = value; }
        }

        public string Email 
        {
            get { return _email; }
            set {  _email = value; }
        }

        public string Tc
        {
            get { return _tc; }
            set
            {
                if (value.ToString().Length == 11)
                {
                    _tc = value;

                }


                else
                {
                    throw new CoreValidationException("TC kimlik no 11 handen fazla olamaz", nameof(Tc));
                }


            }

        }

        public string Phone 
        {
            get { return _phone; }
            set
            {
                if (value.ToString().Length==11)
                {
                    _phone = value;
                }
                else
                {
                    throw new CoreValidationException("Telefon numarası 11 rakamdan az ve ya fazla olamaz",nameof(Phone));
                }
            } 
        }

        public decimal Salary
        {
            get { return _salary; }
            set
            {
                if (value >= 22000)
                {
                    _salary = value;
                }
                else
                {
                    throw new CoreValidationException("Çalışanın maaşı asgari ücretten düşük olamaz", nameof(_salary));
                }


            }
        }

        public DateTime HireDate 
        {
            get { return _hireDate; }
            set
            {
                if (value>DateTime.Now)
                {
                    _hireDate = value;
                }
                else
                {
                    throw new CoreValidationException("Geçmiş tarihte işe alım yapılamaz.",nameof(_hireDate));
                }
            }
        
        }

    }
}
