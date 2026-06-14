using SmartLokalizator.Services;

namespace SmartLokalizator;

public partial class LogoutPage : ContentPage
{
    private readonly AuthTokenService _authTokenService;
    private readonly LoginPage _loginPage;

    public LogoutPage(AuthTokenService authTokenService, LoginPage loginPage)
    {
        InitializeComponent();

        _authTokenService = authTokenService;
        _loginPage = loginPage;
    }

    private void OnLogoutClicked(object sender, EventArgs e)
    {
        _authTokenService.Clear();

        Application.Current!.Windows[0].Page = _loginPage;
    }
}