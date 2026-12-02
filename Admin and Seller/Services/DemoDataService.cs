
using System.Collections.Generic;
using System.Linq;
using Admin_and_Seller.Models;

namespace Admin_and_Seller.Services;

public class DemoDataService
{
    int nextId = 4;

    public List<Product> Products { get; } = new()
    {
        new() { Id = 1, Name = "Fresh Tomatoes", Category = "Vegetables", Price = 85, Unit = "kg", Stock = 24 },
        new() { Id = 2, Name = "Native Eggs", Category = "Poultry", Price = 12, Unit = "piece", Stock = 8 },
        new() { Id = 3, Name = "Fresh Carrots", Category = "Vegetables", Price = 95, Unit = "kg", Stock = 3 }
    };

    public List<Order> Orders { get; } = new()
    {
        new() { Id = 1001, Buyer = "Maria Santos", Item = "Fresh Tomatoes", Quantity = 2, Total = 170 },
        new() { Id = 1002, Buyer = "John Reyes", Item = "Native Eggs", Quantity = 12, Total = 144, Status = "Preparing", DeliveryStatus = "For pickup" },
        new() { Id = 1003, Buyer = "Ana Cruz", Item = "Fresh Carrots", Quantity = 1, Total = 95, Status = "Ready", DeliveryStatus = "On the way" }
    };

    public List<Seller> Sellers { get; } = new()
    {
        new() { Id = 1, FarmName = "Green Valley Farm", Owner = "Pedro Dela Cruz", Location = "New Washington, Aklan", Contact = "0917 000 0001", Description = "Fresh vegetables grown locally." },
        new() { Id = 2, FarmName = "Sunrise Poultry", Owner = "Liza Ramos", Location = "Kalibo, Aklan", Contact = "0917 000 0002", Description = "Farm fresh eggs and poultry products." }
    };

    public List<BuyerAccount> Buyers { get; } = new()
    {
        new() { Id = 1, Name = "Maria Santos", Email = "maria@example.com" },
        new() { Id = 2, Name = "John Reyes", Email = "john@example.com" },
        new() { Id = 3, Name = "Ana Cruz", Email = "ana@example.com", Status = "Suspended" }
    };

    public List<string> Categories { get; } = new()
    {
        "Vegetables", "Fruits", "Poultry", "Grains", "Other"
    };

    public Dictionary<string, decimal> DeliveryRates { get; } = new()
    {
        { "Kalibo", 40 },
        { "New Washington", 50 },
        { "Altavas", 60 }
    };

    public decimal Sales => Orders.Where(x => x.Status != "Rejected").Sum(x => x.Total);
    public int Pending => Orders.Count(x => x.Status == "Pending");
    public int LowStock => Products.Count(x => x.Stock <= 5);

    public void Save(Product p)
    {
        if (p.Id == 0)
        {
            p.Id = nextId++;
            Products.Add(p);
        }
        else
        {
            var x = Products.FirstOrDefault(y => y.Id == p.Id);

            if (x != null)
            {
                x.Name = p.Name;
                x.Category = p.Category;
                x.Price = p.Price;
                x.Unit = p.Unit;
                x.Stock = p.Stock;
                x.Photo = p.Photo;
            }
        }
    }

    public void RemoveProduct(int id) => Products.RemoveAll(x => x.Id == id);
}
