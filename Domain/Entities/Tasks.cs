using System;
using Domain.Enums;

namespace Domain.Entities;

public class Tasks
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; } 
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? UserId { get; set; }
    public TasksStatus Status { get; set; }
    public List<string> Comments { get; set; } = [];
    public User? User { get; set; } = new();
}


