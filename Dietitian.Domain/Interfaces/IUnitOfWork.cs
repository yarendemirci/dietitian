using System;
using Dietitian.Domain;

namespace Dietitian.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<User> Users { get; }
        Task<bool> SaveAsync();
    }
} 