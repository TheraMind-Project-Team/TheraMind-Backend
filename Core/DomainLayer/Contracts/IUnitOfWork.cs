using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainLayer.Contracts
{
  public interface IUnitOfWork
    {
        IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;// know who repo will be saved in unit of work

        Task<int> SaveChangesAsync();
    }
}
