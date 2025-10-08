using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeteoriteTracker.Application.Configuration
{
    public class ApiOptions
    {
        public const string SectionName = "NasaApi";

        public required string BaseUrl { get; set; }
        public required string MeteoriteDataEndpoint { get; set; }
    }
}
