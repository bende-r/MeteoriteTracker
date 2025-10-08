using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MeteoriteTracker.Application.Models;

namespace MeteoriteTracker.Application.Interfaces
{
    public interface IApiClient
    {
        Task<IReadOnlyCollection<MeteoriteResponse>?> FetchAllAsync(CancellationToken cancellationToken);
    }
}
