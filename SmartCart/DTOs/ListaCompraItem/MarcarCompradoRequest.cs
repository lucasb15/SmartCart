using System.ComponentModel.DataAnnotations;

namespace SmartCart.DTOs.ListaCompraItem;

public record MarcarCompradoRequest(
    [Range(0.01, 10000.00, ErrorMessage = "O preço pago deve ser maior que zero.")]
    decimal PrecoPago, 
    
    [Range(0.01, 1000.00, ErrorMessage = "A quantidade deve ser maior que zero.")]
    decimal QuantidadeComprada
);