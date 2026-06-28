using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class OrderService
{   
    private readonly List<Order> _orders;
    private readonly List<Book> _books;
    private readonly List<User> _users;
    
    public OrderService(List<Order> orders, List<Book> books, List<User> users)
    {
        _orders = orders;
        _books = books;
        _users = users;

    }
    //add order
    //helper class model
    public class OrderOfUser
    {
        public Guid BookId { get; set; }
        public int Quantity {get;set;}
    }

    public List<Order> OrdersOfUser(Guid id)
    {
        var user = _users.Where(u => u.Id == id).First();

        //source of truth is the ORDER table then find all matching UserId
        List<Order> ordersOfUser = _orders.Where(o => o.User == user).ToList();

        return ordersOfUser;

    }

    public void AddOrder(Guid userId, List<OrderOfUser> items)
    {
        var user = _users.First(u => u.Id == userId);

        //iterate the items to create OrderItem List to be put in Order class

        Order o = new Order();

        List<OrderItem> orders = items.Select(ou => new OrderItem
        {
            Book = _books.First(b => b.Id == ou.BookId),
            QuantityOfTHisBook = ou.Quantity
        }).ToList();

        o.OrderItems = orders;
        o.User = user;

        _orders.Add(o);


    }
}