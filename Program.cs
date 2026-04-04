#nullable disable
using System;
using System.Linq;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            InventoryManager manager = new InventoryManager();
            
            // Utilizing the User model for basic system security
            User admin = new User(1, "admin", "admin123"); 

            // --- SECURE LOGIN ---
            // Login loop prevents unauthorized access to the system
            bool isLoggedIn = false;
            while (!isLoggedIn)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("    INVENTORY SYSTEM LOGIN GATEWAY      ");
                Console.WriteLine("========================================");
                Console.WriteLine("Demo Login Details => Username: admin | Password: admin123\n");
                
                Console.Write("Username: ");
                string u = Console.ReadLine();
                Console.Write("Password: ");
                string p = Console.ReadLine();

                if (u == admin.Username && p == admin.Password) 
                {
                    isLoggedIn = true;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nAccess Granted. Loading system...");
                    Console.ResetColor();
                    System.Threading.Thread.Sleep(1000); 
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid Credentials. Press Enter to retry.");
                    Console.ResetColor();
                    Console.ReadLine();
                }
            }

            // --- MAIN DASHBOARD LOOP ---
            while (true) 
            {
                Console.Clear();
                Console.WriteLine($"\n=== MAIN DASHBOARD | User: {admin.Username} ===");
                Console.WriteLine("[1] Categories");
                Console.WriteLine("[2] Suppliers");
                Console.WriteLine("[3] Products");
                Console.WriteLine("[4] Stock Levels");
                Console.WriteLine("[5] Reports");
                Console.WriteLine("[0] Exit System");
                Console.Write("\nSelect Module: ");

                string mainChoice = Console.ReadLine();

                switch (mainChoice)
                {
                    case "1": 
                        ManageCategories(manager);
                        break;
                    case "2": 
                        ManageSuppliers(manager);
                        break;
                    case "3": 
                        ManageProducts(manager);
                        break;
                    case "4": 
                        ManageStock(manager);
                        break;
                    case "5": 
                        GenerateReports(manager);
                        break;
                    case "0":
                        Console.WriteLine("\nExiting System. Goodbye!");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid option! Press Enter to try again.");
                        Console.ResetColor();
                        Console.ReadLine();
                        break;
                }
            }
        }

        // ==========================================
        // SUB-MENU METHODS 
        // Keeps the user in the specific module until they explicitly choose to exit
        // ==========================================

        static void ManageCategories(InventoryManager manager)
        {
            bool inMenu = true;
            while (inMenu)
            {
                Console.Clear();
                Console.WriteLine("--- CATEGORY OPERATIONS ---");
                Console.WriteLine("[1] Add New Category");
                Console.WriteLine("[2] View All Categories");
                Console.WriteLine("[0] Back to Main Dashboard");
                Console.Write("\nChoice: ");
                string choice = Console.ReadLine();

                try
                {
                    if (choice == "1")
                    {
                        // Uses ReadString to prevent blank spaces
                        string catName = ReadString("Category Name: ");
                        manager.AddCategory(catName);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("-> Category added successfully.");
                        Console.ResetColor();
                        Pause();
                    }
                    else if (choice == "2")
                    {
                        Console.WriteLine("\n--- ALL CATEGORIES ---");
                        var categories = manager.GetCategories();
                        if (categories.Count == 0) Console.WriteLine("No categories found.");
                        foreach (var c in categories)
                            Console.WriteLine($"ID: {c.CategoryId} | Name: {c.Name}");
                        Pause();
                    }
                    else if (choice == "0")
                    {
                        inMenu = false;
                    }
                }
                catch (Exception ex) { ShowError(ex.Message); }
            }
        }

        static void ManageSuppliers(InventoryManager manager)
        {
            bool inMenu = true;
            while (inMenu)
            {
                Console.Clear();
                Console.WriteLine("--- SUPPLIER OPERATIONS ---");
                Console.WriteLine("[1] Add New Supplier");
                Console.WriteLine("[2] View Supplier Profiles");
                Console.WriteLine("[0] Back to Main Dashboard");
                Console.Write("\nChoice: ");
                string choice = Console.ReadLine();

                try
                {
                    if (choice == "1")
                    {
                        // Uses ReadString to prevent blank spaces
                        string supName = ReadString("Supplier Name: "); 
                        
                        // Input validation for Philippine mobile networks (11 digits, starts with 09)
                        string supPhone;
                        while(true)
                        {
                            Console.Write("Phone Number (11 digits, starts with 09): "); 
                            supPhone = Console.ReadLine().Trim();
                            if (supPhone.Length == 11 && supPhone.StartsWith("09") && supPhone.All(char.IsDigit)) break;
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("-> Invalid format. Example: 09171234567");
                            Console.ResetColor();
                        }

                        // Input validation enforcing a specific domain constraint & preventing just "@gmail.com"
                        string supEmail;
                        while(true)
                        {
                            Console.Write("Email Address (e.g., name@gmail.com): "); 
                            supEmail = Console.ReadLine().Trim();
                            // Must end with @gmail.com and longer than 10 characters
                            if (supEmail.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase) && supEmail.Length > 10) break;
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("-> Invalid email format. You must include a name before @gmail.com");
                            Console.ResetColor();
                        }

                        manager.AddSupplier(supName, supPhone, supEmail);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("-> Supplier added successfully.");
                        Console.ResetColor();
                        Pause();
                    }
                    else if (choice == "2")
                    {
                        Console.WriteLine("\n--- SUPPLIER PROFILES ---");
                        var suppliers = manager.GetSuppliers();
                        if (suppliers.Count == 0) Console.WriteLine("No suppliers found.");
                        foreach (var s in suppliers)
                        {
                            Console.WriteLine($"Supplier ID    : {s.SupplierId}");
                            Console.WriteLine($"Supplier Name  : {s.Name}");
                            Console.WriteLine($"Phone Number   : {s.PhoneNumber}");
                            Console.WriteLine($"Email Address  : {s.EmailAddress}");
                            Console.WriteLine("-------------------------");
                        }
                        Pause();
                    }
                    else if (choice == "0")
                    {
                        inMenu = false;
                    }
                }
                catch (Exception ex) { ShowError(ex.Message); }
            }
        }

        static void ManageProducts(InventoryManager manager)
        {
            bool inMenu = true;
            while (inMenu)
            {
                Console.Clear();
                Console.WriteLine("--- PRODUCT OPERATIONS ---");
                Console.WriteLine("[1] Add Product");
                Console.WriteLine("[2] View All Products");
                Console.WriteLine("[3] Search Products");
                Console.WriteLine("[4] Update Product Details");
                Console.WriteLine("[5] Delete Product");
                Console.WriteLine("[0] Back to Main Dashboard");
                Console.Write("\nChoice: ");
                string choice = Console.ReadLine();

                try
                {
                    if (choice == "1")
                    {
                        // Uses ReadString to prevent blank spaces
                        string name = ReadString("Product Name: "); 
                        decimal price = ReadDecimal("Price: ");
                        int stock = ReadInt("Initial Stock: ");
                        int threshold = ReadInt("Low Stock Threshold: ");
                        int catId = ReadInt("Category ID: ");
                        int supId = ReadInt("Supplier ID: ");
                        
                        manager.AddProduct(name, price, stock, threshold, catId, supId);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("-> Product added successfully.");
                        Console.ResetColor();
                        Pause();
                    }
                    else if (choice == "2")
                    {
                        Console.WriteLine("\n--- ALL PRODUCTS ---");
                        var products = manager.GetAllProducts();
                        if (products.Count == 0) Console.WriteLine("No products found.");
                        foreach (var p in products)
                            // Displaying foreign keys (Category ID and Supplier ID) to show relationships
                            Console.WriteLine($"ID: {p.ProductId} | {p.Name} | Stock: {p.StockQuantity} | Price: P{p.Price:0.00} | Cat ID: {p.CategoryId} | Sup ID: {p.SupplierId}");
                        Pause();
                    }
                    else if (choice == "3")
                    {
                        // Uses ReadString so we can't just hit enter
                        string searchKeyword = ReadString("Enter product name or letter to search: ");
                        var results = manager.SearchProduct(searchKeyword);
                        if(results.Count > 0)
                        {
                            Console.WriteLine("\n--- Search Results ---");
                            foreach(var p in results)
                                Console.WriteLine($"ID: {p.ProductId} | {p.Name} | Stock: {p.StockQuantity} | Cat ID: {p.CategoryId} | Sup ID: {p.SupplierId}");
                        }
                        else Console.WriteLine("No products match your search.");
                        Pause();
                    }
                    else if (choice == "4")
                    {
                        int upId = ReadInt("Enter Product ID to Update: ");
                        // Uses ReadString to prevent blank spaces
                        string nName = ReadString("New Name: "); 
                        decimal nPrice = ReadDecimal("New Price: ");
                        manager.UpdateProduct(upId, nName, nPrice);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("-> Product updated successfully.");
                        Console.ResetColor();
                        Pause();
                    }
                    else if (choice == "5")
                    {
                        int delId = ReadInt("Enter Product ID to Delete: ");
                        manager.DeleteProduct(delId);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("-> Product deleted successfully.");
                        Console.ResetColor();
                        Pause();
                    }
                    else if (choice == "0")
                    {
                        inMenu = false;
                    }
                }
                catch (Exception ex) { ShowError(ex.Message); }
            }
        }

        static void ManageStock(InventoryManager manager)
        {
            bool inMenu = true;
            while (inMenu)
            {
                Console.Clear();
                Console.WriteLine("--- STOCK OPERATIONS ---");
                Console.WriteLine("[1] Restock Product");
                Console.WriteLine("[2] Deduct Product Stock");
                Console.WriteLine("[0] Back to Main Dashboard");
                Console.Write("\nChoice: ");
                string choice = Console.ReadLine();

                try
                {
                    if (choice == "1")
                    {
                        int rId = ReadInt("Product ID: ");
                        int rQty = ReadInt("Quantity to Add: ");
                        manager.Restock(rId, rQty);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("-> Stock restocked successfully.");
                        Console.ResetColor();
                        Pause();
                    }
                    else if (choice == "2")
                    {
                        int dId = ReadInt("Product ID: ");
                        int dQty = ReadInt("Quantity to Deduct: ");
                        manager.DeductStock(dId, dQty);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("-> Stock deducted successfully.");
                        Console.ResetColor();
                        Pause();
                    }
                    else if (choice == "0")
                    {
                        inMenu = false;
                    }
                }
                catch (Exception ex) { ShowError(ex.Message); }
            }
        }

        static void GenerateReports(InventoryManager manager)
        {
            bool inMenu = true;
            while (inMenu)
            {
                Console.Clear();
                Console.WriteLine("--- SYSTEM REPORTS ---");
                Console.WriteLine("[1] View Transaction History");
                Console.WriteLine("[2] Show Low Stock Alerts");
                Console.WriteLine("[3] Compute Total Inventory Value");
                Console.WriteLine("[0] Back to Main Dashboard");
                Console.Write("\nChoice: ");
                string choice = Console.ReadLine();

                try
                {
                    if (choice == "1")
                    {
                        Console.WriteLine("\n--- TRANSACTION HISTORY ---");
                        var transactions = manager.GetTransactions();
                        if (transactions.Count == 0) Console.WriteLine("No transactions yet.");
                        foreach (var t in transactions)
                            Console.WriteLine($"[{t.Date}] {t.Type} | Prod ID: {t.ProductId} | Qty: {t.Quantity}");
                        Pause();
                    }
                    else if (choice == "2")
                    {
                        Console.WriteLine("\n--- LOW STOCK ALERTS ---");
                        var lowStock = manager.GetLowStockItems();
                        if (lowStock.Count == 0) Console.WriteLine("All products are well-stocked!");
                        foreach (var p in lowStock)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"ALERT: {p.Name} has dropped to {p.StockQuantity} units!");
                            Console.ResetColor();
                        }
                        Pause();
                    }
                    else if (choice == "3")
                    {
                        Console.WriteLine($"\nTotal Inventory Value: P{manager.GetTotalInventoryValue():0.00}");
                        Pause();
                    }
                    else if (choice == "0")
                    {
                        inMenu = false;
                    }
                }
                catch (Exception ex) { ShowError(ex.Message); }
            }
        }

        // ==========================================
        // HELPER METHODS
        // Prevents the application from crashing on invalid format inputs
        // ==========================================

        // Validates that strings are not empty or just spaces
        static string ReadString(string prompt)
        {
            string result;
            while (true)
            {
                Console.Write(prompt);
                result = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(result)) break;
                
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("-> Invalid input! Please enter a valid name/text.");
                Console.ResetColor();
            }
            return result.Trim();
        }

        static int ReadInt(string prompt)
        {
            int result;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out result)) break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("-> Invalid input! Please enter numbers only.");
                Console.ResetColor();
            }
            return result;
        }

        static decimal ReadDecimal(string prompt)
        {
            decimal result;
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out result)) break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("-> Invalid input! Please enter a valid price/number.");
                Console.ResetColor();
            }
            return result;
        }

        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ERROR] {message}");
            Console.ResetColor();
            Pause();
        }

        static void Pause()
        {
            Console.WriteLine("\n-- Press Enter to continue --");
            Console.ReadLine();
        }
    }
}