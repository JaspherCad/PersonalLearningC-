public interface IBookService
{
    public Book FIndBookById(Guid id);

    public List<Book> AllBookByUserId(Guid userId);

    public void AddBook(int quantity, string title, decimal price);

    public List<Book> AllBooks();
}

public class BookService : IBookService
{
    //#warning: NOT CREATING! we are passing the reference (HEAP vs STORAGE remember it)
    private List<User> _users;
    private List<Book> _books;

    private List<Order> _orders;


    /* 
    #info :
        So instead of each time we call this service, we only do setup on Program.cs layer... then just pass it here 

        Rememeber! we are not creating new list, instead we are passing the reference here   
    */

    public BookService(List<User> users, List<Book> books, List<Order> orders)
    {
        _users = users;   //REFERENCE ONLY, not actual list
        _books = books;   //REFERENCE ONLY, not actual list
        _orders = orders; //REFERENCE ONLY, not actual list
    }
    public Book FIndBookById(Guid id)
    {
        return _books.Where(b => b.Id == id).First();
    }

    public List<Book> AllBookByUserId(Guid userId)
    {
        var user = _users.First(u => u.Id == userId);
        var books = _orders.Where(o => o.User == user).SelectMany(o => o.OrderItems).Select(oi => oi.Book).ToList();
        return books;

    }
    //all books

    public List<Book> AllBooks()
    {
        var books = _books;
        return books;

    }



    public void AddBook(int quantity, string title, decimal price)
    {
        _books.Add(new Book { Stock = quantity, Title = title, Price = price });
    }

}