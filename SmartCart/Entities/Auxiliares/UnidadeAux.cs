using System.ComponentModel.DataAnnotations;

namespace SmartCart.Entities.Auxiliares;

public class UnidadeAux
{
    public int Id { get; set; }
    
    [MaxLength(50)]
    [Required]
    public string Nome { get; set; }

    [MaxLength(10)]
    [Required]
    public string Abreviacao { get; set; }
}