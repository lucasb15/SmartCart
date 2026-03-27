using System.ComponentModel.DataAnnotations;

namespace SmartCart.DTOs.Produto;

public class ProdutoRequest
{
    [Required(ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [StringLength(150, MinimumLength = 1, ErrorMessage = "Nome deve ter entre 1 e 150 caracteres.")]
    public string Nome { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "O campo 'CategoriaId' deve ser maior que zero.")]
    [Required(ErrorMessage = "O campo 'CategoriaId' é obrigatório.")]
    public int CategoriaId { get; set; }
    [Required(ErrorMessage = "O campo 'UnidadeId' é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "O campo 'UnidadeId' deve ser maior que zero.")]
    public int UnidadeId { get; set; }
}