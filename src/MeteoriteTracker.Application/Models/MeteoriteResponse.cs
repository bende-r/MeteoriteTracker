using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MeteoriteTracker.Application.Models
{
    public class MeteoriteResponse
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("nametype")]
        public string NameType { get; set; } = string.Empty;

        [JsonPropertyName("recclass")]
        public string RecClass { get; set; } = string.Empty;

        [JsonPropertyName("mass")]
        public string? Mass { get; set; }

        [JsonPropertyName("fall")]
        public string Fall { get; set; } = string.Empty;

        [JsonPropertyName("year")]
        public string? Year { get; set; }

        [JsonPropertyName("reclat")]
        public string? Reclat { get; set; }

        [JsonPropertyName("reclong")]
        public string? Reclong { get; set; }

        [JsonPropertyName("geolocation")]
        public object? Geolocation { get; set; }
    }
}
