using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Tests.Features.Hotels;

[Collection(IntegrationTestCollection.Name)]
public class HotelValidationTests(ApiFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task Create_EmptyName_Returns400ForName()
    {
        var response = await PostAsync(ValidBody(name: ""));

        await AssertFieldError(response, "Name");
    }

    [Fact]
    public async Task Create_EmptyCity_Returns400ForCity()
    {
        var response = await PostAsync(ValidBody(city: ""));

        await AssertFieldError(response, "City");
    }

    [Fact]
    public async Task Create_NameLongerThan200_Returns400ForName()
    {
        var response = await PostAsync(ValidBody(name: new string('а', 201)));

        await AssertFieldError(response, "Name");
    }

    [Fact]
    public async Task Create_CityLongerThan100_Returns400ForCity()
    {
        var response = await PostAsync(ValidBody(city: new string('а', 101)));

        await AssertFieldError(response, "City");
    }

    [Fact]
    public async Task Create_AddressLongerThan300_Returns400ForAddress()
    {
        var response = await PostAsync(ValidBody(address: new string('а', 301)));

        await AssertFieldError(response, "Address");
    }

    [Fact]
    public async Task Create_StarsBelow1_Returns400ForStars()
    {
        var response = await PostAsync(ValidBody(stars: 0));

        await AssertFieldError(response, "Stars");
    }

    [Fact]
    public async Task Create_StarsAbove5_Returns400ForStars()
    {
        var response = await PostAsync(ValidBody(stars: 6));

        await AssertFieldError(response, "Stars");
    }

    [Fact]
    public async Task Create_DescriptionLongerThan2000_Returns400ForDescription()
    {
        var response = await PostAsync(ValidBody(description: new string('а', 2001)));

        await AssertFieldError(response, "Description");
    }

    [Fact]
    public async Task Update_EmptyName_Returns400ForName()
    {
        var response = await Client.PutAsJsonAsync("/api/hotels/1", ValidBody(name: ""));

        await AssertFieldError(response, "Name");
    }

    private Task<HttpResponseMessage> PostAsync(object body) =>
        Client.PostAsJsonAsync("/api/hotels", body);

    private static object ValidBody(
        string name = "Карпати",
        string city = "Яремче",
        string? address = "вул. Свободи, 1",
        int stars = 4,
        string? description = "Біля підйомників") => new
    {
        name,
        city,
        address,
        stars,
        description,
    };

    private static async Task AssertFieldError(HttpResponseMessage response, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(400, problem.Status);
        Assert.Contains(
            problem.Errors,
            error => error.Key.Equals(field, StringComparison.OrdinalIgnoreCase) && error.Value.Length > 0);
    }
}
