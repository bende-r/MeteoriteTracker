namespace MeteoriteTracker.Application.Features.Meteorites
{
    public interface IBaseMeteoriteFilterQuery
    {
        int? YearFrom { get; }
        int? YearTo { get; }
        string? RecClass { get; }
    }
}