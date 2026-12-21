using System.Net;

namespace WEB.Auth;

public sealed class ApiCookieStore
{
    private readonly object _lock = new();
    private readonly Uri _baseUri;
    private CookieContainer _container = new();

    public ApiCookieStore(Uri baseUri)
    {
        _baseUri = baseUri;
    }

    public string GetCookieHeader(Uri requestUri)
    {
        lock (_lock)
        {
            return _container.GetCookieHeader(requestUri);
        }
    }

    public void SaveCookies(Uri responseUri, IEnumerable<string> setCookieHeaders)
    {
        lock (_lock)
        {
            foreach (var header in setCookieHeaders)
            {
                _container.SetCookies(responseUri, header);
            }
        }
    }

    public bool HasAuthCookie()
    {
        lock (_lock)
        {
            var cookies = _container.GetCookies(_baseUri);
            foreach (Cookie cookie in cookies)
            {
                if (!cookie.Expired && !string.IsNullOrEmpty(cookie.Value))
                {
                    return true;
                }
            }

            return false;
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            _container = new CookieContainer();
        }
    }
}
