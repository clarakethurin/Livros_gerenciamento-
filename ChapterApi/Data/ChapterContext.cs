using ChapterApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChapterApi.Data;

public class ChapterContext(DbContextOptions<ChapterContext> options) : DbContext(options)
{
    public DbSet<Livro> Livros => Set<Livro>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Livro>(e =>
        {
            e.ToTable("Livros");
            e.HasKey(x => x.Id);
            e.Property(x => x.Titulo).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("Usuarios");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Email).IsRequired().HasMaxLength(200);
            e.Property(x => x.SenhaHash).IsRequired().HasMaxLength(500);
            e.Property(x => x.Perfil).IsRequired().HasMaxLength(20);
        });
    }
}
