using System;
using Domain.Enums;

namespace Domain.DTOs.Tasks;

public class TaskGetDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? UserId { get; set; }
    public string? UserName { get; set; }
    public string UserImage { get; set; } = string.Empty;
    public TasksStatus Status { get; set; }
    public List<string> Comments { get; set; } = [];
}
