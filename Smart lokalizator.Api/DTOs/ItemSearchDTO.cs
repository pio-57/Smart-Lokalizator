namespace SmartLokalizator.Api.Dtos;

public class ItemSearchResultDto
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = "";

    public int ShelfId { get; set; }
    public string ShelfName { get; set; } = "";

    public int FurnitureId { get; set; }
    public string FurnitureName { get; set; } = "";

    public int RoomId { get; set; }
    public string RoomName { get; set; } = "";
}