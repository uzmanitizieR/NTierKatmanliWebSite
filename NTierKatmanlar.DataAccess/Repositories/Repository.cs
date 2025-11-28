using NTierKatmanlar.DataAccess.Context;
using NTierKatmanlar.Entities.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace NTierKatmanlar.DataAccess.Repositories
{
   


    public class Repository<T> : IRepository<T> where T : class
    {

        private readonly ApplicationDbContext _context;

        public Repository(ApplicationDbContext context)
        {

            _context = context;
            
        }
        public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
           await _context.Set<T>().AddAsync(entity, cancellationToken);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken)
        {
            return await _context.Set<T>().AnyAsync(predicate, cancellationToken);
        }

        public IQueryable<T> GetAll()
        {
            return _context.Set<T>().AsNoTracking().AsQueryable();
        }

        public async Task<T?> GetByIdAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken)
        {
            return await _context.Set<T>().Where(predicate).FirstOrDefaultAsync(cancellationToken);
        }

        public IQueryable<T> GetWhere(Expression<Func<T, bool>> predicate)
        {
            return _context.Set<T>().AsNoTracking().Where(predicate).AsQueryable();
        }

        public void Remove(T entity)
        {
           _context.Remove(entity);
        }

        public void Update(T entity)
        {
            _context.Update(entity);
        }
    }
}
