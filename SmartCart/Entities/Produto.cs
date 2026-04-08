using SmartCart.Entities.Auxiliares;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartCart.Entities;

public class Produto
{
    public int Id { get; set; }
    
    [MaxLength(150)]
    [Required]
    public string Nome { get; set; }

    [Required]
    public int CategoriaId { get; set; }

    [ForeignKey(nameof(CategoriaId))]
    public CategoriaAux Categoria { get; set; }

    [Required]
    public int UnidadeId { get; set; }
    
    [ForeignKey(nameof(UnidadeId))]
    public UnidadeAux UnidadePadrao { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Preco { get; set; }
}
