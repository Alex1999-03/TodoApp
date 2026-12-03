using FluentResults;
using Microsoft.EntityFrameworkCore;
using TodoApp.Web.Business.UseCases.Mappers;
using TodoApp.Web.Business.UseCases.UserInfo;
using TodoApp.Web.Data;
using TodoApp.Web.DTOs;

namespace TodoApp.Web.Business.UseCases.Todos;

public class GetPaginatedTodosUseCase(ApplicationDbContext context, IUserDetails userDetails)
{
    public async Task<Result<Pagination<TodoDTO>>> ExecuteAsync(int currentPage, int pageSize)
        => await Validate(currentPage, pageSize)
        .Bind(() => GetPaginatedTodosAsync(currentPage, pageSize));

    private Result Validate(int pageNumber, int pageSize)
    {
        var errors = new List<string>();
        if (pageNumber <= 0)
        {
            errors.Add("Page number must be greater than zero.");
        }
        if (pageSize <= 0)
        {
            errors.Add("Page size must be greater than zero.");
        }
        if (errors.Count > 0)
        {
            return Result.Fail(string.Join(" ", errors));
        }
        return Result.Ok();
    }
    private async Task<Result<Pagination<TodoDTO>>> GetPaginatedTodosAsync(int currentPage, int pageSize)
    {
        var userTodos = context.Todos.Where(x => x.UserId == userDetails.UserId);
        int totalTodos = await userTodos.CountAsync();
        int totalPages = (int)Math.Ceiling((double)totalTodos / pageSize);
        currentPage = Math.Min(currentPage, Math.Max(totalPages, 1));

        var query = userTodos
            .OrderBy(x => x.Id)
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .Select(x => x.ToDTO())
            .AsNoTracking();

        List<TodoDTO> todos = await query.ToListAsync();

        return new Pagination<TodoDTO>(todos, totalTodos, currentPage, pageSize);
    }
}
