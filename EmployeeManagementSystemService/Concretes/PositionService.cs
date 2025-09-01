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
    public class PositionService : IPosition
    {
        private readonly IUnitOfWork _unitOfWork;

        public PositionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void Add(string title, decimal minsalary, decimal maxsalary)
        {
            var position = new Position(title, minsalary, maxsalary);   
            var result = _unitOfWork.PositionRepo.Add(position);

            if (!result)
            {
                throw new Exception("Ekleme hatası oluştu");
            }

            _unitOfWork.SaveChanges();
        }

        public void Delete(int id)
        {
            bool result = _unitOfWork.PositionRepo.Delete(id);
            if (!result)
            {
                throw new Exception("silme işlemi gerçekleşemedi");
            }
            _unitOfWork.SaveChanges();
        }

        public IEnumerable<PositionDTO> GetAllActive()
        {
           var positions = _unitOfWork.PositionRepo.GetAll(softDelete: true);
            return positions.Select(p => new PositionDTO { Id = p.Id, Title = p.Title, MinSalary = p.MinSalary, MaxSalary = p.MaxSalary });
        }

        public PositionDTO? GetById(int id)
        {
            var positions = _unitOfWork.PositionRepo.GetById(id);
            return new PositionDTO { Title = positions.Title, MinSalary = positions.MinSalary, MaxSalary = positions.MaxSalary };
        }
    }
}
