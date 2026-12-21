using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace WEB.Auth;

public sealed class ApiAuthenticationStateProvider : AuthenticationStateProvider
{
    private static readonly AuthenticationState Anonymous =
        new(new ClaimsPrincipal(new ClaimsIdentity()));
    private readonly ApiCookieStore _cookieStore;
    private AuthenticationState _currentState = Anonymous;

    public ApiAuthenticationStateProvider(ApiCookieStore cookieStore)
    {
        _cookieStore = cookieStore;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (!_cookieStore.HasAuthCookie())
        {
            _currentState = Anonymous;
        }

        return Task.FromResult(_currentState);
    }

    public void NotifyUserAuthenticated(string email)
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, email),
            new Claim(ClaimTypes.Email, email)
        ], authenticationType: "ApiCookie");

        _currentState = new AuthenticationState(new ClaimsPrincipal(identity));
        NotifyAuthenticationStateChanged(Task.FromResult(_currentState));
    }

    public void NotifyUserLoggedOut()
    {
        _cookieStore.Clear();
        _currentState = Anonymous;
        NotifyAuthenticationStateChanged(Task.FromResult(_currentState));
    }
}
