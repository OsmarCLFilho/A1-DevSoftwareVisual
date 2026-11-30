using Microsoft.EntityFrameworkCore;

namespace API.Models;

public class AppDataContext : DbContext
{
    public DbSet<Chamado> Chamados { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=OsmarCardosoLopesFilho.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Chamado>().HasData(
            new Chamado { Id = 1, Descricao = "Formatar computador", CriadoEm = DateTime.Now.AddDays(7), Status = "Aberto" },
            new Chamado { Id = 2, Descricao = "Trocar tinta da impressora", CriadoEm = DateTime.Now.AddDays(3), Status = "Aberto" },
            new Chamado { Id = 3, Descricao = "Trocar teclado", CriadoEm = DateTime.Now.AddDays(14), Status = "Aberto" }
        );
    }
}
