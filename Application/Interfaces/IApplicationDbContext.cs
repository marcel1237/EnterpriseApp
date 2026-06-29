using Microsoft.EntityFrameworkCore;
using EnterpriseApp.Domain.Entities;

namespace EnterpriseApp.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}