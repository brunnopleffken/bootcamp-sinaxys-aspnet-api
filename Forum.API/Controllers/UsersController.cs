using Forum.API.Database;
using Forum.API.Dtos;
using Forum.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Forum.API.Controllers;

public class UsersController(ApplicationDbContext context) : ApplicationController
{
    [HttpGet]
    public async Task<ActionResult<List<UserResponse>>> Index([FromQuery] int page = 1)
    {
        const int itemsPerPage = 5;

        var users = await context.Users
            .OrderBy(u => u.Username)
            .Skip((page - 1) * itemsPerPage)
            .Take(itemsPerPage)
            .Select(u => new UserResponse(
                Id: u.Id,
                Username: u.Username,
                Email: u.Email,
                Bio: u.Bio,
                Website: u.Website))
            .AsNoTracking()
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserResponse>> GetById(int id)
    {
        var user = await context.Users
            .Where(u => u.Id == id)
            .Select(u => new UserResponse(
                Id: u.Id,
                Username: u.Username,
                Email: u.Email,
                Bio: u.Bio,
                Website: u.Website))
            .AsNoTracking()
            .FirstOrDefaultAsync();

        if (user is null)
            return NotFound();

        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<NewUserResponse>> Create(NewUserRequest userRequest)
    {
        var user = new User()
        {
            Username = userRequest.Username,
            Email = userRequest.Email,
            Password = userRequest.Password,
            Type = MemberType.Member
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, new NewUserResponse(user.Id));
    }
}
