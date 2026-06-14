using SmartLokalizator.Services;
using SmartLokalizator.DTOs;

namespace SmartLokalizator;

public partial class RoomsPage : ContentPage
{
    private readonly RoomsApiService _roomsApiService;

    public RoomsPage(RoomsApiService roomsApiService)
    {
        InitializeComponent();
        _roomsApiService = roomsApiService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var rooms = await _roomsApiService.GetRoomsAsync();
        RoomsCollection.ItemsSource = rooms;
    }

    private async void OnRoomSelected(object sender, SelectionChangedEventArgs e)
    {
        var selectedRoom = e.CurrentSelection.FirstOrDefault() as RoomDTO;

        if (selectedRoom == null)
        {
            return;
        }

        RoomsCollection.SelectedItem = null;

        var furnitureService = Handler.MauiContext.Services.GetService<FurnitureApiService>();

        if (furnitureService == null)
        {
            return;
        }

        await Navigation.PushAsync(new FurniturePage(
            furnitureService,
            selectedRoom.Id,
            selectedRoom.Name));
    }

    private async void OnShareRoomClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.BindingContext is not RoomDTO room)
        {
            return;
        }

        var login = await DisplayPromptAsync(
            "Udostępnij pokój",
            "Podaj login użytkownika");

        if (string.IsNullOrWhiteSpace(login))
        {
            return;
        }

        try
        {
            await _roomsApiService.ShareRoomAsync(room.Id, login);

            await DisplayAlert(
                "Gotowe",
                "Pokój został udostępniony.",
                "OK");
        }
        catch
        {
            await DisplayAlert(
                "Błąd",
                "Nie udało się udostępnić pokoju.",
                "OK");
        }
    }

    private async void OnAddRoomClicked(object sender, EventArgs e)
    {
        var name = await DisplayPromptAsync(
            "Nowy pokój",
            "Podaj nazwę pokoju");

        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        try
        {
            await _roomsApiService.AddRoomAsync(name);

            var rooms = await _roomsApiService.GetRoomsAsync();
            RoomsCollection.ItemsSource = rooms;
        }
        catch
        {
            await DisplayAlert(
                "Błąd",
                "Nie udało się dodać pokoju.",
                "OK");
        }
    }

    private async void OnDeleteRoomClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.BindingContext is not RoomDTO room)
        {
            return;
        }

        try
        {
            await _roomsApiService.DeleteRoomAsync(room.Id);

            var rooms = await _roomsApiService.GetRoomsAsync();
            RoomsCollection.ItemsSource = rooms;
        }
        catch
        {
            await DisplayAlert(
                "Błąd",
                "Nie udało się usunąć pokoju.",
                "OK");
        }
    }
}