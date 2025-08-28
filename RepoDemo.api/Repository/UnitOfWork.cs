// here in this class we are implementing the Unit of Work pattern with the help of
// a generic repository
// This class will coordinate the work of multiple repositories
// It will ensure that all changes are saved to the database in a single transaction
// This helps to maintain data integrity and consistency

using RepoDemo.Api.Data;
using RepoDemo.Api.Models;
using RepoDemo.Api.Repository.Interfaces;   // this will help us in accessing the IUnitOfWork interface

namespace RepoDemo.Api.Repository;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context; // this will help us in accessing the database context
    private IGenericRepository<Product>? _products; // this will help us in accessing the Product repository

    public UnitOfWork(AppDbContext context) // constructor to initialize the database context
    {
        _context = context;
    }

    public IGenericRepository<Product> Products => // this property will help us in accessing the Product repository
        _products ??= new GenericRepository<Product>(_context); // if the Product repository is null, then create a new instance of it

    public async Task<int> SaveChangesAsync() // this method will help us in saving changes to the database
    {
        return await _context.SaveChangesAsync(); // save changes to the database and return the number of affected rows
    }

    public void Dispose() // this method will help us in disposing the database context
    {
        _context.Dispose(); // dispose the database context
        GC.SuppressFinalize(this); // suppress finalization
    }
}