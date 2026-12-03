using TodoApp.Web.Data.Entities;
using TodoApp.Web.DTOs;

namespace TodoApp.Web.Business.UseCases.Mappers;

public static class TodoMapperExtension
{
    public static TodoDTO ToDTO(this TodoEntity entity)
        => new()
        {
            Id = entity.Id,
            Title = entity.Title,
            IsCompleted = entity.IsCompleted,
        };

    public static List<TodoDTO> ToDTO(this List<TodoEntity> entities)
        => entities.Select(ToDTO).ToList();

    public static TodoEntity ToEntity(this TodoDTO dto, string userId)
        => new()
        {
            Id = dto.Id,
            Title = dto.Title,
            IsCompleted = dto.IsCompleted,
            UserId = userId,
        };
}