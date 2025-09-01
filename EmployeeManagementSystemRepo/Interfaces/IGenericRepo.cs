using StockApp.Core2.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystemApp.Repo2.Interfaces
{
    public interface IGenericRepo<T> where T : BaseEntity
    {
        IEnumerable<T> GetAll(bool softDelete=true);

        T? GetById(int id, bool softDelete = true);

        //Sorgu için oluşturdum.
        IEnumerable<T> FindCondition(Expression<Func<T, bool>> predicate, bool softDelete = true);

        //Sorgu için oluşturdum.
        T? FirstOrDefault(Expression<Func<T, bool>> predicate, bool softDelete = true);

        bool Add(T entity);
        bool Update(T entity);

        bool Delete(int id);


    }
}
