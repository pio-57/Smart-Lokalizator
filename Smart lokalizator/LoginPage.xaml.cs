using Smart_lokalizator;
using SmartLokalizator.Services;
using Microsoft.Extensions.DependencyInjection;
namespace SmartLokalizator;

public partial class LoginPage : ContentPage
{
    private readonly AuthApiService _authApiService;
    private readonly AppShell _appShell;

    public LoginPage(AuthApiService authApiService, AppShell appShell)
    {
        InitializeComponent();

        _authApiService = authApiService;
        _appShell = appShell;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            await _authApiService.LoginAsync(
                LoginEntry.Text ?? "",
                PasswordEntry.Text ?? "");

            Application.Current!.Windows[0].Page = _appShell;
        }
        catch
        {
            await DisplayAlert("Błąd", "Nie udało się zalogować.", "OK");
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        try
        {
            await _authApiService.RegisterAsync(
                LoginEntry.Text ?? "",
                PasswordEntry.Text ?? "");

            await DisplayAlert("Sukces", "Konto zostało utworzone.", "OK");
        }
        catch
        {
            await DisplayAlert("Błąd", "Nie udało się utworzyć konta.", "OK");
        }
    }
}