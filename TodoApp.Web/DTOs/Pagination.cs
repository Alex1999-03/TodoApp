namespace TodoApp.Web.DTOs;

public record Pagination<T>(List<T> Items, int TotalItems, int CurrentPage, int PageSize)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
}
