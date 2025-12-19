using System.ComponentModel.DataAnnotations;
using Forum.API.Entities.Shared;
using Microsoft.EntityFrameworkCore;

namespace Forum.API.Entities;

[Index(nameof(Email), IsUnique = true)]
public class Administrator
{
    public int Id { get; set; }

    [MaxLength(30)]
    public string Username { get; set; }

    [MaxLength(32)]
    public string Password { get; set; }

    [MaxLength(60)]
    public string Email { get; set; }

    public Address Address { get; set; }
}
