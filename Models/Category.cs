namespace InventoryManagementSystem.Models
{
    public class Category
    {
        public int CategoryId { get; private set; }
        public string Name { get; set; }

        public Category(int id, string name)
        {
            CategoryId = id;
            Name = name;
        }
    }
}