using System;
using System.Runtime.CompilerServices;

namespace Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string? FullName { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;

    public List<Tasks> Tasks { get; set; } = [];
    
}
