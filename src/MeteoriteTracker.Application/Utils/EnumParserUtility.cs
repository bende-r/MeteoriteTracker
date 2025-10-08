using MeteoriteTracker.Application.Interfaces;

namespace MeteoriteTracker.Application.Utils
{
    public class EnumParserUtility : IEnumParserUtility
    {
        public TEnum Parse<TEnum>(string? value) where TEnum : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return default;
            }

            Enum.TryParse<TEnum>(value, ignoreCase: true, out var result);

            return result;
        }
    }
}