using System.Linq;


public class Order
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public User User { get; set; }

    public List<OrderItem> OrderItems { get; set; } = new();

    public decimal TotalOrderPrice => OrderItems.Sum(item => item.Subtotal);


}