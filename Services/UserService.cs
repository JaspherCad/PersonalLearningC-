public interface IUserService
{

    public void AddNewUser(string name, string email);
    public User FindUserById(Guid id);

    public List<User> AllUser();

}


public class UserService : IUserService
{
    //#warning: NOT CREATING! we are passing the reference (HEAP vs STORAGE remember it)

    private List<User> _users;

    public UserService(List<User> users)
    {
        _users = users; //REFERENCE ONLY, not actual list
    /* 
    #info :
        So instead of each time we call this service, we only do setup on Program.cs layer... then just pass it here 

        Rememeber! we are not creating new list, instead we are passing the reference here   
    */

    }

    public void AddNewUser(string name, string email)
    {
        var user = new User { Name = name, Email = email };
        _users.Add(user);
        return;
    }


    public void EditUser(User updateUserDto)
    {
        User user = _users.Where(u => u.Id == updateUserDto.Id).First();

        user.Email = updateUserDto.Email;
        user.Name = updateUserDto.Name;

        //save
    }

    public User FindUserById(Guid id)
    {
        return _users.Where(u => u.Id == id).First();


    }

    public List<User> AllUser()
    {
        return _users.ToList();
    }
}
