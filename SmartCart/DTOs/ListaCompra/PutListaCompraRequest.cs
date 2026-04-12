using SmartCart.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace SmartCart.DTOs.ListaCompra;

public class PutListaCompraRequest
{
    [Required(ErrorMessage = "A descrição da lista é obrigatória.")]
    [MaxLength(100)]
    public string Descricao { get; set; }

    [Required]
    public StatusLista Status { get; set; }
}