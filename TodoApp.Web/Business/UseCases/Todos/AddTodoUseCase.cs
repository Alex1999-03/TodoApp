using FluentResults;
using FluentResults.Extensions;
using FluentValidation;
using FluentValidation.Results;
using TodoApp.Web.Business.UseCases.UserInfo;
using TodoApp.Web.Data;
using TodoApp.Web.Data.Entities;
using TodoApp.Web.DTOs;
using TodoApp.Web.Tools;

namespace TodoApp.Web.Business.UseCases.Todos;

public class AddTodoUseCase(ApplicationDbContext context, IUserDetails userDetails, IValidator<TodoDTO> validator)
{
    public async Task<Result> ExecuteAsync(TodoDTO dto)
        => await ValidateAsync(dto)
        .Bind((x) => AddTodoAsync(x));

    private async Task<Result<string>> ValidateAsync(TodoDTO dto)
    {
        ValidationResult validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .Select(x => new ValidationError(x.PropertyName, x.ErrorMessage));
            return Result.Fail(errors);
        }
        return dto.Title;
    }

    private async Task<Result> AddTodoAsync(string title)
    {
        TodoEntity todoEntity = new()
        {
            Title = title,
            UserId = userDetails.UserId,
        };
        await context.Todos.AddAsync(todoEntity);
        await context.SaveChangesAsync();
        return Result.Ok();
    }
}
