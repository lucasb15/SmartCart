namespace SmartCart.DTOs.ListaCompraItem;

public class ListaCompraItemResponse
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public string NomeProduto { get; set; }
    public string CategoriaProduto { get; set; }
    public string SiglaUnidade { get; set; }
    public decimal Quantidade { get; set; }
    public decimal PrecoUnitarioPrevisto { get; set; }
    public decimal? PrecoUnitarioPago { get; set; }
    public string StatusItem { get; set; }
    public bool Comprado { get; set; }  
}
