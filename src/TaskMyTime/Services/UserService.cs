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
            _dbcontext.Add(currentUser);
            _dbcontext.SaveChanges();
        }

        return currentUser;
    }

    public async Task<bool> SaveCurrentUser(User currentUser)
    {
        _dbcontext.Update(currentUser);
        await _dbcontext.SaveChangesAsync();
        return true;
    }

    public async Task ClearMyData()
    {
        await _dbcontext.DeleteMyDataAsync();
    }

}