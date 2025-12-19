using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Forum.API.Entities;

public class Question
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Title { get; set; }

    public string Content { get; set; }

    public bool IsLocked { get; set; }

    public bool IsAnswered { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey(nameof(User))]
    public int AuthorId { get; set; } // author_id é uma FK para a tabela Users (annotation [ForeignKey])
    public User Author { get; set; }

    [ForeignKey(nameof(User))]
    public int ApprovedById { get; set; } // approved_by_id é uma FK para a tabela Users (annotation [ForeignKey])
    public User ApprovedBy { get; set; }

    public int CategoryId { get; set; } // por padrão o EF Core reconhece como FK de Category
    public Category Category { get; set; }

    public ICollection<Reply> Replies { get; set; } // Question "has many" Replies
}
