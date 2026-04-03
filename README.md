# 📦 CLI Inventory Management System

> A robust, menu-driven C# Console Application built strictly on Object-Oriented Programming (OOP) principles. Designed with a clean architecture, this system completely separates data models, business logic, and the user interface.

**Language:** C# | **Framework:** .NET Console App | **Storage:** In-Memory (`List<T>`)

---

## 🚀 Core Features

### 1. Object-Oriented Architecture
The application is built around 5 distinct data models to ensure clear separation of concerns:
* **`Product`**: Manages item details, pricing, and stock levels.
* **`Category`**: Classifies inventory items.
* **`Supplier`**: Tracks vendor contact information.
* **`User`**: Identifies the system administrator.
* **`TransactionRecord`**: Automatically logs all stock movements (Restock/Deduct) with exact timestamps.

### 2. Strict Encapsulation
Data integrity is protected at the class level:
* **`private set` Identifiers:** IDs for products, categories, and suppliers cannot be modified maliciously after instantiation.
* **Safe State Modification:** Stock levels cannot be changed directly from the menu. They are strictly controlled through the `AddStock()` and `DeductStock()` methods inside the `Product` class, which actively prevent stock from dropping below zero.

### 3. In-Memory Data Management (No Database)
All data is handled efficiently during runtime using generic collections (`List<T>`). The `InventoryManager` acts as the central engine, handling all CRUD (Create, Read, Update, Delete) operations and complex LINQ queries for:
* Searching products by name.
* Filtering low-stock alerts dynamically.
* Computing the total financial value of the entire inventory.

### 4. Resilient Error Handling
The application features a global `try-catch` safety net. 
* **Input Validation:** Catching `FormatException` prevents the system from crashing if a user inputs letters instead of numbers for prices or IDs.
* **Business Logic Protection:** Prevents invalid operations, such as attempting to deduct more stock than is currently available.

### 5. Distraction-Free UI
The terminal interface is designed for readability and efficiency:
* Implements `Console.Clear()` to maintain a tidy menu loop.
* Utilizes `#nullable disable` to suppress unnecessary compiler warnings, ensuring a perfectly clean, black console output.

