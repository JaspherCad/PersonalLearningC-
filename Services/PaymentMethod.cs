// 1. New Wrapper Class Added for the Fix
public class PaymentResult
{
    public bool IsSuccess { get; private set; }
    public string Message { get; private set; }

    public static PaymentResult Success() => new PaymentResult { IsSuccess = true, Message = "Processed Successfully" };
    public static PaymentResult Failure(string reason) => new PaymentResult { IsSuccess = false, Message = reason };
}

public interface IPaymentMethod
{
    public string Type { get; }
    public PaymentResult SendAsync(Guid userId, decimal amount); // Changed from void to PaymentResult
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

    public PaymentResult SendAsync(Guid userId, decimal amount) // Changed from void to PaymentResult
    {
        var user = _users[0];

        Console.WriteLine($"Payment by {user?.Name} sent via GCASH {amount}");
        return PaymentResult.Success(); // Return Statement Added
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


    public PaymentResult SendAsync(Guid userId, decimal amount) // Changed from void to PaymentResult
    {
        _users.Find(u => u.Id == userId);
        Console.WriteLine($"Payment sent via CREDIT CARD {amount}");
        return PaymentResult.Success(); // Return Statement Added
    }
}


//#sql: LISKOV: If method is cash, and amount price is >= 10,000 dont allow cash

public class CashPaymentService : IPaymentMethod
{
    private readonly List<User> _userContext;

    public CashPaymentService(List<User> users)
    {
        _userContext = users;
    }

    public string Type => "Cash";
    //dont be confused, this is only used for factory get method


    public PaymentResult SendAsync(Guid userId, decimal amount) // Changed from void to PaymentResult
    {
        /* #error CRITICAL LSP VIOLATION: 
            The interface contract promises that ANY amount can be processed via SendAsync.
            By throwing an exception for amounts > 10,000 this class breaks the trust of the 
            polymorphic pipeline. The calling code (like a loop or controller) will crash unexpectedly.


            // The factory pipeline expects ALL methods to handle 15,000 smoothly
            List<IPaymentMethod> paymentPipeline = new List<IPaymentMethod> { gcashMethod, creditMethod, cashMethod };

            foreach (var method in paymentPipeline)
            {
                // GCash handles 15,000 -> OK!
                // Credit handles 15,000 -> OK!
                // Cash hits 15,000 -> 💥 CRASHES THE ENTIRE THREAD WITH AN EXCEPTION!
                method.SendAsync(userId, 15000); 
            }
        */

        if (amount > 10000)
        {
            // FIXED LSP: Instead of throwing an exception, we return a structural state back up the stack!
            return PaymentResult.Failure("Cash transactions cannot exceed Php 10,000! Use GCash or Credit instead.");
        }

        var user = _userContext.FirstOrDefault(u => u.Id == userId);
        Console.WriteLine($"Payment by {user?.Name ?? "Guest"} processed via CASH: {amount}");
        return PaymentResult.Success(); // Return Statement Added
    }


}