
using System.Collections.Generic;
using System.Linq;
using Admin_and_Seller.Models;

namespace Admin_and_Seller.Services;

public class DemoDataService
{
    public List<Product> Products { get; } = new()
    {
        new() { Id = 1, Name = "Fresh Tomatoes", Category = "Vegetables", Price = 85, Unit = "kg", Stock = 24 },
        new() { Id = 2, Name = "Native Eggs", Category = "Poultry", Price = 12, Unit = "piece", Stock = 8 },
        new() { Id = 3, Name = "Fresh Carrots", Category = "Vegetables", Price = 95, Unit = "kg", Stock = 3 }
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

    public HashSet<string> ArchivedCategories { get; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, decimal> DeliveryRates { get; } = new()
    {
        { "Kalibo", 40 },
        { "New Washington", 50 },
        { "Altavas", 60 }
    };

    public HashSet<string> ArchivedDeliveryRates { get; } = new(StringComparer.OrdinalIgnoreCase);

    public int LowStock => Products.Count(product => !product.IsArchived && product.Stock <= 5);

    public void SaveProduct(Product product)
    {
        if (product.Id == 0)
        {
            product.Id = NextId(Products.Select(item => item.Id));
            Products.Add(product);
            return;
        }

        var existing = Products.Single(item => item.Id == product.Id);
        existing.Name = product.Name;
        existing.Category = product.Category;
        existing.Price = product.Price;
        existing.Unit = product.Unit;
        existing.Stock = product.Stock;
        existing.Photo = product.Photo;
    }

    public void ArchiveProduct(int id) => Products.Single(product => product.Id == id).IsArchived = true;

    public void RestoreProduct(int id)
    {
        var product = Products.Single(item => item.Id == id);
        ArchivedCategories.Remove(product.Category);
        product.IsArchived = false;
    }

    public void SaveSeller(Seller seller)
    {
        if (seller.Id == 0)
        {
            seller.Id = NextId(Sellers.Select(item => item.Id));
            Sellers.Add(seller);
            return;
        }

        var existing = Sellers.Single(item => item.Id == seller.Id);
        existing.FarmName = seller.FarmName;
        existing.Owner = seller.Owner;
        existing.Location = seller.Location;
        existing.Contact = seller.Contact;
        existing.Description = seller.Description;
        existing.Status = seller.Status;
    }

    public void ArchiveSeller(int id) => Sellers.Single(seller => seller.Id == id).IsArchived = true;
    public void RestoreSeller(int id) => Sellers.Single(seller => seller.Id == id).IsArchived = false;

    public void SaveBuyer(BuyerAccount buyer)
    {
        if (buyer.Id == 0)
        {
            buyer.Id = NextId(Buyers.Select(item => item.Id));
            Buyers.Add(buyer);
            return;
        }

        var existing = Buyers.Single(item => item.Id == buyer.Id);
        existing.Name = buyer.Name;
        existing.Email = buyer.Email;
        existing.Status = buyer.Status;
    }

    public void ArchiveBuyer(int id) => Buyers.Single(buyer => buyer.Id == id).IsArchived = true;
    public void RestoreBuyer(int id) => Buyers.Single(buyer => buyer.Id == id).IsArchived = false;

    public void RenameCategory(string oldName, string newName)
    {
        var index = Categories.FindIndex(category => category.Equals(oldName, StringComparison.OrdinalIgnoreCase));
        if (index < 0) throw new InvalidOperationException($"Category '{oldName}' was not found.");
        if (Categories.Any(category => category.Equals(newName, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Category '{newName}' already exists.");

        Categories[index] = newName;
        foreach (var product in Products.Where(product => product.Category.Equals(oldName, StringComparison.OrdinalIgnoreCase)))
            product.Category = newName;
        if (ArchivedCategories.Remove(oldName)) ArchivedCategories.Add(newName);
    }

    public void ArchiveCategory(string name)
    {
        if (Products.Any(product => !product.IsArchived && product.Category.Equals(name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Archive or move active product listings in this category first.");
        ArchivedCategories.Add(name);
    }

    public void RestoreCategory(string name) => ArchivedCategories.Remove(name);

    public void RenameDeliveryRate(string oldName, string newName, decimal fee)
    {
        if (!DeliveryRates.ContainsKey(oldName)) throw new InvalidOperationException($"Delivery rate '{oldName}' was not found.");
        if (!oldName.Equals(newName, StringComparison.OrdinalIgnoreCase) && DeliveryRates.Keys.Any(name => name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"A delivery rate for '{newName}' already exists.");

        var wasArchived = ArchivedDeliveryRates.Remove(oldName);
        if (!oldName.Equals(newName, StringComparison.OrdinalIgnoreCase)) DeliveryRates.Remove(oldName);
        DeliveryRates[newName] = fee;
        if (wasArchived) ArchivedDeliveryRates.Add(newName);
    }

    public void ArchiveDeliveryRate(string name) => ArchivedDeliveryRates.Add(name);
    public void RestoreDeliveryRate(string name) => ArchivedDeliveryRates.Remove(name);

    private static int NextId(IEnumerable<int> ids, int minimum = 0) => Math.Max(minimum, ids.DefaultIfEmpty(minimum).Max()) + 1;
}
