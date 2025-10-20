using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using Domain.DTOs.Users;
using Domain.Entities;
using Domain.Filters;
using Infrastructure.APIResult;
using Infrastructure.Data;
using Infrastructure.Enums;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Infrastructure.Services;

public class UserService(DataContext context,IFileService fileService) : IUserService
{
    public async Task<Result<List<UserGetDto>>> GetItemsAsync(UserFilter filter)
    {
        try
        {
            var fullName = filter.FullName?.Trim();
            var userName = filter.UserName?.Trim();
            var query = context.Users.AsQueryable();
            if (filter.FullName != null)
                query = query.Where(u => EF.Functions.ILike(u.FullName, $"%{fullName}%"));
            if (filter.UserName != null)
                query = query.Where(u => EF.Functions.ILike(u.UserName, $"%{userName}%"));
            var items = await query.Select(u => new UserGetDto()
            {
                Id = u.Id,
                FullName = u.FullName,
                UserName = u.UserName,
                Email = u.Email,
                Image = u.Image
            }).ToListAsync(); 
            return Result<List<UserGetDto>>.Ok(items);
        }

        catch (System.Exception)
        {
            return Result<List<UserGetDto>>.Fail("Internal server error", ErrorType.Internal);
        }
        
    }
    public async Task<Result<UserGetDto>> GetItemByIdAsync(int id)
    {
        try
        {
            var userExist =await context.Users.FirstOrDefaultAsync(u=>u.Id==id);
        if (userExist == null)
            return Result<UserGetDto>.Fail("User not found", ErrorType.NotFound);

        var user = new UserGetDto()
        {
            Id = userExist.Id,
            FullName = userExist.FullName,
            UserName = userExist.UserName,
            Email = userExist.Email,
            Image = userExist.Image
        };
        return Result<UserGetDto>.Ok(user);

        }
        catch (System.Exception)
        {
            return Result<UserGetDto>.Fail("Internal server error", ErrorType.Internal);
        }
    }

    public async Task<Result<UserGetDto>> CreateItemAsync(UserCreateDto dto)
    {

        try
        {
        if (string.IsNullOrWhiteSpace(dto.UserName))
            return Result<UserGetDto>.Fail("User Name is required", ErrorType.Conflict);
        if (string.IsNullOrWhiteSpace(dto.Email))
            return Result<UserGetDto>.Fail("Email is required", ErrorType.Conflict);
        if (dto.FullName.Trim().Length < 3 || dto.FullName.Trim().Length > 150)
            return Result<UserGetDto>.Fail("Wrong fullname", ErrorType.Validation);
        if (dto.Email.Trim().Length < 10 || dto.Email.Trim().Length > 60)
            return Result<UserGetDto>.Fail("Wrong email length", ErrorType.Validation);
        if (dto.UserName.Trim().Length < 5 || dto.UserName.Trim().Length > 20)
            return Result<UserGetDto>.Fail("Wrong username length", ErrorType.Validation);
            

        var userNameExist = await context.Users.AnyAsync(u => u.UserName.ToLower() == dto.UserName.Trim().ToLower());
        if (userNameExist)
            return Result<UserGetDto>.Fail("Username already exist", ErrorType.Conflict);

        var emailExist = await context.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower().Trim());
        if (emailExist)
            return Result<UserGetDto>.Fail("Email already exist", ErrorType.Conflict);

        var emailSmbl = dto.Email.ToLower().Contains("@gmail.com");
        if (emailSmbl)
            dto.Email = dto.Email.Trim().ToLower() + "gmail.com";

        var newUser = new User()
        {
            FullName = dto.FullName.Trim(),
            UserName = dto.UserName.Trim(),
            Email = dto.Email.Trim(),
            Image = await fileService.SaveFileAsync("User", dto.Image!)
        };

        await context.Users.AddAsync(newUser);
        await context.SaveChangesAsync();
        var user = new UserGetDto()
        {
            Id = newUser.Id,
            FullName = newUser.FullName,
            UserName = newUser.UserName,
            Email = newUser.Email,
            Image = newUser.Image
        };
        return Result<UserGetDto>.Ok(user);
        }
        catch (System.Exception)
        {
            return Result<UserGetDto>.Fail("Internal server error", ErrorType.Internal);
        }

    }

    public async Task<Result<UserGetDto>> UpdateItemAsync(int id,UserUpdateDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.UserName))
            return Result<UserGetDto>.Fail("User Name is required", ErrorType.Conflict);
        if (string.IsNullOrWhiteSpace(dto.Email))
            return Result<UserGetDto>.Fail("Email is required", ErrorType.Conflict);
        if (dto.FullName.Trim().Length < 3 || dto.FullName.Trim().Length > 150)
            return Result<UserGetDto>.Fail("Wrong fullname", ErrorType.Validation);
        if (dto.UserName.Trim().Length < 10 || dto.UserName.Trim().Length > 30)
            return Result<UserGetDto>.Fail("Wrong email length", ErrorType.Validation);

        var userExist = await context.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (userExist == null)
            return Result<UserGetDto>.Fail("User not found", ErrorType.NotFound);
        
        var userNameExist = await context.Users.AnyAsync(u => u.UserName.ToLower() == dto.UserName.Trim().ToLower());
        if (userNameExist)
            return Result<UserGetDto>.Fail("Username already exist", ErrorType.Conflict);

        var emailExist = await context.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower().Trim());
        if (emailExist)
            return Result<UserGetDto>.Fail("Email already exist", ErrorType.Conflict);

        var emailSmbl = dto.Email.Contains("@gmail.com", StringComparison.CurrentCultureIgnoreCase);
        if (emailSmbl)
            dto.Email = dto.Email.Trim().ToLower() + "gmail.com";

        userExist.FullName = dto.FullName.Trim();
        userExist.UserName = dto.UserName.Trim();
        userExist.Email = dto.Email;
        userExist.Image = await fileService.SaveFileAsync("User", dto.Image!);
        await context.SaveChangesAsync();
        var user = new UserGetDto()
        {
            Id = userExist.Id,
            FullName = userExist.FullName,
            UserName = userExist.UserName,
            Email = userExist.Email,
            Image = userExist.Image
        };
        return Result<UserGetDto>.Ok(user);
        }
        catch (System.Exception)
        {
            return Result<UserGetDto>.Fail("Internal server error", ErrorType.Internal);

        }
        
    }
    public async Task<Result<string>> DeleteItemAsync(int id)
    {
        try
        {
            var userExist = await context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (userExist == null)
                return Result<string>.Fail("User to delete not found", ErrorType.NotFound);
            context.Users.Remove(userExist);
            await context.SaveChangesAsync();
            return Result<string>.Ok("Deleted!");
        }
        catch (System.Exception)
        {
            return Result<string>.Fail("Internal server error", ErrorType.Internal);
        }
    }


}
