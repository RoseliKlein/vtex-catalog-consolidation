using CatalogConsolidation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatalogConsolidation.Infrastructure.Database;

public class CatalogContext(DbContextOptions<CatalogContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<SellerProduct> SellerProducts => Set<SellerProduct>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureProduct(modelBuilder);
        ConfigureSellerProduct(modelBuilder);
    }

    private static void ConfigureProduct(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Product");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).ValueGeneratedOnAdd();
            entity.Property(x => x.Name).IsRequired();
            entity.Property(x => x.Brand);
            entity.Property(x => x.Category);
            //entity.Property(x => x.ConsolidationKey);      //add para identificar duplicidade, não existe um SKU, GTIN, mas por ora nullable e not required...
            entity.Property(x => x.ConsolidationKey).IsRequired();      //add para identificar duplicidade, não existe um SKU, GTIN...

            entity.HasIndex(x => x.ConsolidationKey).IsUnique();    //criação de um index para garantir que não existam duplicidades no banco de dados

            //Usei EF Core Migrations para versionar a evolução do schema, mas a migration também considera a existência de dados legados. Como ConsolidationKey é um campo derivado,
            //primeiro adiciono a coluna, depois faço o backfill dos registros existentes e só então aplico a restrição de unicidade.
        });
    }

    private static void ConfigureSellerProduct(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SellerProduct>(entity =>
        {
            entity.ToTable("SellerProduct");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).ValueGeneratedOnAdd();
            entity.Property(x => x.SellerName).IsRequired();
            entity.Property(x => x.ProductId).IsRequired();
            entity.Property(x => x.SellerProductId).IsRequired();       //change to string - O arquivo de entrada utiliza GUID como identificador do produto do seller.
                                                                        //como a base original armazenava esse valor como INTEGER, alterada a coluna para TEXT para preservar o identificador original enviado pelo seller

            entity.HasIndex(x => new { x.SellerName, x.ProductId }).IsUnique();     //criação de um index para garantir que não existam duplicidades no banco de dados, garante idempotência

            entity.HasOne(x => x.Product).WithMany(x => x.SellerProducts).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        });
    }


    //Ao invés de colocar as configurações dentro do CatalogContext, poderia criar uma pasta:
    //Infrastructure
    //    Database
    //        Configurations
    //            ProductConfiguration.cs
    //            SellerProductConfiguration.cs
    //Cada classe implementando: IEntityTypeConfiguration<T>

    //Porque??
    //o CatalogContext fica com menos de 20 linhas;
    //cada entidade fica responsável por sua própria configuração;
    //uma prática comum em projetos.NET;
    //demonstra organização e separação de responsabilidades  
}
