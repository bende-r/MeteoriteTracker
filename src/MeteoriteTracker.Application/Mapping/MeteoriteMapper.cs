using System.Globalization;

using MeteoriteTracker.Application.Interfaces;
using MeteoriteTracker.Application.Models;
using MeteoriteTracker.Domain.Entities;
using MeteoriteTracker.Domain.ValueObjects;

using Microsoft.Extensions.Logging;

namespace MeteoriteTracker.Application.Mapping;

public class MeteoriteMapper : IMeteoriteMapper
{
    private readonly IEnumParserUtility _enumParser;
    private readonly ILogger<MeteoriteMapper> _logger;

    public MeteoriteMapper(IEnumParserUtility enumParser, ILogger<MeteoriteMapper> logger)
    {
        _enumParser = enumParser;
        _logger = logger;
    }

    public IEnumerable<Meteorite> Map(IEnumerable<MeteoriteResponse> source)
    {
        foreach (var raw in source)
        {
            if (TryMapSingle(raw, out var meteorite))
            {
                yield return meteorite!;
            }
        }
    }

    private bool TryMapSingle(MeteoriteResponse raw, out Meteorite? meteorite)
    {
        meteorite = null;

        if (!long.TryParse(raw.Id, out var id))
        {
            _logger.LogWarning("Не удалось распарсить ID '{RawId}'. Запись пропущена.", raw.Id);
            return false;
        }

        try
        {
            if (string.IsNullOrWhiteSpace(raw.Name))
            {
                _logger.LogWarning("Пустое имя для записи с ID '{Id}'. Запись пропущена.", id);
                return false;
            }
            if (string.IsNullOrWhiteSpace(raw.RecClass))
            {
                _logger.LogWarning("Пустой RecClass для записи с ID '{Id}'. Запись пропущена.", id);
                return false;
            }

            decimal? mass = null;
            if (decimal.TryParse(raw.Mass, CultureInfo.InvariantCulture, out var parsedMass))
            {
                if (parsedMass < 0)
                {
                    _logger.LogWarning("Отрицательная масса ({MassValue}) для ID '{Id}'. Масса будет проигнорирована (установлена в null).", parsedMass, id);
                }
                else
                {
                    mass = parsedMass;
                }
            }

            int? year = null;
            if (raw.Year != null && raw.Year.Length >= 4 && int.TryParse(raw.Year.AsSpan(0, 4), out var parsedYear))
            {
                if (parsedYear > DateTime.UtcNow.Year)
                {
                    _logger.LogWarning("Год из будущего ({YearValue}) для ID '{Id}'. Год будет проигнорирован (установлен в null).", parsedYear, id);
                }
                else
                {
                    year = parsedYear;
                }
            }

            decimal? reclat = decimal.TryParse(raw.Reclat, CultureInfo.InvariantCulture, out var lat) ? lat : null;
            decimal? reclong = decimal.TryParse(raw.Reclong, CultureInfo.InvariantCulture, out var lon) ? lon : null;

            var geolocation = new Geolocation(reclat, reclong);

            meteorite = new Meteorite(
                id: id,
                name: raw.Name,
                nameType: _enumParser.Parse<Domain.Enums.NameType>(raw.NameType),
                recClass: raw.RecClass,
                mass: mass,
                fall: _enumParser.Parse<Domain.Enums.FallStatus>(raw.Fall),
                year: year,
                geolocation: geolocation
            );

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Критическая ошибка при маппинге записи с ID '{RawId}'. Запись пропущена.", raw.Id);
            return false;
        }
    }
}