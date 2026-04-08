using System.ComponentModel.DataAnnotations;

namespace SmartCart.Entities.Auxiliares;

public class CategoriaAux
{
    public int Id { get; set; }
    
    [MaxLength(50)]
    [Required]
    public string Nome { get; set; }

    [MaxLength(200)]
    public string Descricao { get; set; }
}
