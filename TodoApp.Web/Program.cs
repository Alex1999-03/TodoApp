using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoApp.Web.Business.UseCases.Todos;
using TodoApp.Web.Business.UseCases.UserInfo;
using TodoApp.Web.Business.UseCases.Validators;
using TodoApp.Web.Data;
using TodoApp.Web.DTOs;
using TodoApp.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserDetails, UserDetails>();
builder.Services.AddScoped<TodosUseCases>();
builder.Services.AddScoped<AddTodoUseCase>();
builder.Services.AddScoped<EditTodoUseCase>();
builder.Services.AddScoped<DeleteTodoUseCase>();
builder.Services.AddScoped<GetTodoUseCase>();
builder.Services.AddScoped<GetPaginatedTodosUseCase>();
builder.Services.AddScoped<IValidator<TodoDTO>, TodoValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Todos/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    app.ApplyDatabase();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todos}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
