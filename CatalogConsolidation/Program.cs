using CatalogConsolidation.Application.Interfaces;
using CatalogConsolidation.Application.Services;
using CatalogConsolidation.Infrastructure.Database;
using CatalogConsolidation.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

//criar o Host
var builder = Host.CreateApplicationBuilder(args);

//registrar o DbContext
var connectionString = builder.Configuration.GetConnectionString("CatalogDatabase");
builder.Services.AddDbContext<CatalogContext>(options => options.UseSqlite(connectionString));

builder.Services.AddScoped<IJsonReader, JsonReader>();
builder.Services.AddScoped<IProductNormalizer, ProductNormalizer>();
builder.Services.AddScoped<ProductConsolidationKeyGenerator>();
//builder.Services.AddScoped<ProductConsolidationBackfillService>();    //temporariamente - backfill
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ISellerProductRepository, SellerProductRepository>();
builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddScoped<ICatalogImporter, CatalogImporter>();

//monta o container de serviços e cria o host
var app = builder.Build();

//criar um escopo para resolver o DbContext
using var scope = app.Services.CreateScope();

//temporariamente - backfill
//var backfillService = scope.ServiceProvider.GetRequiredService<ProductConsolidationBackfillService>();
//await backfillService.ExecuteAsync();
//Console.WriteLine("Product consolidation keys generated successfully.");

var importer = scope.ServiceProvider.GetRequiredService<ICatalogImporter>();

await importer.ImportAsync(Path.Combine("Input", "ProductEntry.json"));

Console.WriteLine("Catalog import completed successfully.");

//testes de leitura do arquivo JSON
//var jsonReader = scope.ServiceProvider.GetRequiredService<IJsonReader>();
//var products = await jsonReader.ReadAsync(Path.Combine("Input", "ProductEntry.json"));
//Console.WriteLine($"Products loaded: {products.Count}");

//obter uma instância do DbContext para usar
//var context = scope.ServiceProvider.GetRequiredService<CatalogContext>();
//verificar se o banco de dados está acessível
//Console.WriteLine($"Connected: {context.Database.CanConnect()}");
//Console.WriteLine($"Products: {context.Products.Count()}");
//Console.WriteLine($"SellerProducts: {context.SellerProducts.Count()}");
//Console.WriteLine("Application started.");
