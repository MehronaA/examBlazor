using System;
using Domain.DTOs.Users;
using Domain.Filters;
using Infrastructure.APIResult;

namespace Infrastructure.Interfaces;

public interface IUserService
{
    public Task<Result<List<UserGetDto>>> GetItemsAsync(UserFilter filter);
    public Task<Result<UserGetDto>> GetItemByIdAsync(int id);
    public Task<Result<UserGetDto>> CreateItemAsync(UserCreateDto dto);
    public Task<Result<UserGetDto>> UpdateItemAsync(int id,UserUpdateDto dto);
    public Task<Result<string>> DeleteItemAsync(int id);

}
