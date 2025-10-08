using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MeteoriteTracker.Application.Interfaces;
using MeteoriteTracker.Application.Models;
using MeteoriteTracker.Domain.Entities;
using Microsoft.Extensions.Logging;
using MeteoriteTracker.Domain.ValueObjects;

namespace MeteoriteTracker.Application.Mapping
{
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
                try
                {
                    if (!long.TryParse(raw.Id, out var id))
                    {
                        _logger.LogWarning("Не удалось распарсить ID '{Id}'. Запись пропущена.", raw.Id);
                        continue;
                    }

                    decimal? mass = decimal.TryParse(raw.Mass, CultureInfo.InvariantCulture, out var m) ? m : null;
                    int? year = int.TryParse(raw.Year?.AsSpan(0, 4), out var y) ? y : null;
                    decimal? reclat = decimal.TryParse(raw.Reclat, CultureInfo.InvariantCulture, out var lat) ? lat : null;
                    decimal? reclong = decimal.TryParse(raw.Reclong, CultureInfo.InvariantCulture, out var lon) ? lon : null;

                    var meteorite = new Meteorite(
                        id: id,
                        name: raw.Name,
                        nameType: _enumParser.Parse<Domain.Enums.NameType>(raw.NameType),
                        recClass: raw.RecClass,
                        mass: mass,
                        fall: _enumParser.Parse<Domain.Enums.FallStatus>(raw.Fall),
                        year: year,
                        geolocation: new Geolocation(reclat, reclong)
                    );

                    yield return meteorite;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при маппинге записи с ID '{Id}'. Запись пропущена.", raw.Id);
                }
            }
        }
    }
}
