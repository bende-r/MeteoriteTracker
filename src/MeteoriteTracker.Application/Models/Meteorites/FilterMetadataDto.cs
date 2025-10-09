namespace MeteoriteTracker.Application.Models.Meteorites
{
    public record FilterMetadataDto(
     int MinYear,
     int MaxYear,
     IEnumerable<string> RecClasses
 );
}