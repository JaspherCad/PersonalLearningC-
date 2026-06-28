public interface IPaymentMethod
{
    public string Type {get;}
    public void SendAsync(Guid userId, decimal amount);
}


public class GCashPaymentService : IPaymentMethod
{
    private readonly List<User> _users;
    public GCashPaymentService(List<User> users)
    {
        _users = users;
    }

    public string Type => "Gcash";
    //dont be confused, this is only used for factory get method

    public void SendAsync (Guid userId, decimal amount)
    {
        var user = _users[0];

        Console.WriteLine($"Payment by {user?.Name} sent via GCASH {amount}");
    }
}


public class CreditPaymentService : IPaymentMethod
{
    private readonly List<User> _users;
    public CreditPaymentService(List<User> users)
    {
        _users = users;
    }

    public string Type => "Credit";
    //dont be confused, this is only used for factory get method


    public void SendAsync (Guid userId, decimal amount)
    {
        _users.Find(u => u.Id == userId);
        Console.WriteLine($"Payment sent via CREDIT CARD {amount}");
    }
}

