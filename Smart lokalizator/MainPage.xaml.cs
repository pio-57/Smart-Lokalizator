using SmartLokalizator.Services;

namespace SmartLokalizator;

public partial class MainPage : ContentPage
{
    private readonly ItemsApiService _itemsApiService;

    public MainPage(ItemsApiService itemsApiService)
    {
        InitializeComponent();
        _itemsApiService = itemsApiService;
    }

    private async void OnSearchClicked(object sender, EventArgs e)
    {
        var query = SearchEntry.Text ?? "";
        var results = await _itemsApiService.SearchItemsAsync(query);

        ResultsCollection.ItemsSource = results;
    }
}