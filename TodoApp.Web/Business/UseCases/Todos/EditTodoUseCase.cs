using FluentResults;
using FluentResults.Extensions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using TodoApp.Web.Business.UseCases.UserInfo;
using TodoApp.Web.Data;
using TodoApp.Web.Data.Entities;
using TodoApp.Web.DTOs;
using TodoApp.Web.Tools;

namespace TodoApp.Web.Business.UseCases.Todos;

public class EditTodoUseCase(ApplicationDbContext context, IUserDetails userDetails, IValidator<TodoDTO> validator)
{
    public async Task<Result> ExecuteAsync(TodoDTO dto)
        => await ValidateAsync(dto)
        .Bind((x) => GetTodoAsync(x))
        .Bind((entity) => EditTodoAsync(entity, dto));

    private async Task<Result<TodoDTO>> ValidateAsync(TodoDTO dto)
    {
        ValidationResult validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .Select(e => new ValidationError(e.ErrorMessage, e.PropertyName))
                .ToList();
            return Result.Fail(errors);
        }
        return Result.Ok(dto);
    }

    private async Task<Result<TodoEntity>> GetTodoAsync(TodoDTO dto)
    {
        var entity = await context.Todos.Where(x => x.Id == dto.Id && x.UserId == userDetails.UserId).FirstOrDefaultAsync();
        if (entity is null)
        {
            return Result.Fail($"Todo with Id {dto.Id} not found.");
        }
        return Result.Ok(entity);
    }

    private async Task<Result> EditTodoAsync(TodoEntity entity, TodoDTO dto)
    {
        entity.Title = dto.Title;
        entity.IsCompleted = dto.IsCompleted;
        context.Todos.Update(entity);
        await context.SaveChangesAsync();
        return Result.Ok();
    }
}
