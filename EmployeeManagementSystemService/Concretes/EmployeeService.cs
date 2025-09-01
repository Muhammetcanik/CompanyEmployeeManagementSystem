using ManagementSystemApp.Repo2.UnitOfWorks;
using ManagementSystemApp.Service2.DTOs;
using ManagementSystemApp.Service2.Interfaces;
using StockApp.Core2.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystemApp.Service2.Concretes
{
    public class EmployeeService : IEmployee
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void Add(string firstName, string lastName, string Tc, string email,decimal salary,int depatId,int posId, DateTime h,string phone)
        {
            var employee = new Employee(firstName, lastName, Tc, email, salary,depatId,posId,h,phone);
            bool result = _unitOfWork.EmployeeRepo.Add(employee);

            if (!result)
            {
                throw new Exception("Ekleme hatası oluştu");
            }
            _unitOfWork.SaveChanges();

        }

        public void Delete(int id)
        {
            bool result = _unitOfWork.EmployeeRepo.Delete(id);
            if (!result)
            {
                throw new Exception("silme işlemi gerçekleşemedi");
            }
            _unitOfWork.SaveChanges();
        }

        public IEnumerable<EmployeeDTO> GetAll()
        {
            var employee = _unitOfWork.EmployeeRepo.GetAll(softDelete: false);
            return employee.Select(e => new EmployeeDTO { Id = e.Id, FirstName = e.FirstName, LastName = e.LastName, Tc = e.Tc, Email = e.Email });
        }

        public IEnumerable<EmployeeDTO> GetAllActive()
        {
            var employee = _unitOfWork.EmployeeRepo.GetAll(softDelete: true);
            return employee.Select(e => new EmployeeDTO { Id = e.Id, FirstName = e.FirstName, LastName = e.LastName, Tc = e.Tc, Email = e.Email });
        }

        public void Update(int id, string newName)
        {
            var employee = _unitOfWork.EmployeeRepo.GetById(id);
            employee.FirstName = newName;
            bool result = _unitOfWork.EmployeeRepo.Update(employee);
            if (!result)
            {
                throw new Exception("Güncelleme işlemi başarısız oldu");
            }
        }

        public EmployeeDTO? GetById(int id)
        {
            var employee = _unitOfWork.EmployeeRepo.GetById(id);
            return new EmployeeDTO { Id = employee.Id, FirstName = employee.FirstName, LastName = employee.LastName, Tc = employee.Tc, Email = employee.Email };
        }

        
    }
}
