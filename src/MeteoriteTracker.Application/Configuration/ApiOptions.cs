namespace MeteoriteTracker.Application.Configuration
{
    public class ApiOptions
    {
        public const string SectionName = "NasaApi";

        public string BaseUrl { get; set; }
        public string MeteoriteDataEndpoint { get; set; }
    }
}