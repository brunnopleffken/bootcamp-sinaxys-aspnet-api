namespace Forum.API.Dtos;

public record CategoryResponse(
    int Id,
    string Name,
    string? Description,
    List<QuestionCategoryResponse> Questions);

public record QuestionCategoryResponse(
    int Id,
    string Title);
