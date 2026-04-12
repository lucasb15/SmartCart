using System.ComponentModel.DataAnnotations;

namespace SmartCart.DTOs.ListaCompraItem;

public class PutListaCompraItem
{
    [Required]
    public bool Comprado { get; set; }

    [Required]
    [Range(1, 1000, ErrorMessage = "A quantidade deve ser maior que zero.")]
    public decimal Quantidade { get; set; }

    [Required]
    [Range(0.01, 10000.00, ErrorMessage = "O preço previsto deve ser maior que zero.")]
    public decimal PrecoUnitarioPrevisto { get; set; }

    // Nullable, pois o usuário pode estar apenas atualizando o planejamento e ainda não comprou
    [Range(0.01, 10000.00, ErrorMessage = "O preço pago deve ser maior que zero.")]
    public decimal? PrecoUnitarioPago { get; set; }
}