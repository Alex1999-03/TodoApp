using FluentResults;
using Microsoft.EntityFrameworkCore;
using TodoApp.Web.Business.UseCases.UserInfo;
using TodoApp.Web.Data;

namespace TodoApp.Web.Business.UseCases.Todos;

public class DeleteTodoUseCase(ApplicationDbContext context, IUserDetails userDetails)
{
    public async Task<Result> ExecuteAsync(int id)
        => await DeleteTodoAsync(id);

    private async Task<Result> DeleteTodoAsync(int id)
    {
        await context.Todos
            .Where(x => x.Id == id && x.UserId == userDetails.UserId)
            .ExecuteDeleteAsync();

        return Result.Ok();
    }
}

