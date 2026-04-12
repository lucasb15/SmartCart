using SmartCart.DTOs.ListaCompraItem;
using SmartCart.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace SmartCart.DTOs.ListaCompra;

public class ListaCompraRequest
{
    [Required(ErrorMessage = "A descrição da lista é obrigatória.")]
    [MaxLength(100)]
    public string Descricao { get; set; }

    public List<ListaCompraItemRequest>? Itens { get; set; }
}
