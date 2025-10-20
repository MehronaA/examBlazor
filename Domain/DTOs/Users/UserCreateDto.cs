using System;
using Microsoft.AspNetCore.Http;

namespace Domain.DTOs.Users;

public class UserCreateDto
{
    public string? FullName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public IFormFile? Image { get; set; }
}
