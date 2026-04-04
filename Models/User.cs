#nullable disable
namespace InventoryManagementSystem.Models
{
    public class User
    {
        // EXPLANATION: Properties use 'private set' so they cannot be altered after login creation.
        public int UserId { get; private set; }
        public string Username { get; private set; }
        public string Password { get; private set; }

        public User(int id, string username, string password)
        {
            UserId = id;
            Username = username;
            Password = password;
        }
    }
}