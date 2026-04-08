using System.ComponentModel.DataAnnotations;

namespace SmartCart.DTOs.Categoria;

public class CategoriaRequest
{
    [Required(ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Nome deve ter entre 1 e 50 caracteres.")]
    public string Nome { get; set; }

    [StringLength(200, ErrorMessage = "Descrição deve ter no máximo 200 caracteres.")]
    public string Descricao { get; set; }
}
