using Microsoft.EntityFrameworkCore;
using SistemaDeLanchesAPI.Models;

namespace SistemaDeLanchesAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Lanche> Lanches => Set<Lanche>();

    public DbSet<Categoria> Categorias => Set<Categoria>();
}