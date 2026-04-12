namespace SmartCart.DTOs.Produto;

public class ProdutoResponse
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public CategoriaResumo Categoria { get; set; }
    public UnidadeResumo Unidade { get; set; }

    public decimal Preco { get; set; } = 0;
}

// Classes auxiliares (podem ficar no mesmo arquivo para organização)
public class CategoriaResumo
{
    public int Id { get; set; }
    public string Nome { get; set; }
}

public class UnidadeResumo
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Abreviacao { get; set; }
}