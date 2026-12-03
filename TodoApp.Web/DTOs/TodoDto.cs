namespace TodoApp.Web.DTOs;

public class TodoDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}
