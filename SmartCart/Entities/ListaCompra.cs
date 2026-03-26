using SmartCart.Entities.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartCart.Entities;

public class ListaCompra
{
    public int Id { get; set; }
    
    [MaxLength(100)]
    [Required]
    public string Descricao { get; set; }
    public StatusLista Status { get; set; } = StatusLista.Aberta;

    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecoTotalPrevisto { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecoTotalFinal { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public virtual ICollection<ListaCompraItem> Itens { get; set; } = new List<ListaCompraItem>();
}
