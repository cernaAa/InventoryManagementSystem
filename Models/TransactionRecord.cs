using System;

namespace InventoryManagementSystem.Models
{
    public class TransactionRecord
    {
        public int TransactionId { get; private set; }
        public DateTime Date { get; private set; }
        public string Type { get; private set; } // Identifies if it was a RESTOCK or DEDUCT
        public int ProductId { get; private set; }
        public int Quantity { get; private set; }

        public TransactionRecord(int id, string type, int productId, int quantity)
        {
            TransactionId = id;
            Date = DateTime.Now; // Automatically records the exact time the transaction happened
            Type = type;
            ProductId = productId;
            Quantity = quantity;
        }
    }
}