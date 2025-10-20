using System;
using Domain.Enums;

namespace Domain.DTOs.Tasks;

public class TaskUpdateDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? UserId { get; set; }
    public TasksStatus Status { get; set; } = TasksStatus.Backlog;
    public List<string> Comments { get; set; } = [];
}
