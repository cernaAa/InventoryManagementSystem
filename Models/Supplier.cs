namespace InventoryManagementSystem.Models
{
    public class Supplier
    {
        public int SupplierId { get; private set; }
        public string Name { get; set; }
        public string ContactInfo { get; set; }

        public Supplier(int id, string name, string contactInfo)
        {
            SupplierId = id;
            Name = name;
            ContactInfo = contactInfo;
        }
    }
}