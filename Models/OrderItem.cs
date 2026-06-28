public class OrderItem
{
    //contains one book and how many it urchases... literally one row in Order
    public Book Book {get;set;}

    public int QuantityOfTHisBook {get;set;}

    public decimal Subtotal =>
        Book.Price * QuantityOfTHisBook;
}