using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using TaskMyTime.Context;
using TaskMyTime.Interfaces;
using TaskMyTime.Models;

namespace TaskMyTime.Services;

public class UserService : IUserService
{
    private readonly TaskMyTimeContext _dbcontext;
    
    public UserService(TaskMyTimeContext dbcontext)
    {
        _dbcontext = dbcontext;
    }

    public User GetCurrentUser()
    {
        var currentUser = _dbcontext.Users.FirstOrDefault();
        if (currentUser == null)
        {
            currentUser = new User();
            currentUser.IsDarkMode = true;
        }

        return currentUser;
    }

}