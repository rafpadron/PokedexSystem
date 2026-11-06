using Microsoft.EntityFrameworkCore;
using PokedexApi.Modelos;

namespace PokedexApi.Dados;

public class PokedexContext : DbContext
{
    public PokedexContext(DbContextOptions<PokedexContext> options) : base(options) { }

    public DbSet<Treinador> Treinadores => Set<Treinador>();
    public DbSet<Pokemon> Pokemons => Set<Pokemon>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Relacionamento 1:N (Treinador -> Pokémon). Restrict: a exclusão é tratada no Service.
        modelBuilder.Entity<Treinador>()
            .HasMany(t => t.Pokemons)
            .WithOne(p => p.Treinador)
            .HasForeignKey(p => p.TreinadorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Login)
            .IsUnique();
    }
}
