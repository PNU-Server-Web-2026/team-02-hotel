using System.Net;
using System.Net.Http.Json;
using HotelBooking.Api.Features.Hotels;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.DependencyInjection;

namespace HotelBooking.Api.Tests.Features.Hotels;

/// <summary>
/// GET /api/hotels кешується, а створення готелю скидає кеш за тегом.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class HotelOutputCacheTests(ApiFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GetAll_AfterPost_ReturnsNewHotel()
    {
        var before = await Client.GetAsync("/api/hotels");
        Assert.Equal(HttpStatusCode.OK, before.StatusCode);

        var request = new CreateHotelRequest("Кешований", "Львів", null, 4, null);
        var createdResponse = await Client.PostAsJsonAsync("/api/hotels", request);
        Assert.Equal(HttpStatusCode.Created, createdResponse.StatusCode);
        var created = await createdResponse.Content.ReadFromJsonAsync<HotelResponse>();
        Assert.NotNull(created);

        var after = await Client.GetFromJsonAsync<List<HotelResponse>>("/api/hotels");
        Assert.NotNull(after);
        Assert.Contains(created, after);
    }

    [Fact]
    public async Task GetAll_DifferentQuery_DoesNotReuseAnotherQueryCache()
    {
        var first = await Client.GetAsync("/api/hotels?city=Lviv");
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);

        await using var scope = Factory.Services.CreateAsyncScope();
        var hotels = scope.ServiceProvider.GetRequiredService<IHotelService>();
        var hidden = await hotels.CreateAsync(
            new CreateHotelRequest("Поза кешем", "Київ", null, 3, null),
            CancellationToken.None);

        var cached = await Client.GetFromJsonAsync<List<HotelResponse>>("/api/hotels?city=Lviv");
        Assert.NotNull(cached);
        Assert.DoesNotContain(hidden, cached);

        var otherQuery = await Client.GetFromJsonAsync<List<HotelResponse>>("/api/hotels?city=Kyiv");
        Assert.NotNull(otherQuery);
        Assert.Contains(hidden, otherQuery);

        var cache = scope.ServiceProvider.GetRequiredService<IOutputCacheStore>();
        await cache.EvictByTagAsync(HotelOutputCache.Tag, CancellationToken.None);
    }
}
