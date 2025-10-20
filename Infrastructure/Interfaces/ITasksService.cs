using System;
using Domain.DTOs.Tasks;
using Domain.Filters;
using Infrastructure.APIResult;

namespace Infrastructure.Interfaces;

public interface ITasksService
{
    public Task<Result<List<TaskGetDto>>> GetItemsAsync(TaskFilter filter);
    public Task<Result<TaskGetDto>> GetItemByIdAsync(int id);
    public Task<Result<TaskGetDto>> CreateItemAsync(TaskCreateDto dto);
    public Task<Result<TaskGetDto>> UpdateItemAsync(int id,TaskUpdateDto dto);
    public Task<Result<string>> DeleteItemAsync(int id);
}
