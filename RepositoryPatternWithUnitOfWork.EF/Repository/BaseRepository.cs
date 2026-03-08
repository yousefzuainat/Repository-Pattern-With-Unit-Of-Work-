using Microsoft.EntityFrameworkCore;
using RepositoryPatternWithUnitOfWork.Core.Const;
using RepositoryPatternWithUnitOfWork.Core.Interfaces;
using RepositoryPatternWithUnitOfWork.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace RepositoryPatternWithUnitOfWork.EF.Repository
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected ApplicationDbContext _context; //project EF the only place where we will interact with the database => (DBContext)

        public BaseRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public T GetById(int id) => _context.Set<T>().Find(id); //set<T>() => we will get the table of the entity that we want to work with it 


        public async Task<T> GetByIdAsync(int id) => await _context.Set<T>().FindAsync(id).AsTask(); //async version of GetById


        public IEnumerable<T> GetAll() => _context.Set<T>().ToList();


        public T Find(Expression<Func<T, bool>> match, string[] includes = null)            //includes = null  => optional parameter
        {
            IQueryable<T> query = _context.Set<T>();

            if (includes != null)
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }

            return query.SingleOrDefault(match);

        }


        public IEnumerable<T> FindAll(Expression<Func<T, bool>> match, string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>();
            if (includes != null)
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            return query.Where(match).ToList();

        }

        public IEnumerable<T> FindAll(Expression<Func<T, bool>> match, int take , int skip) //overload 
        {
            return _context.Set<T>().Where(match).Skip(skip).Take(take).ToList();
        }

        public IEnumerable<T> FindAll(Expression<Func<T, bool>> match, int? take, int? skip, Expression<Func<T, object>> orderBy = null, string OrderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>().Where(match);
            if (take.HasValue)
                query = query.Take(take.Value);
            if (skip.HasValue)
                query = query.Skip(skip.Value);
            if (orderBy != null)
            {
                if (OrderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(orderBy);
                else
                    query = query.OrderByDescending(orderBy);
            }

            return query.ToList();
        }

        public T Add(T entity)
        {
            _context.Set<T>().Add(entity);
            return entity;
        }


        public IEnumerable<T> AddRange(IEnumerable<T> entities)
        {
            _context.Set<T>().AddRange(entities);
            return entities;
        } 
    }
}
