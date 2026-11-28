using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Api.Features.Hotels;

/// <summary>
/// Тіло запиту POST /api/hotels. Id не передається: його призначає сервер.
/// </summary>
public sealed record CreateHotelRequest(
    [param: Required]
    [param: MaxLength(200)]
    string Name,

    [param: Required]
    [param: MaxLength(100)]
    string City,

    [param: MaxLength(300)]
    string? Address,

    [param: Range(1, 5)]
    int Stars,

    [param: MaxLength(2000)]
    string? Description);

/// <summary>
/// Тіло запиту PUT /api/hotels/{id}: повна заміна даних готелю.
/// </summary>
public sealed record UpdateHotelRequest(
    [param: Required]
    [param: MaxLength(200)]
    string Name,

    [param: Required]
    [param: MaxLength(100)]
    string City,

    [param: MaxLength(300)]
    string? Address,

    [param: Range(1, 5)]
    int Stars,

    [param: MaxLength(2000)]
    string? Description);

/// <summary>
/// Готель у відповідях API.
/// </summary>
public sealed record HotelResponse(
    int Id,
    string Name,
    string City,
    string? Address,
    int Stars,
    string? Description);
