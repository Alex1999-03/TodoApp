using FluentValidation;
using TodoApp.Web.DTOs;

namespace TodoApp.Web.Business.UseCases.Validators;

public class TodoValidator : AbstractValidator<TodoDTO>
{
    public TodoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(100).WithMessage("Title must not exceed 100 characters.");
    }
}
