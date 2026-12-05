using Microsoft.EntityFrameworkCore;

namespace CatalogoProduto.Api.Models;

public class Produto /* Criando a nossa classe de produto */
{
    public int Id { get; set; } /* Criando uma classe com "int" porque esse e o tipo de dado para numero o "ID"  é o identificados do produto e ({ get; set; }: permite consultar e alterar o valor.) */
    public string Nome { get; set; } /* Utilizei o tipo de dado "string" porque ele é utilizado para textos e "nome" guardar o nome do produto */
    
    [Precision(18, 2)] /* Definindo a precisão do valor do produto com 18 dígitos no total e 2 dígitos decimais */
    public decimal Valor { get; set; } /* tipo de dado utilizado para números decimais, especialmente útil para valores monetários. */
    public string Categoria { get; set; } /* Guardar informações extras sobre o produto */
    public string ImagemUrl { get; set; } /* Usei "string" porque ele é utilizado para URLs e "imagem" guardar a imagem do produto */
    public int QuantidadeEstoque { get; set; }
}