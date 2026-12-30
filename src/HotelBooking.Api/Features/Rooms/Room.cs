namespace HotelBooking.Api.Features.Rooms;

/// <summary>
/// Номер готелю. Обмеження полів повторює конфігурація і міграція AddRoom.
/// </summary>
public class Room
{
    public const int NumberMaxLength = 10;
    public const int TypeMaxLength = 20;
    public const int MinCapacity = 1;
    public const int MaxCapacity = 8;
    public const int MinFloor = -2;
    public const int MaxFloor = 100;
    public const int PricePrecision = 10;
    public const int PriceScale = 2;

    public int Id { get; set; }

    public string Number { get; set; } = string.Empty;

    public RoomType Type { get; set; }

    public int Capacity { get; set; }

    public decimal PricePerNight { get; set; }

    public int Floor { get; set; }
}
