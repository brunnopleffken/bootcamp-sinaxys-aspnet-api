using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Forum.API.Entities;

[Index(nameof(Email), IsUnique = true)]
public class User
{
    public int Id { get; set; }

    [MaxLength(30)]
    public string Username { get; set; }

    [MaxLength(32)]
    public string Password { get; set; }

    [MaxLength(60)]
    public string Email { get; set; }

    [MaxLength(100)]
    public string? Website { get; set; }

    public MemberType Type { get; set; }

    public string? Bio { get; set; }
}

public enum MemberType
{
    Member,
    Moderator,
    Administrator
}
