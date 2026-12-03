namespace TodoApp.Web.Business.UseCases.Todos;

public record TodosUseCases(
    AddTodoUseCase Add,
    EditTodoUseCase Edit,
    DeleteTodoUseCase Delete,
    GetPaginatedTodosUseCase GetPaginated,
    GetTodoUseCase Get);

