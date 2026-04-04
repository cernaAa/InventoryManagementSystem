#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem
{
    public class InventoryManager
    {
        // Using List<T> instead of a database for storage
        private List<Product> products = new List<Product>();
        private List<Category> categories = new List<Category>();
        private List<Supplier> suppliers = new List<Supplier>();
        private List<TransactionRecord> transactions = new List<TransactionRecord>();

        private int NextProductId = 1;
        private int NextCategoryId = 1;
        private int NextSupplierId = 1;

        public void AddCategory(string name)
        {
            categories.Add(new Category(NextCategoryId++, name));
        }
        
        public List<Category> GetCategories() => categories;

        public void AddSupplier(string name, string phone, string email)
        {
            suppliers.Add(new Supplier(NextSupplierId++, name, phone, email));
        }

        public List<Supplier> GetSuppliers() => suppliers;

        public void AddProduct(string name, decimal price, int stock, int threshold, int categoryId, int supplierId)
        {
            // Validating if IDs exist to prevent bad relationships from crashing the system
            if (!categories.Any(c => c.CategoryId == categoryId))
                throw new Exception($"Category ID '{categoryId}' does not exist!");
                
            if (!suppliers.Any(s => s.SupplierId == supplierId))
                throw new Exception($"Supplier ID '{supplierId}' does not exist!");

            Product newProduct = new Product(NextProductId++, name, price, stock, threshold, categoryId, supplierId);
            products.Add(newProduct);
        }

        public List<Product> GetAllProducts() => products;

        // Using LINQ .Where and .Contains for smart partial string matching (e.g., typing 'C' finds 'Candy')
        public List<Product> SearchProduct(string keyword)
        {
            return products.Where(p => p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public void UpdateProduct(int id, string newName, decimal newPrice)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);
            if (product != null) product.UpdateDetails(newName, newPrice);
            else throw new Exception("Product not found.");
        }

        public void DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);
            if (product != null) products.Remove(product);
            else throw new Exception("Product not found.");
        }

        public void Restock(int productId, int quantity)
        {
            var product = products.FirstOrDefault(p => p.ProductId == productId);
            if (product != null)
            {
                product.AddStock(quantity);
                transactions.Add(new TransactionRecord(productId, "Restock", quantity));
            }
            else throw new Exception("Product not found.");
        }

        public void DeductStock(int productId, int quantity)
        {
            var product = products.FirstOrDefault(p => p.ProductId == productId);
            if (product != null)
            {
                product.DeductStock(quantity);
                transactions.Add(new TransactionRecord(productId, "Deduction", quantity));
            }
            else throw new Exception("Product not found.");
        }

        public List<TransactionRecord> GetTransactions() => transactions;

        public List<Product> GetLowStockItems() => products.Where(p => p.StockQuantity <= p.LowStockThreshold).ToList();

        // LINQ .Sum() automatically multiplies the price by the stock for all products
        public decimal GetTotalInventoryValue() => products.Sum(p => p.Price * p.StockQuantity);
    }
}