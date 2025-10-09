namespace MeteoriteTracker.Application.Models.Meteorites
{
    public record GroupedByYearDto(
    int Year,
    int Count,
    decimal TotalMass
);
}