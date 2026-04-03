#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem
{
    public class InventoryManager
    {
        // Using List<T> to store data in memory since a database is not allowed
        private List<Product> products = new List<Product>();
        private List<Category> categories = new List<Category>();
        private List<Supplier> suppliers = new List<Supplier>();
        private List<TransactionRecord> transactions = new List<TransactionRecord>();

        // Variables to automatically generate IDs for new items
        private int nextProdId = 1, nextCatId = 1, nextSupId = 1, nextTransId = 1;

        public void AddCategory(string name) => categories.Add(new Category(nextCatId++, name));
        public void AddSupplier(string name, string contact) => suppliers.Add(new Supplier(nextSupId++, name, contact));

        public void AddProduct(string name, decimal price, int stock, int threshold, int catId, int supId)
        {
            // check if the Category and Supplier exist first. If not, stop and throw an error.
            if (!categories.Any(c => c.CategoryId == catId)) throw new Exception("Invalid Category ID.");
            if (!suppliers.Any(s => s.SupplierId == supId)) throw new Exception("Invalid Supplier ID.");
            
            products.Add(new Product(nextProdId++, name, price, stock, threshold, catId, supId));
        }

        public List<Product> GetAllProducts() => products;

        public Product SearchProduct(string keyword)
        {
            // FirstOrDefault searches the list. If it finds nothing, it returns null, which triggers custom exception.
            return products.FirstOrDefault(p => p.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) 
                   ?? throw new Exception("Product not found.");
        }

        public void UpdateProduct(int id, string newName, decimal newPrice)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id) ?? throw new Exception("Product not found.");
            product.Name = newName;
            product.Price = newPrice;
        }

        public void DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id) ?? throw new Exception("Product not found.");
            products.Remove(product);
        }

        public void Restock(int productId, int amount)
        {
            var product = products.FirstOrDefault(p => p.ProductId == productId) ?? throw new Exception("Product not found.");
            product.AddStock(amount); // Calls the safe method inside the Product class
            
            // Automatically records this action in the transaction history
            transactions.Add(new TransactionRecord(nextTransId++, "RESTOCK", productId, amount));
        }

        public void DeductStock(int productId, int amount)
        {
            var product = products.FirstOrDefault(p => p.ProductId == productId) ?? throw new Exception("Product not found.");
            product.DeductStock(amount); 
            transactions.Add(new TransactionRecord(nextTransId++, "DEDUCT", productId, amount));
        }

        public List<TransactionRecord> GetTransactions() => transactions;
        
        // Filters the list to only show products that have dropped to or below their threshold
        public List<Product> GetLowStockItems() => products.Where(p => p.StockQuantity <= p.LowStockThreshold).ToList();
        
        // Multiplies the price by the stock for every item, then adds it all together
        public decimal GetTotalInventoryValue() => products.Sum(p => p.Price * p.StockQuantity);
    }
}