namespace HotelBooking.Api.Features.Hotels;

/// <summary>
/// Політика кешу для GET /api/hotels. Каталог однаковий для всіх,
/// тому відповідь можна кешувати. Відповіді, що залежать від користувача, сюди не входять.
/// </summary>
public static class HotelOutputCache
{
    public const string PolicyName = "Hotels";
    public const string Tag = "hotels";
    public static readonly TimeSpan Duration = TimeSpan.FromSeconds(60);
}
