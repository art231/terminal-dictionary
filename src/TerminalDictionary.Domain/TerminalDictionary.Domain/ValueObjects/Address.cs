namespace TerminalDictionary.Domain.ValueObjects;

public class Address
{
    public string Country { get; private set; }
    public string Region { get; private set; }
    public string City { get; private set; }
    public string Street { get; private set; }
    public string House { get; private set; }
    public string? Building { get; private set; }
    public string? Block { get; private set; }
    public string? PostalCode { get; private set; }

    private Address() 
    {
        Country = string.Empty;
        Region = string.Empty;
        City = string.Empty;
        Street = string.Empty;
        House = string.Empty;
    }

    public Address(
        string country,
        string region,
        string city,
        string street,
        string house,
        string? building = null,
        string? block = null,
        string? postalCode = null)
    {
        Country = country ?? throw new ArgumentNullException(nameof(country));
        Region = region ?? throw new ArgumentNullException(nameof(region));
        City = city ?? throw new ArgumentNullException(nameof(city));
        Street = street ?? throw new ArgumentNullException(nameof(street));
        House = house ?? throw new ArgumentNullException(nameof(house));
        Building = building;
        Block = block;
        PostalCode = postalCode;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Address other)
            return false;
        
        return Country == other.Country &&
               Region == other.Region &&
               City == other.City &&
               Street == other.Street &&
               House == other.House &&
               Building == other.Building &&
               Block == other.Block &&
               PostalCode == other.PostalCode;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            Country, Region, City, Street, House, 
            Building, Block, PostalCode);
    }

    public override string ToString()
    {
        var parts = new List<string>
        {
            Country,
            Region,
            City,
            $"{Street}, {House}"
        };

        if (!string.IsNullOrEmpty(Building))
            parts.Add($"корп. {Building}");
        
        if (!string.IsNullOrEmpty(Block))
            parts.Add($"бл. {Block}");
        
        if (!string.IsNullOrEmpty(PostalCode))
            parts.Add(PostalCode);

        return string.Join(", ", parts);
    }
}