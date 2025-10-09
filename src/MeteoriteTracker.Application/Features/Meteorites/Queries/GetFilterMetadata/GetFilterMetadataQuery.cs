using MediatR;

using MeteoriteTracker.Application.Models.Meteorites;

namespace MeteoriteTracker.Application.Features.Meteorites.Queries.GetFilterMetadata
{
    public record GetFilterMetadataQuery : IRequest<FilterMetadataDto>;
}