namespace TerminalDictionary.Domain.ValueObjects;

public class Coordinates
{
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }

    private Coordinates() { }

    public Coordinates(double latitude, double longitude)
    {
        if (latitude < -90 || latitude > 90)
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be between -90 and 90 degrees.");
        
        if (longitude < -180 || longitude > 180)
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be between -180 and 180 degrees.");
        
        Latitude = latitude;
        Longitude = longitude;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Coordinates other)
            return false;
        
        return Latitude.Equals(other.Latitude) && Longitude.Equals(other.Longitude);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Latitude, Longitude);
    }

    public override string ToString()
    {
        return $"({Latitude}, {Longitude})";
    }
}