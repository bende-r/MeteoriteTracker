namespace MeteoriteTracker.Application.Models.Meteorites
{
    public record MeteoriteDto(
  long Id,
  string Name,
  string NameType,
  string RecClass,
  decimal? Mass,
  string Fall,
  int? Year,
  decimal? Latitude,
  decimal? Longitude
  );
}