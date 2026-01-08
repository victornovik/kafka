using System.Text.Json;
using Confluent.Kafka;
using Shared;

namespace OrderApi.OrderServices;

public class OrderService(IConsumer<Null, string> consumer) : IOrderService
{
    public async Task StartConsumingService()
    {
        await Task.Delay(10);
        consumer.Subscribe([AddProductTopic, DeleteProductTopic]);

        while (true)
        {
            var resp = consumer.Consume();
            if (!string.IsNullOrEmpty(resp.Message.Value))
            {
                if (resp.Topic == AddProductTopic)
                {
                    var product = JsonSerializer.Deserialize<Product>(resp.Message.Value);
                    Products.Add(product!);
                }
                else if (resp.Topic == DeleteProductTopic)
                {
                    var id = int.Parse(resp.Message.Value);
                    Products.Remove(Products.FirstOrDefault(p => p.Id == id)!);
                }

                PrintProducts();
            }
        }
    }

    private void PrintProducts()
    {
        Console.Clear();
        foreach (var product in Products)
        {
            Console.WriteLine($"Id: {product.Id}, Name: {product.Name}, Price: {product.Price}");
        }
    }

    public void AddOrder(Order order) => Orders.Add(order);

    public List<Product> GetProducts() => Products;

    public List<OrderSummary> GetOrderSummary()
    {
        var summary = Orders.Join(Products,
            o => new { o.ProductId },
            p => new { ProductId = p.Id },
            (o, p) => new OrderSummary { OrderId = o.Id, OrderQty = o.Qty, ProductId = p.Id, ProductPrice = p.Price, ProductName = p.Name }
        );
        return summary.ToList();
    }

    public List<Product> Products { get; set; } = [];
    public List<Order> Orders { get; set; } = [];

    private const string AddProductTopic = "add-product";
    private const string DeleteProductTopic = "delete-product";
}