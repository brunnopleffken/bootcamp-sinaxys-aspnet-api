using System.ComponentModel.DataAnnotations;

namespace Forum.API.Dtos;

public record NewUserRequest(
    [Required, MinLength(3)] string Username,
    [Required, MinLength(8)] string Password,
    [Required, EmailAddress] string Email);
