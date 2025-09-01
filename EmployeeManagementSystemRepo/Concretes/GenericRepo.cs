using ManagementSystemApp.Repo2.Interfaces;
using Microsoft.EntityFrameworkCore;
using StockApp.Core2.BaseEntities;
using StockApp.Core2.Enums;
using StockApp.Repo2.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ManagementSystemApp.Repo2.Concretes
{
    public class GenericRepo<T> : IGenericRepo<T> where T : BaseEntity
    {

        protected readonly AppDbContext _context; // veri tabanına erişimi sağlar. Diğer repolarda ulaşmamız için protected yaptık.

        protected readonly DbSet<T> _dbSet;

        public GenericRepo(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>(); //Bu satır, hangi entity üzerinde çalışıyorsak onun DbSet’ini alır.
        }

        public bool Add(T entity)
        {
            _dbSet.Add(entity);
           return _context.SaveChanges() > 0 ? true : false;
        }

        public bool Delete(int id)
        {
            var entity = GetById(id, softDelete:false);
            _dbSet.Remove(entity);
            return _context.SaveChanges() > 0 ? true : false;
        }

        public IEnumerable<T> FindCondition(Expression<Func<T, bool>> predicate, bool softDelete = true)
        {
            IQueryable<T> query = _dbSet;
            if (softDelete)
            {
                query = query.Where(x => x.Status == EntityStatus.Active);

            }

            return query.Where(predicate).ToList();
        }

        public T? FirstOrDefault(Expression<Func<T, bool>> predicate, bool softDelete = true)
        {
            if (softDelete)
            {
                return _dbSet.Where(x => x.Status == EntityStatus.Active).FirstOrDefault(predicate);
            }

            return _dbSet.FirstOrDefault(predicate);
        }

        public IEnumerable<T> GetAll(bool softDelete = true)
        {
            IQueryable<T> query = _dbSet;
            if (softDelete)
                query = query.Where(x => x.Status == EntityStatus.Active);
            return query.ToList();
        }

        public T? GetById(int id, bool softDelete = true)
        {
            if (softDelete)
            {
                return _dbSet.FirstOrDefault(x => x.Id == id && x.Status == EntityStatus.Active);
            }
            else
            {
                return _dbSet.Find(id);
            }
        }

        public bool Update(T entity)
        {
            _dbSet.Update(entity);
            return _context.SaveChanges() > 0 ? true : false;

        }
    }
}
