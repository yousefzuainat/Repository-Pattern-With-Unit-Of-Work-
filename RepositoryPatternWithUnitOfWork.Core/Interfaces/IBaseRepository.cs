using RepositoryPatternWithUnitOfWork.Core.Const;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace RepositoryPatternWithUnitOfWork.Core.Interfaces
{
    public interface IBaseRepository<T> where T : class  // Generic repository interface <Author>, <Book>
    {
        T GetById(int id); //T return type because it can be Author or Book

        Task<T> GetByIdAsync(int id); //async version of GetById

        IEnumerable<T> GetAll();


        T Find(Expression<Func<T, bool>> match, string[] includes = null );

        IEnumerable<T> FindAll(Expression<Func<T, bool>> match, string[] includes = null);
        IEnumerable<T> FindAll(Expression<Func<T, bool>> match, int take , int skip);//overload

        IEnumerable<T> FindAll(Expression<Func<T, bool>> match, int? take, int? skip,Expression<Func<T,object>> orderBy=null , string OrderByDirection= OrderBy.Ascending); //overload 

        T Add(T entity);

        IEnumerable<T> AddRange (IEnumerable<T> entities); //AddRange method to add multiple entities at once
    }
}
