using FluentResults;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Web.Business.UseCases.Todos;
using TodoApp.Web.DTOs;
using TodoApp.Web.Models;
using TodoApp.Web.Tools;

namespace TodoApp.Web.Controllers;


[Authorize]
public class TodosController(TodosUseCases todos) : Controller
{
    public IActionResult Index() => View();

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View("Error", new ErrorViewModel
        {
            RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

    public async Task<IActionResult> Get(int currentPage = 1, int pageSize = 5)
    {
        Result<Pagination<TodoDTO>> paginatedResult = await todos.GetPaginated
            .ExecuteAsync(currentPage, pageSize);

        return PartialView("_TablePaginated", paginatedResult.Value);
    }

    public async Task<IActionResult> LoadForm(int? id)
    {
        if (id is null)
            return PartialView("_ModalForm", new TodoDTO());

        Result<TodoDTO> result = await todos.Get.ExecuteAsync(id.Value);
        if (result.IsFailed)
        {
            var errorMessage = result.Errors[0].Message;
            return NotFound(errorMessage);
        }
        return PartialView("_ModalForm", result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Add(TodoDTO dto)
    {
        Result result = await todos.Add.ExecuteAsync(dto);
        if (result.IsFailed)
        {
            result.AddToModelState(ModelState);
            return PartialView("_ModalForm", dto);
        }
        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(TodoDTO dto)
    {
        Result result = await todos.Edit.ExecuteAsync(dto);
        if (result.IsFailed)
        {
            result.AddToModelState(ModelState);
            return PartialView("_ModalForm", dto);
        }
        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        Result result = await todos.Delete.ExecuteAsync(id);
        if (result.IsFailed)
        {
            return NotFound(new { success = false, message = result.Errors[0].Message });
        }
        return Json(new { success = true });
    }
}
