namespace Forum.API.Dtos;

public record UserResponse(
    int Id,
    string Username,
    string Email,
    string? Bio,
    string? Website);
