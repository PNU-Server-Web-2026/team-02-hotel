using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.Api.Features.Rooms;

/// <summary>
/// Таблиця Rooms: довжини, обов'язковість, numeric для ціни, enum як рядок.
/// </summary>
public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Rooms", table =>
        {
            table.HasCheckConstraint(
                "CK_Rooms_Capacity",
                $"\"Capacity\" BETWEEN {Room.MinCapacity} AND {Room.MaxCapacity}");
            table.HasCheckConstraint(
                "CK_Rooms_PricePerNight",
                "\"PricePerNight\" > 0");
            table.HasCheckConstraint(
                "CK_Rooms_Floor",
                $"\"Floor\" BETWEEN {Room.MinFloor} AND {Room.MaxFloor}");
        });

        builder.HasKey(room => room.Id);

        builder.Property(room => room.Number)
            .HasMaxLength(Room.NumberMaxLength)
            .IsRequired();

        builder.Property(room => room.Type)
            .HasConversion<string>()
            .HasMaxLength(Room.TypeMaxLength)
            .IsRequired();

        builder.Property(room => room.Capacity)
            .IsRequired();

        builder.Property(room => room.PricePerNight)
            .HasPrecision(Room.PricePrecision, Room.PriceScale)
            .IsRequired();

        builder.Property(room => room.Floor)
            .IsRequired();
    }
}
