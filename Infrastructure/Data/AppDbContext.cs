using Microsoft.EntityFrameworkCore;
using RaizesDoNordesteAPI.Domain.Entities;

namespace RaizesDoNordeste.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Lembrar de adicionar toda vez que criar uma nova entidade para que o Entity F consiga mapear a entidade para o banco de dados
    // Não vou adicionar o onmodelCreating porque vou usar data annotations nas classes
    /// <summary>
    /// teste
    /// </summary>
    public DbSet<Cliente> Clientes => Set<Cliente>();

   
}