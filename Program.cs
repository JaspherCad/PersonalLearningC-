var users = new List<User>();
var books = new List<Book>();
var orders = new List<Order>();

//#info: example of FACTORY PATTERN OR Polymorphism in OOP && "O" in S.O.L.I.D principle
/* #todo : Foldable Task
    Task: 
        Generate class of payment service BUT the user should have the option between
            Gcash || Credit || Cash || Any future class

    Action: Naive
        If we do not do the FACTORY PATTERN, then what will happend is:
            creating class service new many times is not a problem, BUT 
            integrating it to existing controller would be a problem

        example problem: 
            1: Controller layer must recode the D.I to cater new Service
            2: or if not new file method, then i see nested if else INSIDE the PaymentService

    Solution: 
        Factory Pattern where it job is to 
        IPaymentMethod method = _factory.GetMethod(requestDto.Method)


*/

IPaymentMethod gcashMethod = new GCashPaymentService(users);
IPaymentMethod creditMethod = new CreditPaymentService(users);
//IPaymentMethod cashMethod = new CreditPaymentService(users);

List<IPaymentMethod> methods = new List<IPaymentMethod>() { gcashMethod, creditMethod };


PaymetMethodFactoryService paymetMethodFactoryService = new PaymetMethodFactoryService(methods);
//perfect example of Open-Extendible "O"






//#info: Example of Dependency Injection (SOLID Principle)
/* foldable questions:
//#note : Are we passing the reference only here? or actual object?
//#info: Reference only! remember the Heap vs Stack of values -- Read inside you will see the answer

*/

IUserService userService = new UserService(users);

IBookService bookService = new BookService(users, books, orders);



userService.AddNewUser(
    "Jaspher",
    "jaspher@gmail.com");

bookService.AddBook(
    quantity: 10,
    title: "Clean Code",
    price: 500);

bookService.AddBook(
    quantity: 5,
    title: "DDD",
    price: 800);

foreach (var book in bookService.AllBooks())
{
    Console.WriteLine($"AllBooks: {book.Title}");

}

//list of all user
foreach (var user in userService.AllUser())
{
    Console.WriteLine($"userId: {user.Id}");

}



IPaymentMethod paymentService = paymetMethodFactoryService.GetMethod("Gcash");
//this method returns Gcash
PaymentResult result = paymentService.SendAsync(Guid.Parse("28394e07-d8ad-4702-b427-cfec76f1eced"), 1000); 

/* foldable questions:
//#note : What if We can definitndly do :: var pay = new GCashPaymentService(users); right?
//#info: YES!


//#note : wheres the contructor requirements (list of users) for each servie?
//#info: We have already registered this services above... look

 
*/


//#info: Example of Liskov Substitution Principle "L" & The Result Pattern
/* #todo : Foldable Task 
(THIS ONLY WORKS IN THE CLASS HAS CONTRACT INTERFACE, otherwise disregard)
(WHY? normally we can return Throw new Exemption: BUT IF IT HAS CONTRACT, we always expect value return)



    Task: 
        Add a "RewardsPoints" payment method. However, rewards cannot process payments over Php 500.

    Action: Naive
        If we throw an exception (`throw new Exception("Amount too high")`) inside the concrete method,
        we break the contract trust! The Controller calling the factory expects ALL IPaymentMethod 
        instances to execute safely. Crashing the application thread violates Liskov (LSP).

    Solution: 
        Change the method signature to return a "Result Object" instead of `void`.
        Instead of throwing runtime errors, we return a structural message/state back up the stack.
        
    Rule of Thumb:
        - Contract/Interface Polymorphism: Return a Result Object if an expected rule fails (No Throws).
        - Direct/Concrete Classes (No Contract): Throwing exceptions is good to catch developer implementation bugs early!
*/