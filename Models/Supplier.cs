#nullable disable
namespace InventoryManagementSystem.Models
{
    public class Supplier
    {
        public int SupplierId { get; private set; }
        public string Name { get; private set; }
        public string PhoneNumber { get; private set; }
        public string EmailAddress { get; private set; }

        public Supplier(int id, string name, string phone, string email)
        {
            SupplierId = id;
            Name = name;
            PhoneNumber = phone;
            EmailAddress = email;
        }
    }
}