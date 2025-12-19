namespace Forum.API.Entities;

public class Reply
{
    public int Id { get; set; }

    public string Content { get; set; }

    public int Points { get; set; }

    public int QuestionId { get; set; }
    public Question Question { get; set; }
}
