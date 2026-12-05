using CatalogoProduto.Api.Models;
using Microsoft.EntityFrameworkCore;
public class CatalogoContext : DbContext
{
    public CatalogoContext(DbContextOptions<CatalogoContext> options) : base(options)
    {
    }

    public DbSet<Produto> Produtos { get; set; } /* Criando uma propriedade do tipo DbSet para representar a coleção de produtos no banco de dados. */
}