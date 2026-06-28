//the service will send the type here
//the this will generate the proper payment method and send the payment


public class PaymetMethodFactoryService
{
    private readonly List<IPaymentMethod> _methods;
    public PaymetMethodFactoryService(List<IPaymentMethod> methods)
    {
        _methods = methods;
    }
    public IPaymentMethod GetMethod(string type = "Gcash")
    {
        //use linq to loop which type detects who
        IPaymentMethod method = _methods.FirstOrDefault(m => m.Type == type);
        if (method == null) throw new Exception("BRUH");
        return method;
    }
}