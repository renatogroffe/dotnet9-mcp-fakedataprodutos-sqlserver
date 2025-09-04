using LinqToDB.Mapping;

namespace Groffe.MsSql.FakeDataProdutos.McpServer.Models;

[Table("Produtos")]
public class Produto
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column]
    public string? CodigoBarras { get; set; }

    [Column]
    public string? Nome { get; set; }

    [Column]
    public decimal Preco { get; set; }
}