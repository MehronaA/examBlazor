using System;
using System.Data;
using System.Data.Common;
using System.Security;
using Domain.DTOs.Tasks;
using Domain.Entities;
using Domain.Enums;
using Domain.Filters;
using Infrastructure.APIResult;
using Infrastructure.Data;
using Infrastructure.Enums;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Infrastructure.Services;

public class TasksService(DataContext context) : ITasksService
{
    public async Task<Result<List<TaskGetDto>>> GetItemsAsync(TaskFilter filter)
    {
        try
        {
            var query = context.Tasks.AsQueryable();

        if (filter?.Status is TasksStatus status)
            query = query.Where(t => t.Status == status);

        var items = await query
            .AsNoTracking()
            .Select(t => new TaskGetDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                StartDate = t.StartDate,
                EndDate = t.EndDate,
                UserId = t.UserId,
                UserName = t.User != null ? t.User.FullName : null,
                UserImage = t.User != null ? t.User.Image : null,
                Status = t.Status,
Comments=t.Comments
            })
            .ToListAsync();

        return Result<List<TaskGetDto>>.Ok(items);
        }
        catch (System.Exception)
        {
            return Result<List<TaskGetDto>>.Fail("Internal server error", ErrorType.Internal);
        }
    }
    public async Task<Result<TaskGetDto>> GetItemByIdAsync(int id)
    {
        try
        {
            var taskExist = await context.Tasks.Include(t => t.User).FirstOrDefaultAsync(t => t.Id == id);
            if (taskExist == null)
                return Result<TaskGetDto>.Fail("Task not found", ErrorType.NotFound);

            var task = new TaskGetDto()
            {
                Id = taskExist.Id,
                Title = taskExist.Title,
                Description = taskExist.Description,
                StartDate = taskExist.StartDate,
                EndDate = taskExist.EndDate,
UserId=taskExist.UserId,
                UserName = taskExist.User.FullName,
                UserImage = taskExist.User.Image,
                Status = taskExist.Status,
                Comments = taskExist.Comments
            };
            return Result<TaskGetDto>.Ok(task);
        }
        catch (System.Exception)
        {
            return Result<TaskGetDto>.Fail("Internal server error", ErrorType.Internal);
        }
        
    }

    public async Task<Result<TaskGetDto>> CreateItemAsync(TaskCreateDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            return Result<TaskGetDto>.Fail("Title is required", ErrorType.Conflict);
        if (dto.UserId < 0)
            return Result<TaskGetDto>.Fail("Wrong user Id", ErrorType.Conflict);
        var titleExist = await context.Tasks.FirstOrDefaultAsync(t => t.Title.ToLower() == dto.Title.Trim().ToLower());
        if (titleExist != null)
            return Result<TaskGetDto>.Fail("Title already exist", ErrorType.Conflict);
        if (dto.Status == 0)
            dto.Status = TasksStatus.Backlog;
        var newTask = new Tasks()
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            UserId = dto.UserId,
            Status = dto.Status,
            Comments = dto.Comments
        };
        await context.Tasks.AddAsync(newTask);
        await context.SaveChangesAsync();
        var task = new TaskGetDto()
        {
            Id = newTask.Id,
            Title = newTask.Title,
            Description = newTask.Description,
            StartDate = newTask.StartDate,
            EndDate = newTask.EndDate,
UserId=newTask.UserId,

            UserName = newTask.User.FullName,
            UserImage = newTask.User.Image,
            Status = newTask.Status,
            Comments = newTask.Comments
        };
        return Result<TaskGetDto>.Ok(task);
        }
        catch (System.Exception)
        {
            return Result<TaskGetDto>.Fail("Internal server error", ErrorType.Internal);
        }
    }
    public async Task<Result<TaskGetDto>> UpdateItemAsync(int id, TaskUpdateDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return Result<TaskGetDto>.Fail("Title is required", ErrorType.Conflict);
            if ( dto.UserId < 0)
                return Result<TaskGetDto>.Fail("Wrong user Id", ErrorType.Conflict);
            var titleExist = await context.Tasks.FirstOrDefaultAsync(t => t.Title.ToLower() == dto.Title.Trim().ToLower());
            if (titleExist != null)
                return Result<TaskGetDto>.Fail("Title already exist", ErrorType.Conflict);
            if (dto.Status == 0)
                dto.Status = TasksStatus.Backlog;
            var taskExist = await context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (taskExist == null)
                return Result<TaskGetDto>.Fail("Task not found", ErrorType.NotFound);
            taskExist.Title = dto.Title;
            taskExist.Description = dto.Description;
            taskExist.StartDate = dto.StartDate;
            taskExist.EndDate = dto.EndDate;
            taskExist.UserId = dto.UserId;
            taskExist.Status = dto.Status;
            taskExist.Comments = dto.Comments;
            await context.SaveChangesAsync();
            var task = new TaskGetDto()
            {
                Id = taskExist.Id,
                Title = taskExist.Title,
                Description = taskExist.Description,
                StartDate = taskExist.StartDate,
                EndDate = taskExist.EndDate,
UserId=taskExist.UserId,

                UserName = taskExist.User.FullName,
                UserImage = taskExist.User.Image,
                Status = taskExist.Status,
                Comments = taskExist.Comments
            };
            return Result<TaskGetDto>.Ok(task);
            
        }
        catch (System.Exception)
        {
            return Result<TaskGetDto>.Fail("Internal server error", ErrorType.Internal);
        }

    }

    public async Task<Result<string>> DeleteItemAsync(int id)
    {
         try
        {
            var taskExist = await context.Tasks.FirstOrDefaultAsync(u => u.Id == id);
            if (taskExist == null)
                return Result<string>.Fail("Task to delete not found", ErrorType.NotFound);
            context.Tasks.Remove(taskExist);
            await context.SaveChangesAsync();
            return Result<string>.Ok("Deleted!");
        }
        catch (System.Exception)
        {
            return Result<string>.Fail("Internal server error", ErrorType.Internal);
        }
    }


}
