using Microsoft.AspNetCore.Identity;

namespace TodoApp.Web.Data.Entities;

public class TodoEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public IdentityUser User { get; set; } = null!;
    public required virtual string UserId { get; set; }

}