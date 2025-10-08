namespace MeteoriteTracker.Domain.ValueObjects
{
    public record Geolocation
    {
        public decimal? Latitude { get; }
        public decimal? Longitude { get; }

        public Geolocation(decimal? latitude, decimal? longitude)
        {
            if (latitude.HasValue && (latitude < -90 || latitude > 90))
            {
                throw new ArgumentOutOfRangeException(nameof(latitude), "Широта должна быть в диапазоне от -90 до 90.");
            }
            if (longitude.HasValue && (longitude < -180 || longitude > 180))
            {
                throw new ArgumentOutOfRangeException(nameof(longitude), "Долгота должна быть в диапазоне от -180 до 180.");
            }

            Latitude = latitude;
            Longitude = longitude;
        }
    }
}
