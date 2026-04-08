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

        // Mapeamento das Unidades de Medida mais comuns
        modelBuilder.Entity<UnidadeAux>().HasData(
            // Unidades de Contagem e Embalagem
            new UnidadeAux { Id = 1, Abreviacao = "UN", Nome = "Unidade" },
            new UnidadeAux { Id = 2, Abreviacao = "PC", Nome = "Pacote" },
            new UnidadeAux { Id = 3, Abreviacao = "CX", Nome = "Caixa" },
            new UnidadeAux { Id = 4, Abreviacao = "DZ", Nome = "Dúzia" },
            new UnidadeAux { Id = 5, Abreviacao = "BD", Nome = "Bandeja" },
            new UnidadeAux { Id = 6, Abreviacao = "LT", Nome = "Lata" }, // Evitando conflito com Litro (geralmente L ou LI), mas LT é comum para Lata em sistemas BR

            // Unidades de Peso (Massa)
            new UnidadeAux { Id = 7, Abreviacao = "KG", Nome = "Quilograma" },
            new UnidadeAux { Id = 8, Abreviacao = "GR", Nome = "Grama" }, // Essencial para fracionar itens menores

            // Unidades de Volume (Líquidos)
            new UnidadeAux { Id = 9, Abreviacao = "L", Nome = "Litro" }, // 'L' é o padrão universal para Litro
            new UnidadeAux { Id = 10, Abreviacao = "ML", Nome = "Mililitro" }
        );

        // Mapeamento dos Setores/Categorias do Mercado
        modelBuilder.Entity<CategoriaAux>().HasData(
            // Alimentos Frescos e Perecíveis
            new CategoriaAux { Id = 1, Nome = "Hortifruti", Descricao = "Frutas, legumes, tomates e verduras frescas" },
            new CategoriaAux { Id = 2, Nome = "Açougue", Descricao = "Cortes bovinos como patinho, aves, suínos e carnes para hambúrguer" },
            new CategoriaAux { Id = 3, Nome = "Frios e Laticínios", Descricao = "Queijos, embutidos, leites, manteigas e iogurtes" },
            new CategoriaAux { Id = 4, Nome = "Padaria e Confeitaria", Descricao = "Pães, bolos, doces e salgados" },
            new CategoriaAux { Id = 5, Nome = "Congelados", Descricao = "Pratos prontos, empanados, sorvetes e polpas" },

            // Alimentos Secos (Corredores Centrais)
            new CategoriaAux { Id = 6, Nome = "Mercearia Básica", Descricao = "Arroz, feijão, óleo, farinhas e massas" },
            new CategoriaAux { Id = 7, Nome = "Mercearia Doce", Descricao = "Biscoitos, chocolates, açúcares e sobremesas" },
            new CategoriaAux { Id = 8, Nome = "Molhos e Condimentos", Descricao = "Extratos, temperos, maionese e azeites" },

            // Bebidas
            new CategoriaAux { Id = 9, Nome = "Bebidas", Descricao = "Águas, sucos, refrigerantes e chás" },
            new CategoriaAux { Id = 10, Nome = "Bebidas Alcoólicas", Descricao = "Cervejas, vinhos e destilados" },

            // Casa e Cuidados
            new CategoriaAux { Id = 11, Nome = "Higiene Pessoal", Descricao = "Sabonetes, shampoos, desodorantes e cremes" },
            new CategoriaAux { Id = 12, Nome = "Limpeza", Descricao = "Detergentes, desinfetantes, sabão em pó e utilidades" },
            new CategoriaAux { Id = 13, Nome = "Pet Shop", Descricao = "Rações e itens para animais de estimação" }
        );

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
