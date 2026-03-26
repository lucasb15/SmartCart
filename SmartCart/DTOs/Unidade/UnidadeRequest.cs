using System.ComponentModel.DataAnnotations;

namespace SmartCart.DTOs.Unidade;

public class UnidadeRequest
{
    [Required(ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Nome deve ter entre 1 e 50 caracteres.")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "O campo 'Abreviação' é obrigatório.")]
    [StringLength(10, MinimumLength = 1, ErrorMessage = "Abreviação deve ter entre 1 e 10 caracteres.")]
    public string Abreviacao { get; set; }
}
