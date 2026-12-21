namespace WEB.Auth;
public sealed class CookieHandler : DelegatingHandler
{
    private readonly ApiCookieStore _cookieStore;

    public CookieHandler(ApiCookieStore cookieStore)
    {
        _cookieStore = cookieStore;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request.RequestUri is not null)
        {
            var cookieHeader = _cookieStore.GetCookieHeader(request.RequestUri);
            if (!string.IsNullOrEmpty(cookieHeader))
            {
                request.Headers.Remove("Cookie");
                request.Headers.TryAddWithoutValidation("Cookie", cookieHeader);
            }
        }

        var response = await base.SendAsync(request, cancellationToken);

        var responseUri = response.RequestMessage?.RequestUri ?? request.RequestUri;
        if (responseUri is not null &&
            response.Headers.TryGetValues("Set-Cookie", out var setCookieHeaders))
        {
            _cookieStore.SaveCookies(responseUri, setCookieHeaders);
        }

        return response;
    }
}
