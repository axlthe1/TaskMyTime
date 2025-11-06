using TaskMyTime.Models;

namespace TaskMyTime.Interfaces;

public interface IUserService
{
    User GetCurrentUser();
    Task<bool> SaveCurrentUser(User currentUser);

    public Task ClearMyData();
}