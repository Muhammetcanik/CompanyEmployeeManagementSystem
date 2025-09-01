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
    public class DepartmentService : IDepartment
    {
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void Add(string name, string code)
        {
            var department = new Department(name, code);
            bool result = _unitOfWork.DepartmentRepo.Add(department);
            if (!result)
            {
                throw new Exception("Ekleme hatası oluştu");
            }


        }

        public void Delete(int id)
        {
            bool result = _unitOfWork.DepartmentRepo.Delete(id);
            if (!result)
            {
                throw new Exception("silme işlemi gerçekleşemedi");
            }

        }

        public IEnumerable<DepartmentDTO> GetAll()
        {
            var department = _unitOfWork.DepartmentRepo.GetAll(softDelete: false);
            return department.Select(d => new DepartmentDTO { Id = d.Id, Name = d.Name, Code = d.Code });
        }

        public IEnumerable<DepartmentDTO> GetAllActive()
        {
            var department = _unitOfWork.DepartmentRepo.GetAll(softDelete: true);
            return department.Select(d => new DepartmentDTO { Id = d.Id, Name = d.Name, Code = d.Code });
        }



        public DepartmentDTO? GetById(int id)
        {
            var department = _unitOfWork.DepartmentRepo.GetById(id);
            return new DepartmentDTO { Id = department.Id, Name = department.Name, Code = department.Code };
        }



        public void Update(int id, string newName)
        {
            var department = _unitOfWork.DepartmentRepo.GetById(id);
            department.Name = newName;
            var result = _unitOfWork.DepartmentRepo.Update(department);
            if (!result)
            {
                throw new Exception("Güncelleme işlemi başarısız oldu");
            }
        }


    }
}
