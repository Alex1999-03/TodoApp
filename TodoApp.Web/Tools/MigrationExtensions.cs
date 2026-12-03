using Microsoft.EntityFrameworkCore;
using TodoApp.Web.Data;

namespace TodoApp.Web.Extensions;

public static class MigrationExtensions
{
    public static void ApplyDatabase(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();
        using ApplicationDbContext dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        dbContext.Database.Migrate();
    }
}
