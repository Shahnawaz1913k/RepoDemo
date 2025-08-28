using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

using RepoDemo.Api.Repository.Interfaces;
namespace RepoDemo.Api.Repository.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();  // Retrieve all entities
        Task<T?> GetByIdAsync(int id);       // Retrieve an entity by its ID
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate); // Find entities
        Task AddAsync(T entity);             // Add a new entity
        Task UpdateAsync(T entity);          // Update an existing entity
        Task DeleteByIdAsync(int id);       // Remove an entity
    }
}
