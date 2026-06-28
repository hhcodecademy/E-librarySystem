using E_librarySystem.DAL.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace E_librarySystem.DAL.Data;

public class ELibDbContext : IdentityDbContext
{
    public ELibDbContext(DbContextOptions<ELibDbContext> options) : base(options)
    {

    }

    public DbSet<Employee> Employees { get; set; }
}
