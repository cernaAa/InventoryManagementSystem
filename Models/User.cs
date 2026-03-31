namespace InventoryManagementSystem.Models
{
    public class User
    {
        // 'private set' protects the ID so it can't be changed after the user is created (Encapsulation)
        public int UserId { get; private set; } 
        public string Username { get; set; }
        public string Role { get; set; }

        // The constructor sets the initial values when we create a new User object
        public User(int id, string username, string role)
        {
            UserId = id;
            Username = username;
            Role = role;
        }
    }
}