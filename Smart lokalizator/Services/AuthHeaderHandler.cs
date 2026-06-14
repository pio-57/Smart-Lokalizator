using System.Net.Http.Headers;

namespace SmartLokalizator.Services;

public class AuthHeaderHandler : DelegatingHandler
{
    private readonly AuthTokenService _authTokenService;

    public AuthHeaderHandler(AuthTokenService authTokenService)
    {
        _authTokenService = authTokenService;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(_authTokenService.Token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _authTokenService.Token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}