using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TerminalDictionary.Domain.ValueObjects;

namespace TerminalDictionary.Domain.Entities;

[Table("offices")]
public class Office
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; private set; }

    [Column("code")]
    [MaxLength(50)]
    public string? Code { get; private set; }

    [Column("city_code")]
    [Required]
    public int CityCode { get; private set; }

    [Column("uuid")]
    [MaxLength(100)]
    public string? Uuid { get; private set; }

    [Column("type", TypeName = "nvarchar(50)")]
    public OfficeType? Type { get; private set; }

    [Column("country_code")]
    [MaxLength(10)]
    [Required]
    public string CountryCode { get; private set; }

    public Coordinates Coordinates { get; private set; }
    public Address Address { get; private set; }

    [Column("work_time")]
    [MaxLength(500)]
    [Required]
    public string WorkTime { get; private set; }
    
    public List<Phone> Phones { get; private set; } = new List<Phone>();

    // EF Core требует конструктор без параметров
    private Office()
    {
        CountryCode = string.Empty;
        WorkTime = string.Empty;
        Coordinates = null!;
        Address = null!;
    }

    public Office(
        string? code,
        int cityCode,
        string? uuid,
        OfficeType? type,
        string countryCode,
        Coordinates coordinates,
        Address address,
        string workTime,
        List<Phone>? phones = null)
    {
        Code = code;
        CityCode = cityCode;
        Uuid = uuid;
        Type = type;
        CountryCode = countryCode ?? throw new ArgumentNullException(nameof(countryCode));
        Coordinates = coordinates ?? throw new ArgumentNullException(nameof(coordinates));
        Address = address ?? throw new ArgumentNullException(nameof(address));
        WorkTime = workTime ?? throw new ArgumentNullException(nameof(workTime));
        
        if (phones != null)
        {
            Phones = phones;
        }
    }

}