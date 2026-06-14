using SmartLokalizator.DTOs;
using SmartLokalizator.Services;

namespace SmartLokalizator;

public partial class ShelvesPage : ContentPage
{
    private readonly ShelvesApiService _shelvesApiService;
    private readonly int _furnitureId;
    private readonly string _furnitureName;

    public ShelvesPage(ShelvesApiService shelvesApiService, int furnitureId, string furnitureName)
    {
        InitializeComponent();
        _shelvesApiService = shelvesApiService;
        _furnitureId = furnitureId;
        _furnitureName = furnitureName;

        TitleLabel.Text = $"Półki: {_furnitureName}";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await RefreshShelvesAsync();
    }

    private async void OnShelfSelected(object sender, SelectionChangedEventArgs e)
    {
        var selectedShelf = e.CurrentSelection.FirstOrDefault() as ShelfDTO;

        if (selectedShelf == null)
        {
            return;
        }

        ShelvesCollection.SelectedItem = null;

        var shelfItemsService = Handler.MauiContext.Services.GetService<ShelfItemsApiService>();

        if (shelfItemsService == null)
        {
            return;
        }

        await Navigation.PushAsync(new ItemsPage(
            shelfItemsService,
            selectedShelf.Id,
            selectedShelf.Name));
    }

    private async void OnAddShelfClicked(object sender, EventArgs e)
    {
        var name = await DisplayPromptAsync(
            "Nowa półka",
            "Podaj nazwę półki");

        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        try
        {
            await _shelvesApiService.AddShelfAsync(name, _furnitureId);
            await RefreshShelvesAsync();
        }
        catch
        {
            await DisplayAlert("Błąd", "Nie udało się dodać półki.", "OK");
        }
    }

    private async Task RefreshShelvesAsync()
    {
        var shelves = await _shelvesApiService.GetShelvesForFurnitureAsync(_furnitureId);
        ShelvesCollection.ItemsSource = shelves;
    }

    private async void OnEditShelfClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.BindingContext is not ShelfDTO shelf)
        {
            return;
        }

        var newName = await DisplayPromptAsync(
            "Edytuj półkę",
            "Podaj nową nazwę",
            initialValue: shelf.Name);

        if (string.IsNullOrWhiteSpace(newName))
        {
            return;
        }

        try
        {
            await _shelvesApiService.UpdateShelfAsync(shelf.Id, newName, _furnitureId);
            await RefreshShelvesAsync();
        }
        catch
        {
            await DisplayAlert("Błąd", "Nie udało się edytować półki.", "OK");
        }
    }

    private async void OnDeleteShelfClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.BindingContext is not ShelfDTO shelf)
        {
            return;
        }

        try
        {
            await _shelvesApiService.DeleteShelfAsync(shelf.Id);
            await RefreshShelvesAsync();
        }
        catch
        {
            await DisplayAlert("Błąd", "Nie udało się usunąć półki.", "OK");
        }
    }
}