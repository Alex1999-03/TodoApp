using FluentResults;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TodoApp.Web.Tools;

public static class ValidationExtensions
{
    public static void AddToModelState(this Result result, ModelStateDictionary modelState)
    {
        foreach (var error in result.Errors.OfType<ValidationError>())
        {
            modelState.AddModelError(error.PropertyName, error.Message);
        }
    }
}
