using Microsoft.AspNetCore.Http;
using System.Security.Claims;

public class UserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    // Inject IHttpContextAccessor để có thể lấy HttpContext
    public UserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    // Phương thức để lấy username của người dùng hiện tại
    public string GetUsername()
    {
        var user = _httpContextAccessor.HttpContext?.User;

        if (user == null || !user.Identity.IsAuthenticated)
        {
            return null; // Người dùng chưa đăng nhập
        }

        return user.FindFirst(ClaimTypes.Name)?.Value; // Lấy username
    }
}