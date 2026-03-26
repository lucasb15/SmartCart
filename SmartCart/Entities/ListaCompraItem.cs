using SmartCart.Entities.Auxiliares;
using SmartCart.Entities.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartCart.Entities;

public class ListaCompraItem
{
    public int Id { get; set; }

    [Required]
    public int ListaCompraId { get; set; }

    [ForeignKey(nameof(ListaCompraId))]
    public ListaCompra ListaCompra { get; set; }

    [Required]
    public int ProdutoId { get; set; }

    [ForeignKey(nameof(ProdutoId))]
    public Produto Produto { get; set; }

    [Required]
    [MaxLength(150)]
    public string NomeProduto { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Quantidade { get; set; }

    [Required]
    public int UnidadeId { get; set; }

    [ForeignKey(nameof(UnidadeId))]
    public UnidadeAux Unidade { get; set; }

    [Required]
    public int CategoriaId { get; set; }

    [ForeignKey(nameof(CategoriaId))]
    public CategoriaAux Categoria { get; set; }
    public StatusItem Status { get; set; } = StatusItem.Pendente;
    public bool Comprado { get; set; } = false;

    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecoUnitarioPrevisto { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? PrecoUnitarioPago { get; set; }

    public DateTime DataAdicionado { get; set; } = DateTime.UtcNow;
    public DateTime? DataCompra { get; set; }
}
