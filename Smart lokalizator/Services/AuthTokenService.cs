namespace SmartLokalizator.Services;

public class AuthTokenService
{
    public string? Token { get; set; }

    public void Clear()
    {
        Token = null;
    }
}

