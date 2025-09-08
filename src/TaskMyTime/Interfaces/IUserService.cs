using TaskMyTime.Models;

namespace TaskMyTime.Interfaces;

public interface IUserService
{
    User GetCurrentUser();
}