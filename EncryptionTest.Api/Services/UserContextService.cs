using System.Security.Claims;

namespace TestEncryption.Api.Services;

public interface IUserContextService
{
    string GetUserKey();
    string GetUsername();
}

public class UserContextService : IUserContextService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserContextService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string GetUserKey()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
            throw new UnauthorizedAccessException("No HTTP context available");

        // Get the encryption key from the custom claim we'll add during login
        var encryptionKey = httpContext.User.FindFirst("encryption_key")?.Value;
        
        if (string.IsNullOrEmpty(encryptionKey))
            throw new UnauthorizedAccessException("No encryption key found in token");

        return encryptionKey;
    }

    public string GetUsername()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
            throw new UnauthorizedAccessException("No HTTP context available");

        var username = httpContext.User.FindFirst(ClaimTypes.Name)?.Value;
        
        if (string.IsNullOrEmpty(username))
            throw new UnauthorizedAccessException("No username found in token");

        return username;
    }
}
