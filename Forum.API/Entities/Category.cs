using System.ComponentModel.DataAnnotations;

namespace Forum.API.Entities;

public class Category
{
    public int Id { get; set; }

    [MaxLength(40)]
    public string Name { get; set; }

    public string? Description { get; set; }

    [MaxLength(16)]
    public string? Password { get; set; }

    public int NumberOfPosts { get; set; }

    public bool IsActive { get; set; }

    public ICollection<Question> Questions { get; set; }
}
