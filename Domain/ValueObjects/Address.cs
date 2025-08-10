using System.Text.Json.Serialization;
using Domain.Common;

namespace Domain.ValueObjects;

public class Address : ValueObject
{
    // Its necessary use [JsonInclude] to avoid validation problems because [JsonInclude] enables the deserializer to set the property even if the setter is private.
    [JsonInclude]
    public string Street { get; private set; }
    [JsonInclude]
    public string City { get; private set; }
    [JsonInclude]
    public string State { get; private set; }
    [JsonInclude]
    public string Country { get; private set; }

    public Address()
    {
    }

    public Address(string street, string city, string state, string country)
    {
        Street = street;
        City = city;
        State = state;
        Country = country;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Street;
        yield return City;
        yield return State;
        yield return Country;
    }
}