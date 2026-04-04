#nullable disable
using System;

namespace InventoryManagementSystem.Models
{
    public class TransactionRecord
    {
        public int ProductId { get; private set; }
        public string Type { get; private set; }
        public int Quantity { get; private set; }
        public DateTime Date { get; private set; }

        public TransactionRecord(int productId, string type, int quantity)
        {
            ProductId = productId;
            Type = type;
            Quantity = quantity;
            Date = DateTime.Now; // Automatically stamps the exact time the stock moved
        }
    }
}