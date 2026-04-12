using System.ComponentModel.DataAnnotations;

namespace SmartCart.DTOs.ListaCompraItem;

public class ListaCompraItemRequest
{
    [Required]
    public int ProdutoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
    public int Quantidade { get; set; }

    [Required]
    public decimal PrecoUnitarioPrevisto { get; set; }
}