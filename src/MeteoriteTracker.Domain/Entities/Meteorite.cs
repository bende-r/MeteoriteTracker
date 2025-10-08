using MeteoriteTracker.Domain.Enums;
using MeteoriteTracker.Domain.ValueObjects;

namespace MeteoriteTracker.Domain.Entities;

public class Meteorite
{
    public long Id { get; private set; }

    public required string Name { get; set; }

    public required NameType NameType { get; set; }

    public required string RecClass { get; set; }

    public decimal? Mass { get; set; }

    public required FallStatus Fall { get; set; }

    public int? Year { get; set; }

    public Geolocation Geolocation { get; set; }

    private Meteorite() { }

    public Meteorite(
        long id,
        string name,
        NameType nameType,
        string recClass,
        decimal? mass,
        FallStatus fall,
        int? year,
        Geolocation geolocation)
    {
        Id = id;
        Name = name;
        NameType = nameType;
        RecClass = recClass;
        Mass = mass;
        Fall = fall;
        Year = year;
        Geolocation = geolocation;
    }
}