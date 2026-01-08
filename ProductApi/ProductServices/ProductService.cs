using System.Text.Json;
using Confluent.Kafka;
using Shared;

namespace ProductApi.ProductServices;

public class ProductService(IProducer<Null, string> producer) : IProductService
{
    public async Task AddProduct(Product product)
    {
        products.Add(product);

        var res = await producer.ProduceAsync(topic: "add-product",
            message: new Message<Null, string>
            {
                Value = JsonSerializer.Serialize((product))
            });

        if (res.Status != PersistenceStatus.Persisted)
        {
            var lastProduct = products.Last();
            products.Remove(lastProduct);
        }
    }

    public async Task DeleteProduct(int id)
    {
        products.Remove(products.FirstOrDefault(p => p.Id == id)!);

        await producer.ProduceAsync(topic: "delete-product",
            message: new Message<Null, string>
            {
                Value = id.ToString()
            });
    }

    private List<Product> products = [];
}