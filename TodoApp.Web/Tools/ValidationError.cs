using FluentResults;

namespace TodoApp.Web.Tools;

public class ValidationError(string propertyName, string errorMessage) : Error(errorMessage)
{
    public string PropertyName { get; } = propertyName;
}
