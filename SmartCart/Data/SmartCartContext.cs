using Microsoft.EntityFrameworkCore;
using SmartCart.Entities;
using SmartCart.Entities.Auxiliares;

namespace SmartCart.Data;

public class SmartCartContext : DbContext
{
    public SmartCartContext(DbContextOptions<SmartCartContext> options)
        : base(options)
    {
    }

    // Auxiliares
    public DbSet<CategoriaAux> CategoriaAux { get; set; }
    public DbSet<UnidadeAux> UnidadeAux { get; set; }

    // Principais
    public DbSet<Produto> Produto { get; set; }
    public DbSet<ListaCompra> ListaCompra { get; set; }
    public DbSet<ListaCompraItem> ListaCompraItem { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Conversão de Enums para string
        modelBuilder.Entity<ListaCompra>()
            .Property(x => x.Status)
            .HasConversion<string>();

        modelBuilder.Entity<ListaCompraItem>()
            .Property(x => x.Status)
            .HasConversion<string>();

        // -------------------------------------------------------------------
        // CONFIGURAÇÃO DE RELACIONAMENTOS E EXCLUSÃO (ON DELETE)
        // -------------------------------------------------------------------

        // Cascade: ListaCompra → ListaCompraItem
        modelBuilder.Entity<ListaCompraItem>()
            .HasOne(x => x.ListaCompra)
            .WithMany(x => x.Itens)
            .HasForeignKey(x => x.ListaCompraId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict: Produto → ListaCompraItem
        modelBuilder.Entity<ListaCompraItem>()
            .HasOne(x => x.Produto)
            .WithMany()
            .HasForeignKey(x => x.ProdutoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Restrict: CategoriaAux → ListaCompraItem
        modelBuilder.Entity<ListaCompraItem>()
            .HasOne(x => x.Categoria)
            .WithMany()
            .HasForeignKey(x => x.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Restrict: UnidadeAux → ListaCompraItem
        modelBuilder.Entity<ListaCompraItem>()
            .HasOne(x => x.Unidade)
            .WithMany()
            .HasForeignKey(x => x.UnidadeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Restrict: CategoriaAux → Produto
        modelBuilder.Entity<Produto>()
            .HasOne(x => x.Categoria)
            .WithMany()
            .HasForeignKey(x => x.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Restrict: UnidadeAux → Produto
        modelBuilder.Entity<Produto>()
            .HasOne(x => x.UnidadePadrao)
            .WithMany()
            .HasForeignKey(x => x.UnidadeId)
            .OnDelete(DeleteBehavior.Restrict);

        // -------------------------------------------------------------------
        // ÍNDICES DE PERFORMANCE E CONSTRAINTS ÚNICAS
        // -------------------------------------------------------------------

        modelBuilder.Entity<ListaCompraItem>()
            .HasIndex(x => x.ListaCompraId);

        modelBuilder.Entity<ListaCompraItem>()
            .HasIndex(x => x.ProdutoId);

        modelBuilder.Entity<Produto>()
            .HasIndex(x => x.CategoriaId);

        // Constraint: Evita o mesmo Produto 2x na mesma Lista
        modelBuilder.Entity<ListaCompraItem>()
            .HasIndex(x => new { x.ListaCompraId, x.ProdutoId })
            .IsUnique()
            .HasDatabaseName("IX_ListaCompraItem_UniqueListaProduto");
    }
}
