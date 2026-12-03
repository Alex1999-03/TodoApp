using FluentResults;
using FluentResults.Extensions;
using Microsoft.EntityFrameworkCore;
using TodoApp.Web.Business.UseCases.Mappers;
using TodoApp.Web.Business.UseCases.UserInfo;
using TodoApp.Web.Data;
using TodoApp.Web.Data.Entities;
using TodoApp.Web.DTOs;

namespace TodoApp.Web.Business.UseCases.Todos;

public class GetTodoUseCase(ApplicationDbContext context, IUserDetails userDetails)
{
    public async Task<Result<TodoDTO>> ExecuteAsync(int id)
        => await GetTodoAsync(id)
        .Bind(x => x ?? Result.Fail<TodoEntity>($"Todo with Id {id} not found."))
        .Map(x => x.ToDTO());

    private async Task<Result<TodoEntity?>> GetTodoAsync(int id)
        => await context.Todos.Where(x => x.Id == id && x.UserId == userDetails.UserId).FirstOrDefaultAsync();
}
