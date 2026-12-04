using Marten.Schema;

namespace Catalog.Api.Data;

public class CatalogInitialData : IInitialData
{
    public async Task Populate(IDocumentStore store, CancellationToken cancellation)
    {
        using var session = store.LightweightSession();

        if(await session.Query<Product>().AnyAsync()) return;

        //Marten Upsert will insert if the document doesn't exist, or update it if it does.
        session.Store<Product>(GetPreconfiguredProducts());
        await session.SaveChangesAsync();
    }

    private IEnumerable<Product> GetPreconfiguredProducts()
    {
        return new List<Product>
        {
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "IPhone 16 Pro",
                Description = "This is the latest iPhone model.",
                Price = 100.99M,
                ImageFile = "product-1.png",
                Category = new List<string>
                {
                    "Smartphones"
                }
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "IPhone 12",
                Description = "This is the latest iPhone model.",
                Price = 15.49m,
                ImageFile = "product-2.png",
                Category = new List<string>
                {
                    "Smartphones"
                }
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "IPhone 13",
                Description = "This is the latest iPhone model.",
                Price = 20.00m,
                ImageFile = "product-3.png",
                Category = new List<string>
                {
                    "Smartphones"
                }
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Google Pixel 6",
                Description = "This is the latest Google Pixel model.",
                Price = 25.00m,
                ImageFile = "product-4.png",
                Category = new List<string>
                {
                    "Smartphones"
                }
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Samsung Galaxy S21",
                Description = "This is the latest Samsung Galaxy model.",
                Price = 30.00m,
                ImageFile = "product-5.png",
                Category = new List<string>
                {
                    "Smartphones"
                }
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "OnePlus 9",
                Description = "This is the latest OnePlus model.",
                Price = 35.00m,
                ImageFile = "product-6.png",
                Category = new List<string>
                {
                    "Smartphones"
                }
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Sony Xperia 1 III",
                Description = "This is the latest Sony Xperia model.",
                Price = 40.00m,
                ImageFile = "product-7.png",
                Category = new List<string>
                {
                    "Smartphones"
                }
            }
        };
    }
}
