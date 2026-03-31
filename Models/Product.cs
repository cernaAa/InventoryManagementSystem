using System;

namespace InventoryManagementSystem.Models
{
    public class Product
    {
        public int ProductId { get; private set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; private set; }
        public int LowStockThreshold { get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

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

        // I put the stock logic inside the Product class to keep the data safe (Encapsulation)
        public void AddStock(int amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be greater than zero.");
            StockQuantity += amount;
        }

        public void DeductStock(int amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be greater than zero.");
            // I prevent the stock from going below zero
            if (StockQuantity < amount) throw new InvalidOperationException("Insufficient stock to deduct!");
            StockQuantity -= amount;
        }
    }
}