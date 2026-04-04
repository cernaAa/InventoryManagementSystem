#nullable disable
using System;

namespace InventoryManagementSystem.Models
{
    public class Product
    {
        public int ProductId { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int StockQuantity { get; private set; }
        public int LowStockThreshold { get; private set; }
        public int CategoryId { get; private set; }
        public int SupplierId { get; private set; }

        public Product(int id, string name, decimal price, int stock, int threshold, int categoryId, int supplierId)
        {
            ProductId = id;
            Name = name;
            Price = price;
            StockQuantity = stock;
            LowStockThreshold = threshold;
            CategoryId = categoryId;
            SupplierId = supplierId;
        }

        public void UpdateDetails(string newName, decimal newPrice)
        {
            Name = newName;
            Price = newPrice;
        }

        // Encapsulation secures the stock. It can only be changed via these methods.
        public void AddStock(int amount)
        {
            StockQuantity += amount;
        }

        public void DeductStock(int amount)
        {
            if (amount > StockQuantity)
                throw new Exception("Cannot deduct more than available stock!");
            StockQuantity -= amount;
        }
    }
}