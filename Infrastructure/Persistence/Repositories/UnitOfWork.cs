using DomainLayer.Contracts;
using DomainLayer.Models;
using Persistence.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repositories
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly MentaCareContext _dbContext;
        private readonly Dictionary<string, object> _repositories = new Dictionary<string, object>();
        public UnitOfWork(MentaCareContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            var typeName = typeof(TEntity).Name;

            if (_repositories.TryGetValue(typeName, out object? value))
            {
                return (IGenericRepository<TEntity>)value;
            }
            else
            {
                var repo = new GenericRepository<TEntity>(_dbContext);
                _repositories[typeName] = repo;
                return repo;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();

        }
    }
}
