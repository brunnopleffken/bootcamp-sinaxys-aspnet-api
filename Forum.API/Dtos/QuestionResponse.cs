namespace Forum.API.Dtos;

public record QuestionResponse(
    int Id,
    string Title,
    string Content,
    CategoryQuestionResponse Category);

public record CategoryQuestionResponse(
    int Id,
    string Name);
