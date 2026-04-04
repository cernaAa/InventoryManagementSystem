# 📦 CLI Inventory Management System

> A robust, menu-driven C# Console Application built strictly on Object-Oriented Programming (OOP) principles. Designed with a clean architecture, this system completely separates data models, business logic, and the user interface while implementing strict data validation.

**Language:** C# | **Framework:** .NET Console App | **Storage:** In-Memory (`List<T>`)

---

## 🚀 Core Features & Architecture

### 1. Object-Oriented Design (5 Core Models)
The application is built around 5 distinct data models to ensure clear separation of concerns:
* **`Product`**: Manages item details, pricing, and stock levels.
* **`Category`**: Classifies inventory items.
* **`Supplier`**: Tracks vendor contact information.
* **`User`**: Identifies and secures the system administrator.
* **`TransactionRecord`**: Automatically logs all stock movements (Restock/Deduct) with precise timestamps.

### 2. Strict Encapsulation & System Security
* **Secure Login Gateway:** The system requires an authorized `User` object (Username & Password) to access the main dashboard.
* **Protected Data States:** Identifiers (`private set`) cannot be maliciously altered. Stock levels are strictly controlled through `AddStock()` and `DeductStock()` methods inside the `Product` class to prevent negative values.

### 3. Bulletproof Input Validation
Designed to prevent system crashes and invalid data entry:
* **Format Constraints:** Phone numbers strictly require 11 digits starting with "09". Emails strictly require a valid string ending in "@gmail.com".
* **Null-String Prevention:** Custom `ReadString()` helpers prevent users from bypassing inputs using blank spaces.
* **Global Try-Catch:** Catching `FormatException` prevents the system from crashing if a user inputs letters instead of numbers for prices or IDs.
* **Relational Validation:** The system actively verifies that Category IDs and Supplier IDs exist before linking them to a new Product.

### 4. Advanced LINQ Querying (No Database)
All data is handled efficiently during runtime using generic collections (`List<T>`). The `InventoryManager` handles complex queries:
* **Smart Search:** Utilizes `.Where()` and `.Contains()` for partial, case-insensitive string matching.
* **Financial Analytics:** Computes total inventory capital dynamically using the `.Sum()` extension method.

### 5. Persistent Modular UI
* Features nested sub-menus (e.g., *Category Operations*, *Product Operations*) that keep the user within a specific module until they explicitly choose to return to the Main Dashboard.
* Continuous terminal scrolling to prevent abrupt screen clearing while working.

