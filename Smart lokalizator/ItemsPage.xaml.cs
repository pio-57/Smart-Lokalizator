using SmartLokalizator.DTOs;
using SmartLokalizator.Services;

namespace SmartLokalizator;

public partial class ItemsPage : ContentPage
{
    private readonly ShelfItemsApiService _shelfItemsApiService;
    private readonly int _shelfId;
    private readonly string _shelfName;

    public ItemsPage(ShelfItemsApiService shelfItemsApiService, int shelfId, string shelfName)
    {
        InitializeComponent();
        _shelfItemsApiService = shelfItemsApiService;
        _shelfId = shelfId;
        _shelfName = shelfName;

        TitleLabel.Text = $"Przedmioty: {_shelfName}";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await RefreshItemsAsync();
    }

    private async void OnAddItemClicked(object sender, EventArgs e)
    {
        var name = await DisplayPromptAsync(
            "Nowy przedmiot",
            "Podaj nazwę przedmiotu");

        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        try
        {
            await _shelfItemsApiService.AddItemAsync(name, _shelfId);
            await RefreshItemsAsync();
        }
        catch
        {
            await DisplayAlert("Błąd", "Nie udało się dodać przedmiotu.", "OK");
        }
    }

    private async Task RefreshItemsAsync()
    {
        var items = await _shelfItemsApiService.GetItemsForShelfAsync(_shelfId);
        ItemsCollection.ItemsSource = items;
    }

    private async void OnEditItemClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.BindingContext is not ItemDTO item)
        {
            return;
        }

        var newName = await DisplayPromptAsync(
            "Edytuj przedmiot",
            "Podaj nową nazwę",
            initialValue: item.Name);

        if (string.IsNullOrWhiteSpace(newName))
        {
            return;
        }

        try
        {
            await _shelfItemsApiService.UpdateItemAsync(item.Id, newName, _shelfId);
            await RefreshItemsAsync();
        }
        catch
        {
            await DisplayAlert("Błąd", "Nie udało się edytować przedmiotu.", "OK");
        }
    }

    private async void OnDeleteItemClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.BindingContext is not ItemDTO item)
        {
            return;
        }

        try
        {
            await _shelfItemsApiService.DeleteItemAsync(item.Id);
            await RefreshItemsAsync();
        }
        catch
        {
            await DisplayAlert("Błąd", "Nie udało się usunąć przedmiotu.", "OK");
        }
    }
}