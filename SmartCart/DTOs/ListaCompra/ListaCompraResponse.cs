using SmartCart.DTOs.ListaCompraItem;
using SmartCart.Entities.Enums;

namespace SmartCart.DTOs.ListaCompra;

public class ListaCompraResponse
{
    public int Id { get; set; }
    public string Descricao { get; set; }
    public StatusLista Status { get; set; }
    public decimal ValorTotalPrevisto { get; set; }
    public decimal ValorTotalRealizado { get; set; }
    public DateTime DataCriacao { get; set; }

    public List<ListaCompraItemResponse>? Itens { get; set; }
}
