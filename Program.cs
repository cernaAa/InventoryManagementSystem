using System;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            InventoryManager manager = new InventoryManager();
            User admin = new User(1, "Admin", "Manager");

            // Adding some starting data so the program isn't empty when we first test it
            manager.AddCategory("Electronics");
            manager.AddSupplier("TechGlobal", "123-456-7890");

            while (true) // Infinite loop to keep the menu running until the user types '0'
            {
                Console.Clear();
                Console.WriteLine($"=== INVENTORY MANAGEMENT SYSTEM | User: {admin.Username} ===");
                Console.WriteLine("1. Add Category");
                Console.WriteLine("2. Add Supplier");
                Console.WriteLine("3. Add Product");
                Console.WriteLine("4. View All Products");
                Console.WriteLine("5. Search Product");
                Console.WriteLine("6. Update Product");
                Console.WriteLine("7. Delete Product");
                Console.WriteLine("8. Restock Item");
                Console.WriteLine("9. Deduct Item");
                Console.WriteLine("10. View Transaction History");
                Console.WriteLine("11. Show Low Stock Items");
                Console.WriteLine("12. Compute Total Inventory Value");
                Console.WriteLine("0. Exit");
                Console.Write("\nSelect an option: ");

                string choice = Console.ReadLine();
                Console.Clear();

                // try-catch block prevents the app from crashing if the user makes a mistake
                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Enter Category Name: ");
                            manager.AddCategory(Console.ReadLine());
                            Console.WriteLine("Category added successfully!");
                            break;
                        case "2":
                            Console.Write("Enter Supplier Name: "); string supName = Console.ReadLine();
                            Console.Write("Enter Contact Info: "); string supContact = Console.ReadLine();
                            manager.AddSupplier(supName, supContact);
                            Console.WriteLine("Supplier added successfully!");
                            break;
                        case "3":
                            Console.Write("Product Name: "); string name = Console.ReadLine();
                            Console.Write("Price: "); decimal price = decimal.Parse(Console.ReadLine());
                            Console.Write("Initial Stock: "); int stock = int.Parse(Console.ReadLine());
                            Console.Write("Low Stock Threshold: "); int threshold = int.Parse(Console.ReadLine());
                            Console.Write("Category ID (Try 1): "); int catId = int.Parse(Console.ReadLine());
                            Console.Write("Supplier ID (Try 1): "); int supId = int.Parse(Console.ReadLine());
                            manager.AddProduct(name, price, stock, threshold, catId, supId);
                            Console.WriteLine("Product added successfully!");
                            break;
                        case "4":
                            Console.WriteLine("--- All Products ---");
                            foreach (var p in manager.GetAllProducts())
                                Console.WriteLine($"ID: {p.ProductId} | Name: {p.Name} | Stock: {p.StockQuantity} | Price: ${p.Price}");
                            break;
                        case "5":
                            Console.Write("Enter product name to search: ");
                            var foundProduct = manager.SearchProduct(Console.ReadLine());
                            Console.WriteLine($"Found - ID: {foundProduct.ProductId} | {foundProduct.Name} | Stock: {foundProduct.StockQuantity}");
                            break;
                        case "6":
                            Console.Write("Enter Product ID to Update: "); int updateId = int.Parse(Console.ReadLine());
                            Console.Write("New Name: "); string newName = Console.ReadLine();
                            Console.Write("New Price: "); decimal newPrice = decimal.Parse(Console.ReadLine());
                            manager.UpdateProduct(updateId, newName, newPrice);
                            Console.WriteLine("Product updated!");
                            break;
                        case "7":
                            Console.Write("Enter Product ID to Delete: "); int deleteId = int.Parse(Console.ReadLine());
                            manager.DeleteProduct(deleteId);
                            Console.WriteLine("Product deleted!");
                            break;
                        case "8":
                            Console.Write("Product ID to Restock: "); int restockId = int.Parse(Console.ReadLine());
                            Console.Write("Quantity to Add: "); int rQty = int.Parse(Console.ReadLine());
                            manager.Restock(restockId, rQty);
                            Console.WriteLine("Stock restocked!");
                            break;
                        case "9":
                            Console.Write("Product ID to Deduct: "); int deductId = int.Parse(Console.ReadLine());
                            Console.Write("Quantity to Deduct: "); int dQty = int.Parse(Console.ReadLine());
                            manager.DeductStock(deductId, dQty);
                            Console.WriteLine("Stock deducted!");
                            break;
                        case "10":
                            Console.WriteLine("--- Transaction History ---");
                            foreach (var t in manager.GetTransactions())
                                Console.WriteLine($"[{t.Date}] {t.Type} | ProdID: {t.ProductId} | Qty: {t.Quantity}");
                            break;
                        case "11":
                            Console.WriteLine("--- Low Stock Alerts ---");
                            foreach (var p in manager.GetLowStockItems())
                                Console.WriteLine($"ALERT: {p.Name} only has {p.StockQuantity} units left!");
                            break;
                        case "12":
                            Console.WriteLine($"Total Inventory Value: ${manager.GetTotalInventoryValue():0.00}");
                            break;
                        case "0":
                            Environment.Exit(0);
                            break;
                        default:
                            Console.WriteLine("Invalid option. Please choose a number from 0 to 12.");
                            break;
                    }
                }
                // Catches if the user types a letter instead of a number for price/ID
                catch (FormatException) 
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Input Error: Please enter valid numbers for prices, IDs, and stock quantities.");
                    Console.ResetColor();
                }
                // Catches all logic errors from the manager (like trying to deduct stock we don't have)
                catch (Exception ex) 
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"System Error: {ex.Message}");
                    Console.ResetColor();
                }

                Console.WriteLine("\nPress any key to return to the main menu...");
                Console.ReadKey();
            }
        }
    }
}