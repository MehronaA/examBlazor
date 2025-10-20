using System;
using Domain.Enums;

namespace Domain.Filters;

public class TaskFilter
{
    public TasksStatus? Status { get; set; }
}
