using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace TodoApp.Web.Business.UseCases.UserInfo;

public interface IUserDetails
{
    public string UserId { get; }
}
public class UserDetails(IHttpContextAccessor httpContextAccessor) : IUserDetails
{
    public string UserId => httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new Exception("Authentication is required");
}