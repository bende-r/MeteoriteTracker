namespace MeteoriteTracker.Application.Interfaces
{
    public interface IEnumParserUtility
    {
        TEnum Parse<TEnum>(string? value) where TEnum : struct, Enum;
    }
}