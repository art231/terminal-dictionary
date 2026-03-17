namespace TerminalDictionary.Domain.ValueObjects;

public class Phone
{
    public string Number { get; private set; }
    public string? Extension { get; private set; }
    public string? Comment { get; private set; }

    private Phone()
    {
        Number = string.Empty;
    }

    public Phone(string number, string? extension = null, string? comment = null)
    {
        if (string.IsNullOrWhiteSpace(number))
            throw new ArgumentException("Phone number cannot be empty.", nameof(number));
        
        Number = number.Trim();
        Extension = extension;
        Comment = comment;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Phone other)
            return false;
        
        return Number == other.Number &&
               Extension == other.Extension &&
               Comment == other.Comment;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Number, Extension, Comment);
    }

    public override string ToString()
    {
        var result = Number;
        
        if (!string.IsNullOrEmpty(Extension))
            result += $" доб. {Extension}";
        
        if (!string.IsNullOrEmpty(Comment))
            result += $" ({Comment})";
        
        return result;
    }
}