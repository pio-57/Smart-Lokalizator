using SmartLokalizator.Services;
using SmartLokalizator.DTOs;
namespace SmartLokalizator;

public partial class FurniturePage : ContentPage
{
    private readonly FurnitureApiService _furnitureApiService;
    private readonly int _roomId;
    private readonly string _roomName;

    public FurniturePage(FurnitureApiService furnitureApiService, int roomId, string roomName)
    {
        InitializeComponent();
        _furnitureApiService = furnitureApiService;
        _roomId = roomId;
        _roomName = roomName;

        TitleLabel.Text = $"Meble: {_roomName}";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await RefreshFurnitureAsync();
    }

    private async void OnFurnitureSelected(object sender, SelectionChangedEventArgs e)
    {
        var selectedFurniture = e.CurrentSelection.FirstOrDefault() as FurnitureDTO;

        if (selectedFurniture == null)
        {
            return;
        }

        FurnitureCollection.SelectedItem = null;

        var shelvesService = Handler.MauiContext.Services.GetService<ShelvesApiService>();

        if (shelvesService == null)
        {
            return;
        }

        await Navigation.PushAsync(new ShelvesPage(
            shelvesService,
            selectedFurniture.Id,
            selectedFurniture.Name));
    }

    private async void OnAddFurnitureClicked(object sender, EventArgs e)
    {
        var name = await DisplayPromptAsync(
            "Nowy mebel",
            "Podaj nazwę mebla");

        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        try
        {
            await _furnitureApiService.AddFurnitureAsync(name, _roomId);
            await RefreshFurnitureAsync();
        }
        catch
        {
            await DisplayAlert("Błąd", "Nie udało się dodać mebla.", "OK");
        }
    }

    private async Task RefreshFurnitureAsync()
    {
        var furniture = await _furnitureApiService.GetFurnitureForRoomAsync(_roomId);
        FurnitureCollection.ItemsSource = furniture;
    }

    private async void OnEditFurnitureClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.BindingContext is not FurnitureDTO furniture)
        {
            return;
        }

        var newName = await DisplayPromptAsync(
            "Edytuj mebel",
            "Podaj nową nazwę",
            initialValue: furniture.Name);

        if (string.IsNullOrWhiteSpace(newName))
        {
            return;
        }

        try
        {
            await _furnitureApiService.UpdateFurnitureAsync(furniture.Id, newName, _roomId);
            await RefreshFurnitureAsync();
        }
        catch
        {
            await DisplayAlert("Błąd", "Nie udało się edytować mebla.", "OK");
        }
    }

    private async void OnDeleteFurnitureClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.BindingContext is not FurnitureDTO furniture)
        {
            return;
        }

        try
        {
            await _furnitureApiService.DeleteFurnitureAsync(furniture.Id);
            await RefreshFurnitureAsync();
        }
        catch
        {
            await DisplayAlert("Błąd", "Nie udało się usunąć mebla.", "OK");
        }
    }
}