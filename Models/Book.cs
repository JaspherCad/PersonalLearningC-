public class Book
{

    public Guid Id { get; private set; } = Guid.NewGuid();


    public string Title { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }
}


//a User can ORDER a book... but book doenst belong to a customer..... renting it THRU order

