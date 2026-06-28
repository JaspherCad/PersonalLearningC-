public class User
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Name { get; set; }

    public string Email { get; set; }
}

//a user can have many orders
//order defines WHO orders and LIST of OrderItem
